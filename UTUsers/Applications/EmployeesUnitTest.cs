using LIBApplicationContext.Applications;
using LIBApplicationCore;
using LIBApplicationCore.Applications;
using LIBDomainEntities;
using LIBUtilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UTUsers.Applications
{
    [TestClass]
    public class EmployeesUnitTest
    {
        private Employees entity;
        private readonly IApplication IApplication;

        public EmployeesUnitTest()
        {
            IApplication = new EmployeesApplication();
        }

        [TestMethod]
        public void Execute()
        {
            Entity();
            Insert();
        }

        public void Entity() 
        {
            entity = new Employees();
            entity.SSN = "6456467867";
            entity.FirstName = "UT" + DateTime.Now;
            entity.LastName = "UT" + DateTime.Now;
            entity.Email = "ut@email.com";
            entity.Password = "JHbnv456sdf4-+67";
            entity.CreateDate = DateTime.Now;
        }

        public void Insert()
        {
            var data = new Dictionary<string, object>();
            data["Entity"] = JsonHelper.ConvertToString(entity);
            var response = ((IEmployeesApplication)IApplication)
                .Validate(data);
            if (response.ContainsKey("Error"))
                throw new Exception("No passed");
        }
    }
}