using System.Collections.Generic;

namespace XLRaterContracts.Models.Recommendation
{
    public class RecommendationItem
    {
        public string Column { get; set; }
        public string Issue { get; set; }
        public double Confidence { get; set; }
        public string Reason { get; set; }

        // 👇 THIS is the action container
        public RecommendedAction Action { get; set; }

        public List<DetectedIssue> Issues { get; set; }

        public int MlSuitabilityScore { get; set; }
    }

}
