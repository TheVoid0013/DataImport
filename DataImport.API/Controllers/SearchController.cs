namespace DataImport.API.Controllers
{
    [Route("api/v{version:apiVersion}/Search")]
    public class SearchController : ApiControllerBasev1
    {
        private readonly IMediator _mediator;
        public SearchController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost(Name = "Search-Records")]
        public async Task<IActionResult> GetSearchRecords(
            [FromBody] SearchRequest request,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request?.Name))
                return BadRequest("Search name is required.");

            var result = await _mediator.Send(
                new GetFreeTextSearchQuery(request.Name),
                ct);

            return Ok(result);
        }
        
        
        [HttpPost("alias", Name = "Search-Aliases")]
        public async Task<IActionResult> GetAliasRecords(
            [FromBody] SearchRequest request,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request?.Name))
                return BadRequest("Search name is required.");

            var result = await _mediator.Send(
                new GetFreeTextSearchQuery(request.Name, AliasOnly: true), ct);

            return Ok(result);
        }
    }
}