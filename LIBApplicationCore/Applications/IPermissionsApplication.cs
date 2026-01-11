using System.Collections.Generic;

namespace LIBApplicationCore.Applications
{
    public interface IPermissionsApplication : IApplication 
    {
        Dictionary<string, object> Validate(Dictionary<string, object> data);
    }
}