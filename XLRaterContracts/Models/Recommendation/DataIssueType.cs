using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterContracts.Models.Recommendation
{
    public static class DataIssueType
    {
        public const string None = "None";
        public const string MissingValues = "Missing Values";
        public const string Outliers = "Outliers";
        public const string CategoricalCleaning = "Categorical Cleaning";
        public const string EncodingRequired = "Encoding Required";
        public const string Duplicates = "Duplicates";
    }



}
