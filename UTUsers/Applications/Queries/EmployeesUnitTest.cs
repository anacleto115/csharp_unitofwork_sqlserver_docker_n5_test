using LIBApplicationContext.Queries;
using LIBDataContext;
using LIBDataContext.Repositories;
using LIBDomainContext;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using UTUsers.Core;

namespace UTUsers.Applications.Queries
{
    [TestClass]
    public class EmployeesUnitTest
    {
        private readonly IHandlerQuery IHandlerQuery; 

        public EmployeesUnitTest() 
        {
            IHandlerQuery = new EmployeesQuery(
                new EmployeesRepository(
                new UnitOfWork(
                new ConfigurationManager())));
        }

        [TestMethod]
        public void Execute()
        {
            List();
            Find();
            Where();
        }

        public void Find()
        {
            var data = new Dictionary<string, object>();
            data["Id"] = 1;
            var response = IHandlerQuery.Find(data);
            if (response.ContainsKey("Error"))
                throw new Exception("No passed");
        }

        public void Where()
        {
            var data = new Dictionary<string, object>();
            data["FirstName"] = "Andres";
            data["LastName"] = "Holland";
            var response = IHandlerQuery.Where(data);
            if (response.ContainsKey("Error"))
                throw new Exception("No passed");
        }

        public void List()
        {
            var data = new Dictionary<string, object>();
            var response = IHandlerQuery.List(data);
            if (response.ContainsKey("Error"))
                throw new Exception("No passed");
        }
    }
}