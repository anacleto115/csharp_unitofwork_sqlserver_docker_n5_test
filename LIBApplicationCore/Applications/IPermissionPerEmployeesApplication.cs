using System.Collections.Generic;

namespace LIBApplicationCore.Applications
{
    public interface IPermissionPerEmployeesApplication : IApplication 
    {
        Dictionary<string, object> Validate(Dictionary<string, object> data);
    }
}