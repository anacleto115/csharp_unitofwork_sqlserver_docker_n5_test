using LIBUtilities;

namespace UTUsers.Core
{
    public class ConfigurationManager : IConfigurationManager
    {
        public string AppSetting(string key)
        {
            return System.Configuration.ConfigurationManager.ConnectionStrings[key].ToString();
        }
    }
}
