using System.Collections.Generic;

namespace XLRaterContracts.Models.Recommendation
{
    public class RecommendedAction
    {
        public string Action { get; set; }
        public string Strategy { get; set; }

        public Dictionary<string, object> Params { get; set; }
            = new Dictionary<string, object>();

        public List<StrategyAlternative> Alternatives { get; set; }
            = new List<StrategyAlternative>();

        // ✅ ADD THIS
        public RecommendationRationale Rationale { get; set; }
    }

    public static class RecommendationActionType
    {
        public const string CleanOutliers = "CleanOutliers";
        public const string FillMissing = "FillMissing";
        public const string Encode = "Encode";
    }

}
