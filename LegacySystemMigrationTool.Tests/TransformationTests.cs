using LegacySystemMigrationTool.Core.Services;
using Xunit;

namespace LegacySystemMigrationTool.Tests
{
    public class TransformationTests
    {
        [Fact]
        public void SchemaMapper_Maps_IntType()
        {
            var mapper = new SchemaMapper();
            var prop = mapper.MapToDtoProperty("Id", "System.Int32");
            Assert.Equal("public int Id { get; set; }", prop);
        }

        [Fact]
        public void CodeGenerator_Generates_Dto()
        {
            var mapper = new SchemaMapper();
            var generator = new CodeGenerator(mapper);
            var schema = new Dictionary<string, string>
            {
                { "Name", "System.String" },
                { "Age", "System.Int32" }
            };

            var code = generator.GenerateDto("Person", schema);

            Assert.Contains("public class Person", code);
            Assert.Contains("public string Name { get; set; }", code);
            Assert.Contains("public int Age { get; set; }", code);
        }
    }
}
