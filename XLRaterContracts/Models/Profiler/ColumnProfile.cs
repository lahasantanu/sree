using Newtonsoft.Json;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace XLRaterContracts.Models.Profiler
{
    public class ColumnProfile
    {
        // =============================
        // BASIC COLUMN INFO
        // =============================

        [JsonProperty("column")]
        public string Name { get; set; }

        [JsonProperty("dtype")]
        public string DType { get; set; }

        [JsonProperty("role")]
        public string Role { get; set; }

        // =============================
        // DATA COMPLETENESS
        // =============================

        [JsonProperty("nulls")]
        public int Nulls { get; set; }

        [JsonProperty("non_nulls")]
        public int NonNulls { get; set; }

        [JsonProperty("missing_pct")]
        public double MissingPct { get; set; }

        // =============================
        // CARDINALITY
        // =============================

        [JsonProperty("distinct")]
        public int DistinctCount { get; set; }

        [JsonProperty("row_count")]
        public int RowCount { get; set; }

        // =============================
        // NUMERIC STATISTICS
        // =============================

        [JsonProperty("mean")]
        public double? Mean { get; set; }

        [JsonProperty("std")]
        public double? Std { get; set; }

        [JsonProperty("skew")]
        public double? Skew { get; set; }

        [JsonProperty("min")]
        public string Min { get; set; }

        [JsonProperty("max")]
        public string Max { get; set; }

        // =============================
        // OUTLIER METRICS
        // =============================

        [JsonProperty("outliers_iqr")]
        public int? OutliersIQR { get; set; }

        [JsonProperty("outliers_z")]
        public int? OutliersZ { get; set; }

        // =============================
        // CATEGORICAL SAMPLES
        // =============================

        [JsonProperty("top_values")]
        public List<string> TopValues { get; set; } = new List<string>();

        // =============================
        // 🟢 XL++ UI FIELDS
        // =============================

        /// <summary>
        /// Whether column is part of dedupe key
        /// </summary>
        [JsonIgnore]
        public bool IsKey { get; set; }

        /// <summary>
        /// Aggregate options shown in dropdown
        /// </summary>
        [JsonIgnore]
        public ObservableCollection<string> StrategyOptions { get; set; }
            = new ObservableCollection<string>();

        /// <summary>
        /// Selected aggregate strategy
        /// </summary>
        [JsonIgnore]
        public string SelectedStrategy { get; set; }
    }
}