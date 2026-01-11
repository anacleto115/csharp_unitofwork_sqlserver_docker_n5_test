using System.Collections.Generic;

namespace LIBDomainContext
{
    public interface IHandlerCommand : IHandler
    {
        Dictionary<string, object> Insert(Dictionary<string, object> data);
        Dictionary<string, object> Update(Dictionary<string, object> data);
        Dictionary<string, object> Delete(Dictionary<string, object> data);
    }
}