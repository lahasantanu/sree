using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XLRaterCore.Python
{
    public interface IPythonRunner
    {
        string Execute(string scriptName, string jsonInput);
    }
}