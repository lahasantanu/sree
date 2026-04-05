using System.Text;

namespace XLRaterCore.AI
{
    public static class InsightsPromptBuilder
    {
        public static string Build(string dataPreview, InsightMode mode)
        {
            string instruction;

            switch (mode)
            {
                case InsightMode.Summary:
                    instruction = "Provide a concise business summary of the data.";
                    break;

                case InsightMode.ChartNarration:
                    instruction = "Describe the key visual trends as if narrating a chart.";
                    break;

                case InsightMode.AnomalyDetection:
                    instruction = "Identify anomalies, outliers, or unusual patterns.";
                    break;

                case InsightMode.CfoSummary:
                    instruction = "Write a CFO-style executive summary highlighting financial insights.";
                    break;

                case InsightMode.VarianceExplanation:
                    instruction = "Explain major variances and drivers of change.";
                    break;

                case InsightMode.WhyChange:
                    instruction = "Explain possible reasons why the observed changes occurred.";
                    break;

                default:
                    instruction = "Provide useful analytical insights.";
                    break;
            }

            var sb = new StringBuilder();

            sb.AppendLine("You are a senior data analyst.");
            sb.AppendLine("Analyze the dataset preview and provide insights.");
            sb.AppendLine();
            sb.AppendLine("INSTRUCTIONS:");
            sb.AppendLine(instruction);
            sb.AppendLine("- Be concise and business-focused.");
            sb.AppendLine("- Do not restate raw data.");
            sb.AppendLine("- Highlight key signals.");
            sb.AppendLine();
            sb.AppendLine("DATA PREVIEW:");
            sb.AppendLine(dataPreview);
            sb.AppendLine();
            sb.AppendLine("INSIGHTS:");

            return sb.ToString();
        }
    }
}