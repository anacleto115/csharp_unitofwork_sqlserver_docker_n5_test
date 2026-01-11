using System.Collections.Generic;

namespace LIBApplicationCore.Applications
{
    public interface IEmployeesApplication : IApplication 
    {
        Dictionary<string, object> Validate(Dictionary<string, object> data);
    }
}