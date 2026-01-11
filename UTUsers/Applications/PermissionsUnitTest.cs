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
    public class PermissionsUnitTest
    {
        private Permissions entity;
        private readonly IApplication IApplication;

        public PermissionsUnitTest()
        {
            IApplication = new PermissionsApplication();
        }

        [TestMethod]
        public void Execute()
        {
            Entity();
            Insert();
        }

        public void Entity()
        {
            entity = new Permissions();
            entity.Name = "UT" + DateTime.Now;
            entity.Description = "UT" + DateTime.Now;
            entity.PermissionType = 1;
            entity.CreateDate = DateTime.Now;
        }

        public void Insert()
        {
            var data = new Dictionary<string, object>();
            data["Entity"] = JsonHelper.ConvertToString(entity);
            var response = ((IPermissionsApplication)IApplication)
                .Validate(data);
            if (response.ContainsKey("Error"))
                throw new Exception("No passed");
        }
    }
}