using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using XLRaterContracts.Models.Profiler;
using XLRaterContracts.Models.Recommendation;
using XLRaterUI.Common;

namespace XLRaterUI.ViewModels
{
    public class DeduplicatePanelVM
    {
        public ObservableCollection<DeduplicateColumnVM> Columns { get; }

        public Action<List<RecommendationItem>, bool, bool> ExecuteCleaning { get; set; }

        public ICommand ApplyCommand { get; }

        public DeduplicatePanelVM(List<ColumnProfile> profile)
        {
            Columns = new ObservableCollection<DeduplicateColumnVM>(
                profile.Select(p =>
                {
                    var vm = new DeduplicateColumnVM(
                        p.Name,
                        IsNumeric(p.DType));

                    // ✅ copy dropdown options
                    vm.StrategyOptions = p.StrategyOptions
                        ?? new ObservableCollection<string>();

                    // ✅ default selection (name MUST match XAML)
                    vm.SelectedStrategy =
                        string.IsNullOrEmpty(p.SelectedStrategy)
                            ? "Keep First"
                            : p.SelectedStrategy;

                    return vm;
                }));

            ApplyCommand = new RelayCommand(_ => Apply());
        }

        // =====================================================
        // APPLY
        // =====================================================
        private void Apply()
        {
            var keyColumns =
                Columns
                    .Where(c => c.IsKey)
                    .Select(c => c.Name)
                    .ToList();

            if (keyColumns.Count == 0)
                return;

            var aggregates =
                Columns
                    .Where(c => !c.IsKey)
                    .ToDictionary(
                        c => c.Name,
                        c => MapAggregate(c.SelectedStrategy));

            var dedupItem = new RecommendationItem
            {
                Column = keyColumns[0],
                Issue = DataIssueType.None,
                Confidence = 1.0,
                Action = new RecommendedAction
                {
                    Action = "deduplicate",
                    Strategy = "aggregate",
                    Params = new Dictionary<string, object>
                    {
                        { "keys", keyColumns },
                        { "aggregates", aggregates }
                    }
                }
            };

            ExecuteCleaning?.Invoke(
                new List<RecommendationItem> { dedupItem },
                false,
                true);
        }

        // =====================================================
        // HELPERS
        // =====================================================
        private static bool IsNumeric(string dtype)
        {
            if (string.IsNullOrEmpty(dtype))
                return false;

            dtype = dtype.ToLowerInvariant();

            return dtype.StartsWith("int")
                || dtype.StartsWith("float")
                || dtype.StartsWith("double")
                || dtype.StartsWith("decimal");
        }

        private static string MapAggregate(string uiValue)
        {
            if (string.IsNullOrWhiteSpace(uiValue))
                return "first";

            switch (uiValue.Trim().ToLowerInvariant())
            {
                case "keep first":
                    return "first";

                case "keep last":
                    return "last";

                case "sum":
                    return "sum";

                case "avg":
                case "average":
                    return "mean";   // ⭐ FIXED

                case "min":
                    return "min";

                case "max":
                    return "max";

                case "count":
                    return "count";

                default:
                    return uiValue.ToLowerInvariant();
            }
        }
    }
}