using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterContracts.Models.Recommendation
{
    public class DetectedIssue
    {
        public string Issue { get; set; }   // MissingValues, Outliers, etc.
        public double Confidence { get; set; }
        public RecommendedAction Action { get; set; }
    }
}
