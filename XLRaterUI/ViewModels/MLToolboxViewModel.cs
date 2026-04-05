using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

using XLRaterContracts.Models.Recommendation;
using XLRaterCore.Stores;
using XLRaterUI.ViewModels;
using XLRaterUI.Common;

namespace XLRaterUI.ViewModels   // ← or your actual namespace
{
    public class MLToolboxViewModel
    {
        public ObservableCollection<RecommendationItemVM> Recommendations { get; }

        public ICommand PreviewCommand { get; }
        public ICommand ApplyCommand { get; }

        // Injected by XLRater (not UI)
        public Action<List<RecommendationItem>, bool, bool> ExecuteCleaning { get; set; }

        public MLToolboxViewModel()
        {
            // 🔑 Constructor must be EMPTY of data logic
            Recommendations = new ObservableCollection<RecommendationItemVM>();

            PreviewCommand =
             new RelayCommand(
                 _ => Run(preview: true),
                 _ => Recommendations.Any(r => r.IsSelected));

            ApplyCommand =
                new RelayCommand(
                    _ => Run(preview: false),
                    _ => Recommendations.Any(r => r.IsSelected));
        }

        // 🔑 Explicit load — called ONLY after ML button click
        public void LoadRecommendations(RecommendationOutput recs)
        {
            Recommendations.Clear();

            if (recs == null || recs.Recommendations == null)
                return;

            foreach (var r in recs.Recommendations)
                Recommendations.Add(new RecommendationItemVM(r));
        }

        private void Run(bool preview)
        {
            var selected =
                Recommendations
                    .Where(r => r.IsSelected)
                    .Select(r => r.Source)
                    .ToList();

            if (selected.Count == 0)
                return;

            ExecuteCleaning?.Invoke(
                selected,
                preview,
                !preview);
        }
    }

}

