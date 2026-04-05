using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterContracts.Models.Recommendation
{
    public class RecommendationOutput
    {
        [JsonProperty("version")]
        public string Version { get; set; }
        [JsonProperty("engine")] public string Engine { get; set; }
        [JsonProperty("dataset_id")] public string DatasetId { get; set; }
        [JsonProperty("recommendations")] public List<RecommendationItem> Recommendations { get; set; }
        [JsonProperty("summary")] public RecommendationSummary Summary { get; set; }
    }

}
