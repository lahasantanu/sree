using System;

namespace XLRaterCore.Analytics
{
    /// <summary>
    /// Enterprise staging strategy:
    /// Preserve raw values exactly as ingested.
    /// No automatic date coercion.
    /// Typing must be explicit and user-controlled.
    /// </summary>
    public sealed class DuckDbDateNormalizer
    {
        public DuckDbDateNormalizer(NativeDuckDbExecutor executor)
        {
            // Executor intentionally unused
            // Kept for backward compatibility / DI wiring
        }

        /// <summary>
        /// Date normalization intentionally disabled.
        /// </summary>
        public void AutoNormalizeDateColumns(string tableName)
        {
            // NO-OP (by design)
        }

        /// <summary>
        /// Refresh intentionally disabled.
        /// </summary>
        public void RefreshNormalizedTable(string tableName)
        {
            // NO-OP (by design)
        }
    }
}
