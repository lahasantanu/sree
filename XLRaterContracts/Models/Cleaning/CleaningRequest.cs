using Newtonsoft.Json;
using System.Collections.Generic;

namespace XLRaterContracts.Models.Cleaning
{
    public class CleaningRequest
    {
        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("operation")]
        public string Operation { get; set; }

        [JsonProperty("dataset_id")]
        public string DatasetId { get; set; }

        [JsonProperty("columns")]
        public List<string> Columns { get; set; }

        [JsonProperty("rows")]
        public List<List<object>> Rows { get; set; }

        [JsonProperty("actions")]
        public List<CleaningAction> Actions { get; set; }

        [JsonProperty("options")]
        public CleaningOptions Options { get; set; }
    }
}
