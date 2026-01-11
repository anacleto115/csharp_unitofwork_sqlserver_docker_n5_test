using System.Collections.Generic;

namespace LIBApplicationCore.Applications
{
    public interface IPermissionTypesApplication : IApplication 
    {
        Dictionary<string, object> Validate(Dictionary<string, object> data);
    }
}