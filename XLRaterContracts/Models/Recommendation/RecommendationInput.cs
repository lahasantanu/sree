using System.Collections.Generic;

namespace XLRaterContracts.Models.Recommendation
{
    public class RecommendationInput
    {
        public string DatasetName { get; set; }

        public int RowCount { get; set; }

        public List<ColumnRecommendationInput> Columns { get; set; }
            = new List<ColumnRecommendationInput>();
    }
}
