using LIBApplicationContext.Applications;
using LIBApplicationContext.Commands;
using LIBDataContext;
using LIBDataContext.Repositories;
using LIBDomainContext;
using LIBDomainEntities;
using LIBUtilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using UTUsers.Core;

namespace UTUsers.Applications.Commands
{
    [TestClass]
    public class PermissionsUnitTest
    {
        private Permissions entity;
        private readonly IHandlerCommand IHandlerCommand;

        public PermissionsUnitTest()
        {
            IHandlerCommand = new PermissionsCommand(
                new PermissionsRepository(
                new UnitOfWork(
                new ConfigurationManager())),
                new PermissionsApplication());
        }

        [TestMethod]
        public void Execute()
        {
            Entity();
            Insert();
            Update();
            Delete();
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
            var response = IHandlerCommand.Insert(data);
            if (response.ContainsKey("Error"))
                throw new Exception("No passed");
            entity = (Permissions)response["Entity"];
        }

        public void Update()
        {
            var data = new Dictionary<string, object>();
            entity.Description = "UT" + DateTime.Now;
            data["Entity"] = JsonHelper.ConvertToString(entity);
            var response = IHandlerCommand.Update(data);
            if (response.ContainsKey("Error"))
                throw new Exception("No passed");
        }

        public void Delete()
        {
            var data = new Dictionary<string, object>();
            data["Entity"] = JsonHelper.ConvertToString(entity);
            var response = IHandlerCommand.Delete(data);
            if (response.ContainsKey("Error"))
                throw new Exception("No passed");
        }
    }
}