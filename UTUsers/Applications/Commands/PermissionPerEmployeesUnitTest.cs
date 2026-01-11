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
    public class PermissionPerEmployeesUnitTest
    {
        private PermissionPerEmployees entity;
        private readonly IHandlerCommand IHandlerCommand;

        public PermissionPerEmployeesUnitTest()
        {
            IHandlerCommand = new PermissionPerEmployeesCommand(
                new PermissionPerEmployeesRepository(
                new UnitOfWork(
                new ConfigurationManager())),
                new PermissionPerEmployeesApplication());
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
            entity = new PermissionPerEmployees();
            entity.Permission = 3;
            entity.Employee = 2;
            entity.CreateDate = DateTime.Now;
        }

        public void Insert()
        {
            var data = new Dictionary<string, object>();
            data["Entity"] = JsonHelper.ConvertToString(entity);
            var response = IHandlerCommand.Insert(data);
            if (response.ContainsKey("Error"))
                throw new Exception("No passed");
            entity = (PermissionPerEmployees)response["Entity"];
        }

        public void Update()
        {
            var data = new Dictionary<string, object>();
            entity.CreateDate = DateTime.Now;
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