using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices
{
    public interface IConfigurationService
    {
        void LoadConfigs();
        void SaveConfigs();
        void LoadPathConfig();
        void SavePathConfig();
        void LoadSystemConfig();
        void SaveSystemConfig();
    }
}
