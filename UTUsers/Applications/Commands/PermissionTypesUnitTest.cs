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
    public class PermissionTypesUnitTest
    {
        private PermissionTypes entity;
        private readonly IHandlerCommand IHandlerCommand;

        public PermissionTypesUnitTest()
        {
            IHandlerCommand = new PermissionTypesCommand(
                new PermissionTypesRepository(
                new UnitOfWork(
                new ConfigurationManager())),
                new PermissionTypesApplication());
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
            entity = new PermissionTypes();
            entity.Name = "UT" + DateTime.Now;
            entity.Value = "UT" + DateTime.Now;
            entity.CreateDate = DateTime.Now;
        }

        public void Insert()
        {
            var data = new Dictionary<string, object>();
            data["Entity"] = JsonHelper.ConvertToString(entity);
            var response = IHandlerCommand.Insert(data);
            if (response.ContainsKey("Error"))
                throw new Exception("No passed");
            entity = (PermissionTypes)response["Entity"];
        }

        public void Update()
        {
            var data = new Dictionary<string, object>();
            entity.Value = "UT" + DateTime.Now;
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