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
    public class EmployeesUnitTest
    {
        private Employees entity;
        private readonly IHandlerCommand IHandlerCommand;

        public EmployeesUnitTest()
        {
            IHandlerCommand = new EmployeesCommand(
                new EmployeesRepository(
                new UnitOfWork(
                new ConfigurationManager())),
                new EmployeesApplication());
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
            var response = IHandlerCommand.Insert(data);
            if (response.ContainsKey("Error"))
                throw new Exception("No passed");
            entity = (Employees)response["Entity"];
        }

        public void Update()
        {
            var data = new Dictionary<string, object>();
            entity.Password = "Nbdf/*+sdfsd4534sd";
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