using Microsoft.AspNetCore.Mvc;
using LegacySystemMigrationTool.Core.Services;
using LegacySystemMigrationTool.Core.Models;

namespace LegacySystemMigrationTool.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransformationController : ControllerBase
    {
        private readonly CodeGenerator _codeGenerator;

        public TransformationController(CodeGenerator codeGenerator)
        {
            _codeGenerator = codeGenerator;
        }

        [HttpPost("generate")]
        public ActionResult<GenerationResponse> Generate([FromBody] GenerationRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.ClassName) || request.Schema == null)
            {
                return BadRequest("Invalid request. ClassName and Schema are required.");
            }

            var dtoCode = _codeGenerator.GenerateDto(request.ClassName, request.Schema);
            var controllerCode = _codeGenerator.GenerateController(request.ClassName + "Controller", request.ClassName);

            return Ok(new GenerationResponse
            {
                DtoCode = dtoCode,
                ControllerCode = controllerCode
            });
        }
    }
}
