using System.Collections.Generic;

namespace LIBDomainContext
{
    public interface IHandlerQuery : IHandler
    {
        Dictionary<string, object> List(Dictionary<string, object> data);
        Dictionary<string, object> Find(Dictionary<string, object> data);
        Dictionary<string, object> Where(Dictionary<string, object> data);
    }
}