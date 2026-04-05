using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace XLRaterContracts.Models.Cleaning
{
    public class CleaningResult
    {
        [JsonProperty("status")]
        public string Status { get; set; }   // "ok" | "error"

        [JsonProperty("preview")]
        public CleaningPreview Preview { get; set; }

        [JsonProperty("cleaned_data")]
        public CleanedData CleanedData { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("traceback")]
        public string Traceback { get; set; }

        [JsonProperty("metrics")]
        public Dictionary<string, object> Metrics { get; set; }

        [JsonIgnore]
        public bool IsSuccess =>
            string.Equals(Status, "ok", StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public bool IsError =>
            string.Equals(Status, "error", StringComparison.OrdinalIgnoreCase);
    }

    public class CleanedData
    {
        [JsonProperty("columns")]
        public List<string> Columns { get; set; }

        [JsonProperty("rows")]
        public List<List<object>> Rows { get; set; }
    }
}
