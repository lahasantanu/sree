using System.Collections.Generic;

namespace XLRaterCore.Analytics
{
    public interface IPythonPdfTextExtractor
    {
        List<Dictionary<string, object>> ExtractText(string pdfPath);
    }

    public interface IPythonPdfTableExtractor
    {
        List<Dictionary<string, object>> ExtractTables(string pdfPath);
    }

}
