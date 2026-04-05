using Newtonsoft.Json;
using System.Collections.Generic;

namespace XLRaterContracts.Models.Profiler
{
    public class DataProfileResult
    {
        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("dataset")]
        public DatasetInfo Dataset { get; set; }

        // 🔥 FIX – profiler JSON uses "profile"
        [JsonProperty("profile")]
        public List<ColumnProfile> Columns { get; set; }
            = new List<ColumnProfile>();

    }
}
