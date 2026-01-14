using LegacySystemMigrationTool.Core.Models;
using System.Text.RegularExpressions;

namespace LegacySystemMigrationTool.Core.Services
{
    public class LegacyAnalyzer
    {
        public AnalysisReport AnalyzeCode(AnalysisRequest request)
        {
            var report = new AnalysisReport
            {
                FilePath = request.FilePath,
                Findings = new List<string>(),
                TechnicalDebtIndicators = new List<string>()
            };

            var code = request.SourceCode;

            // Check for Legacy Data Structures
            if (code.Contains("DataTable") || code.Contains("DataSet"))
            {
                report.Findings.Add("Usage of Legacy Data Structures (DataTable/DataSet) detected.");
                report.LegacyScore += 20;
            }

            // Check for System.Web (Old ASP.NET)
            if (code.Contains("System.Web"))
            {
                report.Findings.Add("Dependency on System.Web detected (Not compatible with .NET Core).");
                report.LegacyScore += 100; // Critical blocker
            }

            // Check for ArrayList
            if (code.Contains("ArrayList"))
            {
                report.Findings.Add("Usage of non-generic ArrayList detected.");
                report.LegacyScore += 10;
            }

            // Technical Debt: Generic Catch
            if (Regex.IsMatch(code, @"catch\s*\(\s*Exception\s+\w+\s*\)"))
            {
                report.TechnicalDebtIndicators.Add("Generic Exception catching detected.");
                report.LegacyScore += 5;
            }

            // Technical Debt: Thread.Sleep
            if (code.Contains("Thread.Sleep"))
            {
                report.TechnicalDebtIndicators.Add("Synchronous Thread.Sleep detected.");
                report.LegacyScore += 10;
            }

            return report;
        }
    }
}
