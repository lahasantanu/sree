using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterContracts.Models.Cleaning
{
    public class CleaningPreviewSample
    {
        public int Row { get; set; }

        // column → before/after
        public Dictionary<string, CellChange> Changes { get; set; }
          = new Dictionary<string, CellChange>();
    }

}
