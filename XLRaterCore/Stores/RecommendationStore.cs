using XLRaterContracts.Models.Recommendation;

namespace XLRaterCore.Stores
{
    /// <summary>
    /// In-memory store for RecommendationOutput
    /// Lifetime: Excel session
    /// </summary>
    public sealed class RecommendationStore
    {
        private static readonly RecommendationStore _current =
            new RecommendationStore();

        public static RecommendationStore Current => _current;

        private RecommendationOutput _recommendations;

        private RecommendationStore() { }

        public void Set(RecommendationOutput recommendations)
        {
            _recommendations = recommendations;
        }

        public RecommendationOutput Get()
        {
            return _recommendations;
        }

        public bool HasData => _recommendations != null;

        public void Clear()
        {
            _recommendations = null;
        }
    }
}
