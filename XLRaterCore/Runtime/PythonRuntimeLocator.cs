using System;
using System.IO;

namespace XLRaterCore.Runtime
{
    public static class PythonRuntimeLocator
    {
        public static string GetRuntimeRoot()
        {
#if DEBUG
            string dev = @"C:\Users\skuch\Documents\GitHub\XL++ 29\";

            if (!Directory.Exists(dev))
                throw new Exception("XL++ root not found: " + dev);

            return dev;
#else
            string programFiles =
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);

            string installRoot = Path.Combine(programFiles, "XL++");

            if (Directory.Exists(installRoot))
                return installRoot;

            throw new Exception(
                "XL++ install folder not found.\n\nExpected:\n" + installRoot);
#endif
        }

        public static string GetPythonFolder()
        {
            string root = GetRuntimeRoot();

            string python = Path.Combine(root, "python-embed");

            if (!Directory.Exists(python))
                throw new Exception("Python runtime missing:\n" + python);

            return python;
        }
    }
}