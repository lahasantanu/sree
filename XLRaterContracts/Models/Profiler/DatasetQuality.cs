using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterContracts.Models.Profiler
{
    public class DatasetQuality
    { 
        [JsonProperty("missing_pct")] 
        public double MissingPct { get; set; } 

        [JsonProperty("duplicate_rows")] 
        public int DuplicateRows { get; set; } 

        [JsonProperty("issues")] 
        public List<string> Issues { get; set; }
    }
}
