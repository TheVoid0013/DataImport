namespace DataImport.Commands.Commands;

public class GetFreeTextSearchQueryHandler
    : IRequestHandler<GetFreeTextSearchQuery, FreeTextSearchResponseDto>
{
    private readonly SanctionsDbContext _db;
    private readonly IFusionCache _cache;
    private readonly IMediator _mediator;
    private readonly INameSimilarityScorer _scorer;

    public GetFreeTextSearchQueryHandler(
        SanctionsDbContext db, IFusionCache cache, IMediator mediator, INameSimilarityScorer scorer)
    {
        _db = db;
        _cache = cache;
        _mediator = mediator;
        _scorer = scorer;
    }

    public async Task<FreeTextSearchResponseDto> Handle(
        GetFreeTextSearchQuery request,
        CancellationToken ct)
    {
        // Seperate a Name into Multiple parts
        // Also removes Noisy words to create a Better Result.
        var parts = await _mediator.Send(new SanitizeSearchTermsQuery(request.Name), ct);
        if (parts.Length == 0)
            return new FreeTextSearchResponseDto();

        // Cache key is keyed on `parts` only — the DB round-trip is what's expensive
        // and reusable across callers. Scoring/tolerance is cheap in-memory work
        // and depends on the raw request.Name + request.Tolerance, so it stays
        // outside the cached delegate — otherwise the first caller's Tolerance
        // would silently apply to every caller for the next 5 minutes.
        var cacheKey = $"FreeTextSearch_OR_{string.Join("_", parts)}";
        var matches = await _cache.GetOrSetAsync<List<SanctionDetail>>(
            cacheKey,
            async _ =>
            {
                var predicate = PredicateBuilder.New<SanctionDetail>(false);
                var aliasPredicate = PredicateBuilder.New<SanctionAlias>(false);
                foreach (var word in parts)
                {
                    var w = word;
                    predicate = predicate.Or(s =>
                        EF.Functions.FreeText(s.FirstName!, w) ||
                        EF.Functions.FreeText(s.LastName, w));
                    aliasPredicate = aliasPredicate.Or(a =>
                        EF.Functions.FreeText(a.FirstName!, w) ||
                        EF.Functions.FreeText(a.LastName!, w));
                }

                // UNION of two full-text lookups: primary names and aliases.
                var ids = _db.SanctionDetails.Where(predicate).Select(s => s.Id)
                    .Union(_db.SanctionAliases.Where(aliasPredicate).Select(a => a.SanctionDetailId));

                return await _db.SanctionDetails
                    .AsNoTracking()
                    .Include(s => s.Aliases)
                    .Where(s => ids.Contains(s.Id))
                    .ToListAsync(ct);
            },
            options => options.SetDuration(TimeSpan.FromMinutes(5)),
            ct
        );

        // Score every candidate against the original (unsanitized) name and
        // keep only what clears the caller's tolerance threshold.
        var scored = matches
            .Select(m =>
            {
                var score = Score(m.FirstName, m.LastName);
                SanctionAlias? matched = null;

                foreach (var alias in m.Aliases)
                {
                    var aliasScore = Score(alias.FirstName, alias.LastName);
                    if (aliasScore > score)
                        (score, matched) = (aliasScore, alias);
                }

                return new { Model = m, Score = score, Alias = matched };
            })
            .Where(x => x.Score >= request.Tolerance)
            .OrderByDescending(x => x.Score)
            .ToList();

        var resultDtos = scored.Select(x =>
        {
            var dto = x.Model.ToFacet<FreeTextSearchResultDto>();
            dto.MatchScore = Math.Round(x.Score, 2);
            dto.MatchedOn = x.Alias is null ? MatchSource.PrimaryName : MatchSource.Alias;
            if (x.Alias is not null)
            {
                dto.MatchedAlias = $"{x.Alias.FirstName} {x.Alias.LastName}".Trim();
                dto.MatchedAliasCategory = x.Alias.Category;
            }
            return dto;
        }).ToList();

        return new FreeTextSearchResponseDto
        {
            TotalCount = resultDtos.Count,
            DistinctSdnTypes = scored
                .Select(x => x.Model.SdnType)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct()
                .OrderBy(s => s)
                .ToList(),

            DistinctCountries = scored
                .Select(x => x.Model.Country!)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct()
                .OrderBy(s => s)
                .ToList(),

            Results = resultDtos
        };

        double Score(string? first, string? last) =>
            _scorer.Score(request.Name, $"{first} {last}".Trim()) * 100;
    }
}