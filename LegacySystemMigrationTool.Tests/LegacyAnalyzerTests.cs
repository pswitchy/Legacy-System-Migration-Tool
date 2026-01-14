using LegacySystemMigrationTool.Core.Models;
using LegacySystemMigrationTool.Core.Services;
using Xunit;

namespace LegacySystemMigrationTool.Tests
{
    public class LegacyAnalyzerTests
    {
        [Fact]
        public void AnalyzeCode_Detects_DataTable()
        {
            // Arrange
            var analyzer = new LegacyAnalyzer();
            var code = "public void Method() { DataTable dt = new DataTable(); }";
            var request = new AnalysisRequest { FilePath = "Test.cs", SourceCode = code };

            // Act
            var report = analyzer.AnalyzeCode(request);

            // Assert
            Assert.Contains("Usage of Legacy Data Structures (DataTable/DataSet) detected.", report.Findings);
            Assert.True(report.LegacyScore >= 20);
        }

        [Fact]
        public void AnalyzeCode_Detects_SystemWeb()
        {
            // Arrange
            var analyzer = new LegacyAnalyzer();
            var code = "using System.Web;";
            var request = new AnalysisRequest { FilePath = "Test.cs", SourceCode = code };

            // Act
            var report = analyzer.AnalyzeCode(request);

            // Assert
            Assert.Contains("Dependency on System.Web detected (Not compatible with .NET Core).", report.Findings);
            Assert.True(report.LegacyScore >= 100);
        }

        [Fact]
        public void AnalyzeCode_Detects_GenericException()
        {
            // Arrange
            var analyzer = new LegacyAnalyzer();
            var code = "try { } catch (Exception ex) { }";
            var request = new AnalysisRequest { FilePath = "Test.cs", SourceCode = code };

            // Act
            var report = analyzer.AnalyzeCode(request);

            // Assert
            Assert.Contains("Generic Exception catching detected.", report.TechnicalDebtIndicators);
        }
    }
}
