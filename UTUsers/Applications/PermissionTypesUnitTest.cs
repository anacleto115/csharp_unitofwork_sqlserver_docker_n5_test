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
    public class PermissionTypesUnitTest
    {
        private PermissionTypes entity;
        private readonly IApplication IApplication;

        public PermissionTypesUnitTest()
        {
            IApplication = new PermissionTypesApplication();
        }

        [TestMethod]
        public void Execute()
        {
            Entity();
            Insert();
        }

        public void Entity()
        {
            entity = new PermissionTypes();
            entity.Name = "UT" + DateTime.Now;
            entity.Value = "UT" + DateTime.Now;
            entity.CreateDate = DateTime.Now;
        }

        public void Insert()
        {
            var data = new Dictionary<string, object>();
            data["Entity"] = JsonHelper.ConvertToString(entity);
            var response = ((IPermissionTypesApplication)IApplication)
                .Validate(data);
            if (response.ContainsKey("Error"))
                throw new Exception("No passed");
        }
    }
}