using System.Text;

namespace LegacySystemMigrationTool.Core.Services
{
    public class CodeGenerator
    {
        private readonly SchemaMapper _schemaMapper;

        public CodeGenerator(SchemaMapper schemaMapper)
        {
            _schemaMapper = schemaMapper;
        }

        public string GenerateDto(string className, Dictionary<string, string> schema)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"public class {className}");
            sb.AppendLine("{");
            
            var properties = _schemaMapper.MapSchemaToDto(schema);
            foreach (var prop in properties)
            {
                sb.AppendLine($"    {prop}");
            }
            
            sb.AppendLine("}");
            return sb.ToString();
        }

        public string GenerateController(string className, string dtoName)
        {
            return $@"using Microsoft.AspNetCore.Mvc;

namespace LegacySystemMigrationTool.API.Controllers
{{
    [ApiController]
    [Route(""api/[controller]"")]
    public class {className} : ControllerBase
    {{
        // TODO: Inject Services

        [HttpGet]
        public ActionResult<IEnumerable<{dtoName}>> GetAll()
        {{
            return Ok(new List<{dtoName}>());
        }}

        [HttpGet(""{{id}}"")]
        public ActionResult<{dtoName}> GetById(int id)
        {{
            return Ok(new {dtoName}());
        }}

        [HttpPost]
        public IActionResult Create({dtoName} model)
        {{
            return CreatedAtAction(nameof(GetById), new {{ id = 1 }}, model);
        }}
    }}
}}";
        }
    }
}
