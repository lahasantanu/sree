using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterContracts.Models.Cleaning
{
    public class CellChange
    {
        [JsonProperty("before")]
        public object Before { get; set; }

        [JsonProperty("after")]
        public object After { get; set; }
    }
}
