using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using XLRaterContracts.Models.Recommendation;

namespace XLRaterUI.ViewModels
{
    public class RecommendationItemVM : INotifyPropertyChanged
    {
        public RecommendationItem Source { get; }

        // =====================================================
        // DISPLAY → INTERNAL STRATEGY MAPS
        // =====================================================

        private static readonly Dictionary<string, string> TextCleaningMap =
            new Dictionary<string, string>
            {
                { "Proper Case", "trim_propercase" },
                { "Lower Case", "lowercase" },
                { "Upper Case", "uppercase" },
                { "Snake Case", "snake_case" }
            };

        private static readonly Dictionary<string, string> MissingValueMap =
            new Dictionary<string, string>
            {
                { "Mean", "mean" },
                { "Median", "median" },
                { "Mode", "mode" },
                { "ML Regression", "ml_regression" },
                { "ML Classification", "ml_classifier" }
            };

        private static readonly Dictionary<string, string> OutlierMap =
            new Dictionary<string, string>
            {
                { "IQR Clip", "iqr_clip" },
                { "IQR Remove", "iqr_remove" },
                { "Z-Score Clip", "zscore_clip" },
                { "Winsorize", "winsorize" }
            };



        // =====================================================
        // CONSTRUCTOR
        // =====================================================

        public RecommendationItemVM(RecommendationItem source)
        {
            Source = source;

            if (Source.Action == null)
                Source.Action = new RecommendedAction();

            if (Source.Action.Rationale == null)
                Source.Action.Rationale = new RecommendationRationale();

            ApplyIssue(Source.Issue ?? DataIssueType.None);
        }

        // =====================================================
        // ISSUE
        // =====================================================

        public IReadOnlyList<string> IssueOptions => new[]
        {
            DataIssueType.None,
            DataIssueType.MissingValues,
            DataIssueType.Outliers,
            DataIssueType.CategoricalCleaning,
            DataIssueType.EncodingRequired
        };

        public string Issue
        {
            get => Source.Issue;
            set
            {
                if (Source.Issue == value)
                    return;

                Source.Issue = value;
                ApplyIssue(value);
                NotifyAll();
            }
        }

        // =====================================================
        // BASIC BINDINGS
        // =====================================================

        public string Column => Source.Column;
        public string Action => Source.Action.Action;
        public double Confidence => Source.Confidence;

