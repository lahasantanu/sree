using XLRaterCore.Analytics;

namespace XLRaterCore.Runtime
{
    public static class DuckDbRuntime
    {
        private static NativeDuckDbExecutor _executor;

        public static NativeDuckDbExecutor Executor
        {
            get
            {
                if (_executor == null)
                    _executor = new NativeDuckDbExecutor();

                return _executor;
            }
        }
    }
}