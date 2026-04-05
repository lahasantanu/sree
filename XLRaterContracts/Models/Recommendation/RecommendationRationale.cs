using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterContracts.Models.Recommendation
{
    public class RecommendationRationale
    {
        public double MissingPct { get; set; }
        public double? Skew { get; set; }
        public int? Outliers { get; set; }

        public string Explanation { get; set; }
    }

}
