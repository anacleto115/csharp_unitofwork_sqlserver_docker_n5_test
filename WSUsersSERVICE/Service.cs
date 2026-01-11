using LIBApplicationCore.Applications;
using LIBDomainContext;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;

namespace WSUsersSERVICE
{
    public class Service : ControllerBase
    {
        protected IHandlerCommand IHandlerCommand;
        protected IHandlerQuery IHandlerQuery;
        protected IKafkaApplication IKafkaApplication;
        
        protected string GetValue()
        {
            return new StreamReader(Request.Body).ReadToEnd().ToString();
        }

        public virtual Dictionary<string, object> LoadSettings()
        {
            var data = new Dictionary<string, object>();
            return data;
        }
    }
}