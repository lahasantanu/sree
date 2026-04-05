using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterContracts.Models.Recommendation
{
    public class StrategyAlternative
    {
        public string Strategy { get; set; }
        public string Tradeoff { get; set; }
        public string NotRecommendedReason { get; set; }
    }

    public static class OutlierStrategy
    {
        public const string IQR = "IQR";
        public const string ZScore = "ZScore";
        public const string Winsorize = "Winsorize";
    }
    public static class EncodingStrategy
    {
        public const string OneHot = "OneHot";
        public const string Label = "Label";
    }

    public static class TextCleaningStrategy
    {
        public const string TrimProperCase = "trim_propercase";
        public const string LowerCase = "lowercase";
        public const string UpperCase = "uppercase";
        public const string SnakeCase = "snake_case";
    }


}
