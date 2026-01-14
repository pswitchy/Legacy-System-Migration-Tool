namespace LegacySystemMigrationTool.Core.Services
{
    public class SchemaMapper
    {
        private static readonly Dictionary<string, string> TypeMappings = new()
        {
            { "System.String", "string" },
            { "System.Int32", "int" },
            { "System.Int64", "long" },
            { "System.Boolean", "bool" },
            { "System.DateTime", "DateTime" },
            { "System.Decimal", "decimal" },
            { "System.Double", "double" },
            { "System.Guid", "Guid" }
        };

        public string MapToDtoProperty(string columnName, string legacyType)
        {
            if (TypeMappings.TryGetValue(legacyType, out var modernType))
            {
                return $"public {modernType} {columnName} {{ get; set; }}";
            }
            return $"public object {columnName} {{ get; set; }} // Unknown mapping for {legacyType}";
        }

        public List<string> MapSchemaToDto(Dictionary<string, string> schema)
        {
            var properties = new List<string>();
            foreach (var column in schema)
            {
                properties.Add(MapToDtoProperty(column.Key, column.Value));
            }
            return properties;
        }
    }
}
