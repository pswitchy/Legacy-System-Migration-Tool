namespace LegacySystemMigrationTool.Core.Models
{
    public class AnalysisReport
    {
        public string FilePath { get; set; }
        public int LegacyScore { get; set; }
        public List<string> Findings { get; set; } = new List<string>();
        public List<string> TechnicalDebtIndicators { get; set; } = new List<string>();
    }

    public class AnalysisRequest
    {
        public string SourceCode { get; set; }
        public string FilePath { get; set; }
    }
}
