using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterContracts.Models.Cleaning
{
    public class CleaningOptions
    { 
        [JsonProperty("preview")]
        public bool Preview { get; set; } 

        [JsonProperty("apply")] 
        public bool Apply { get; set; }
    }
}
