using System;

namespace XLRaterContracts
{
    public static class DateFormatCatalog
    {
        public static readonly string[] DateFormats =
        {
            "%Y-%m-%d",   // 2023-01-15
            "%d-%m-%Y",   // 15-01-2023
            "%m-%d-%Y",   // 01-15-2023
            "%d/%m/%Y",   // 15/01/2023
            "%m/%d/%Y",   // 1/15/2023
            "%Y/%m/%d"    // 2023/01/15
        };
    }
}
