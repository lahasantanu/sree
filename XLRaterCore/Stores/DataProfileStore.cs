using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XLRaterContracts.Models.Profiler;

namespace XLRaterCore.Stores
    {
        public class DataProfileStore
        {
        public static DataProfileStore Current { get; }
      = new DataProfileStore();

        private DataProfileResult _profile;

            public void Set(DataProfileResult profile)
            {
                _profile = profile;
            }

            public DataProfileResult Get()
            {
                return _profile;
            }

            public bool HasProfile => _profile != null;
        }
    }

