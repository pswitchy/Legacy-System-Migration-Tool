namespace LegacySystemMigrationTool.Core.Models
{
    public class GenerationRequest
    {
        public string ClassName { get; set; }
        public Dictionary<string, string> Schema { get; set; } // ColumnName -> Type
    }

    public class GenerationResponse
    {
        public string DtoCode { get; set; }
        public string ControllerCode { get; set; }
    }
}
