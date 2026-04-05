using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterContracts.Models.Recommendation
{
   public class RecommendationSummary 
    { 
        [JsonProperty("total_issues")] 
        public int TotalIssues { get; set; } 
        [JsonProperty("auto_fixable")] 
        public int AutoFixable { get; set; } 
        [JsonProperty("manual_review")] 
        public int ManualReview { get; set; }
    }
}