        public string Reason =>
            Source.Action?.Rationale?.Explanation
            ?? Source.Reason
            ?? string.Empty;

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(); }
        }

        // =====================================================
        // STRATEGY (ObservableCollection – CORRECT)
        // =====================================================

        public ObservableCollection<string> StrategyOptions { get; }
            = new ObservableCollection<string>();

        private string _selectedStrategy;
        public string SelectedStrategy
        {
            get => _selectedStrategy;
            set
            {
                if (_selectedStrategy == value)
                    return;

                _selectedStrategy = value;
                Source.Action.Strategy = ResolveStrategy(value);
                UpdateRationale(Source.Action.Strategy);

                NotifyStrategy();
            }
        }

        // =====================================================
        // ISSUE → ACTION → STRATEGY  ✅ FIXED
        // =====================================================

        private void ApplyIssue(string issue)
        {
            StrategyOptions.Clear();

            switch (issue)
            {
                case DataIssueType.CategoricalCleaning:
                    Source.Action.Action = "clean_text";

                    AddOptions(new[]
                    {
                "Proper Case",
                "Lower Case",
                "Upper Case",
                "Snake Case"
            });

                    _selectedStrategy = "Proper Case";
                    Source.Action.Strategy = "trim_propercase";
                    UpdateRationale("trim_propercase");
                    break;

                case DataIssueType.MissingValues:
                    Source.Action.Action = "impute_missing";

                    AddOptions(new[]
                    {
                "Mean",
                "Median",
                "Mode",
                "ML Regression",
                "ML Classification"
            });

                    _selectedStrategy = "Mode";
                    Source.Action.Strategy = "mode";
                    UpdateRationale("mode");
                    break;

                case DataIssueType.Outliers:
                    Source.Action.Action = "outlier_treatment";

                    AddOptions(new[]
                    {
                "IQR Clip",
                "IQR Remove",
                "Z-Score Clip",
                "Winsorize"
            });

                    // 🔑 RESPECT PYTHON RECOMMENDATION
                    var internalStrategy =
                        string.IsNullOrEmpty(Source.Action.Strategy)
                            ? "iqr_clip"
                            : Source.Action.Strategy;

                    _selectedStrategy =
                        internalStrategy == "iqr_remove" ? "IQR Remove" :
                        internalStrategy == "zscore_clip" ? "Z-Score Clip" :
                        internalStrategy == "winsorize" ? "Winsorize" :
                        "IQR Clip";

                    Source.Action.Strategy = internalStrategy;
                    UpdateRationale(internalStrategy);
                    break;

                case DataIssueType.EncodingRequired:
                    Source.Action.Action = "encode";

                    AddOptions(new[] { "label", "one_hot" });

                    _selectedStrategy = "label";
                    Source.Action.Strategy = "label";
                    break;

                default:
                    Source.Action.Action = "manual";
                    _selectedStrategy = null;
                    Source.Action.Strategy = null;
                    Source.Confidence = 0.0;
                    break;
            }

            OnPropertyChanged(nameof(SelectedStrategy));
            OnPropertyChanged(nameof(Reason));
            OnPropertyChanged(nameof(Confidence));
        }


        // =====================================================
        // SAFE ADD (ObservableCollection)
        // =====================================================

        private void AddOptions(IEnumerable<string> options)
        {
            foreach (var o in options)
                StrategyOptions.Add(o);
        }

        // =====================================================
        // STRATEGY RESOLUTION
        // =====================================================

        private static string ResolveStrategy(string display)
        {
            
            if (TextCleaningMap.TryGetValue(display, out var v)) return v;
            if (MissingValueMap.TryGetValue(display, out v)) return v;
            if (OutlierMap.TryGetValue(display, out var o)) return o;
            return display;
        }

        // =====================================================
        // RATIONALE / CONFIDENCE
        // =====================================================

        private void UpdateRationale(string strategy)
        {
            switch (strategy)
            {
                case "mean": Explain("Mean assumes symmetric distribution", 0.80); break;
                case "median": Explain("Median is robust to skew/outliers", 0.85); break;
                case "mode": Explain("Mode preserves frequent value", 0.70); break;
                case "ml_regression": Explain("ML regression prediction", 0.90); break;
                case "ml_classifier": Explain("ML classification prediction", 0.88); break;
                case "trim_propercase": Explain("Standardizes casing & spacing", 0.95); break;
                case "lowercase": Explain("Converts text to lowercase", 0.90); break;
                case "uppercase": Explain("Converts text to uppercase", 0.90); break;
                case "snake_case": Explain("ML / SQL friendly format", 0.92); break;
                case "iqr_clip": Explain("Clips values outside the IQR range", 0.90);break;
                case "iqr_remove":Explain("Removes rows containing extreme outliers", 0.85);break;
                case "zscore_clip":Explain("Clips values beyond ±3 standard deviations", 0.88);break;
                case "winsorize":Explain("Caps extreme values using percentiles", 0.92);break;
                default: Explain("No rationale available", 0.50); break;
            }
        }

        private void Explain(string text, double confidence)
        {
            Source.Action.Rationale.Explanation = text;
            Source.Confidence = confidence;
        }

        // =====================================================
        // NOTIFY HELPERS
        // =====================================================

        private void NotifyAll()
        {
            OnPropertyChanged();
            OnPropertyChanged(nameof(Action));
            OnPropertyChanged(nameof(StrategyOptions));
            OnPropertyChanged(nameof(SelectedStrategy));
            OnPropertyChanged(nameof(Reason));
            OnPropertyChanged(nameof(Confidence));
        }

        private void NotifyStrategy()
        {
            OnPropertyChanged(nameof(SelectedStrategy));
            OnPropertyChanged(nameof(Reason));
            OnPropertyChanged(nameof(Confidence));
        }

        // =====================================================
        // INotifyPropertyChanged
        // =====================================================

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
