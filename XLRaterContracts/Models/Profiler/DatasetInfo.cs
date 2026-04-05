using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterContracts.Models.Profiler
{
    public class DatasetInfo
    {
        [JsonProperty("source")]
        public string Source { get; set; }


        [JsonProperty("sheet")]
        public string Sheet { get; set; }


        [JsonProperty("range")]
        public string Range { get; set; }


        [JsonProperty("rows")]
        public int Rows { get; set; }


        [JsonProperty("columns")]
        public int Columns { get; set; }
    }
}


  
