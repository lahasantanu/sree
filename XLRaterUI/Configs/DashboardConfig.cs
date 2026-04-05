using System.Collections.Generic;
using Newtonsoft.Json;

namespace XLRaterUI.Configs
{
    public class DashboardConfig
    {
        [JsonProperty("destinationAddress")]
        public string DestinationAddress { get; set; }

        [JsonProperty("refRange")]
        public string RefRange { get; set; }

        [JsonProperty("txtBoxTop")]
        public string Top { get; set; }

        [JsonProperty("ListBoxFields")]
        public List<string> Fields { get; set; }

        [JsonProperty("ListBoxSelectedColumn")]
        public List<string> SelectedColumns { get; set; }

        [JsonProperty("ListBoxOrderBy")]
        public List<string> OrderBy { get; set; }

        [JsonProperty("ListBoxGroupBy")]
        public List<string> GroupBy { get; set; }

        [JsonProperty("txtBoxWhere")]
        public string Where { get; set; }

        [JsonProperty("chkBoxTranspose")]
        public bool Transpose { get; set; }
        
        [JsonProperty("IsQuery")]
        public bool IsQuery { get; set; }
        
        [JsonProperty("Query")]
        public string Query { get; set; }
        
        [JsonProperty("Slicer")]
        public string Slicers { get; set; }
    }
}
