using LIBUtilities;
using System;

namespace WSUsersSERVICE
{
    public class ConfigurationManager : IConfigurationManager
    {
        public string AppSetting(string key)
        {
            return Startup.Configuration
                .GetSection("Settings").GetSection(key).Value;
        }
    }
}