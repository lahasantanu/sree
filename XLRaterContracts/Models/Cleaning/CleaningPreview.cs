using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterContracts.Models.Cleaning
{
    public class CleaningPreview 
    {
        [JsonProperty("rows_changed")]
        public int RowsChanged { get; set; }

        [JsonProperty("columns_changed")]
        public List<string> ColumnsChanged { get; set; }

        [JsonProperty("samples")]
        public List<CleaningPreviewSample> Samples { get; set; }
            = new List<CleaningPreviewSample>();
    }
}
