using System.Collections.Generic;

namespace LIBApplicationCore.Applications
{
    public interface IKafkaApplication : IApplication 
    {
        Dictionary<string, object> Insert(Dictionary<string, object> data);
    }
}