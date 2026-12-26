namespace DataImport.Presentation.GenericDTO
{
    /// <summary>
    /// Slim projection for list/search results.
    /// Excludes raw XML and aliases.
    /// </summary>
    [Facet(typeof(SanctionDetail),
        exclude: new[]
        {
            nameof(SanctionDetail.XmlRecord),
            nameof(SanctionDetail.Aliases)
        })]
    public partial class SanctionListItemDto { }

    /// <summary>
    /// Full projection for a single-record lookup.
    /// Includes raw XML but excludes aliases.
    /// </summary>
    [Facet(typeof(SanctionDetail),
        exclude: nameof(SanctionDetail.Aliases))]
    public partial class SanctionDetailDto { }

    /// <summary>
    /// Projection of one import run, for the operational history endpoint.
    /// </summary>
    [Facet(typeof(DataImportLog))]
    public partial class ImportLogDto { }

    /// <summary>
    /// Projection for a single free-text search hit.
    /// Excludes the internal ID and aliases.
    /// </summary>
    [Facet(typeof(SanctionDetail),
        exclude: new[]
        {
            nameof(SanctionDetail.Id),
            nameof(SanctionDetail.Aliases)
        })]
    public partial class FreeTextSearchResultDto
    {
        public double MatchScore { get; set; }
        
        public MatchSource MatchedOn { get; set; }

        // Set only when an alias scored higher than the primary name.
        public string? MatchedAlias { get; set; }

        public AliasCategory? MatchedAliasCategory { get; set; }
    }

    /// <summary>
    /// Free-text search response with distinct filter values.
    /// </summary>
    public class FreeTextSearchResponseDto
    {
        public int TotalCount { get; set; }

        public List<string> DistinctSdnTypes { get; set; } = new();

        public List<string> DistinctCountries { get; set; } = new();

        public List<FreeTextSearchResultDto> Results { get; set; } = new();
    }
}