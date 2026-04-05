using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterContracts.Models.Cleaning
{
    public class CleaningAction
    {
        [JsonProperty("column")]
        public string Column { get; set; }

        [JsonProperty("action")]
        public string Action { get; set; }

        [JsonProperty("strategy")] 
        public string Strategy { get; set; } 

        [JsonProperty("params")] 
        public Dictionary<string, object> Params { get; set; }
    }
}
