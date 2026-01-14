using Microsoft.AspNetCore.Mvc;
using LegacySystemMigrationTool.Core.Services;
using LegacySystemMigrationTool.Core.Models;

namespace LegacySystemMigrationTool.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalysisController : ControllerBase
    {
        private readonly LegacyAnalyzer _analyzer;

        public AnalysisController(LegacyAnalyzer analyzer)
        {
            _analyzer = analyzer;
        }

        [HttpPost]
        public ActionResult<AnalysisReport> Analyze([FromBody] AnalysisRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.SourceCode))
            {
                return BadRequest("Invalid request. Source code is required.");
            }

            var report = _analyzer.AnalyzeCode(request);
            return Ok(report);
        }
    }
}
