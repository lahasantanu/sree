using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterContracts.Models.Profiler
{
    public class MissingInfo
    {
        [JsonProperty("count")]
        public int Count { get; set; }
        [JsonProperty("pct")]
        public double Pct { get; set; }
    }
}

