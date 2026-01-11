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
    public class PermissionPerEmployeesUnitTest
    {
        private PermissionPerEmployees entity;
        private readonly IApplication IApplication;

        public PermissionPerEmployeesUnitTest()
        {
            IApplication = new PermissionPerEmployeesApplication();
        }

        [TestMethod]
        public void Execute()
        {
            Entity();
            Insert();
        }

        public void Entity()
        {
            entity = new PermissionPerEmployees();
            entity.Permission = 3;
            entity.Employee = 2;
            entity.CreateDate = DateTime.Now;
        }

        public void Insert()
        {
            var data = new Dictionary<string, object>();
            data["Entity"] = JsonHelper.ConvertToString(entity);
            var response = ((IPermissionPerEmployeesApplication)IApplication)
                .Validate(data);
            if (response.ContainsKey("Error"))
                throw new Exception("No passed");
        }
    }
}