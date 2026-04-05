using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterContracts.Models.Cleaning
{
    public class CleaningMetrics
    {
        [JsonProperty("missing_before")]
        public double MissingBefore { get; set; }
        [JsonProperty("missing_after")] 
        public double MissingAfter { get; set; }
        [JsonProperty("outliers_before")] 
        public int OutliersBefore { get; set; }
        [JsonProperty("outliers_after")] 
        public int OutliersAfter { get; set; } 
    }
}
