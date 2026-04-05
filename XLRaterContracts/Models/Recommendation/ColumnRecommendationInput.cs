namespace XLRaterContracts.Models.Recommendation
{
    public class ColumnRecommendationInput
    {
        public string Name { get; set; }

        public string DataType { get; set; }

        public bool IsNumeric { get; set; }

        public bool IsCategorical { get; set; }

        public double MissingRatio { get; set; }

        public int UniqueCount { get; set; }

        public bool HasOutliers { get; set; }

        // Optional stats (safe defaults)
        public double? Mean { get; set; }

        public double? StdDev { get; set; }

        public double? Skew { get; set; }

        public double? Kurtosis { get; set; }
        public int MissingCount { get; set; }
        public int OutlierCount { get; set; }
    }
}
