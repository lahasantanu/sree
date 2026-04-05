namespace XLRaterContracts.Models.Profiler
{
    public class Stats
    {
        public double? Min { get; set; }
        public double? Max { get; set; }
        public double? Mean { get; set; }
        public double? StdDev { get; set; }
        public double? CV { get; set; }
        public double? Skew { get; set; }
        public double? Kurtosis { get; set; }
        public int? Unique { get; set; }
        public int Nulls { get; set; }
        public double MissingPct { get; set; }
    }
}
