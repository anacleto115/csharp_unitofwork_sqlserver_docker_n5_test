using LIBDomainEntities;
using System;
using System.Collections.Generic;
using LIBDomainContext;
using LIBApplicationCore.Applications;
using LIBLogs;
using LIBApplicationCore.Commands;
using Action = LIBUtilities.Action;

namespace LIBApplicationContext.Commands
{
    public class PermissionPerEmployeesCommand : IPermissionPerEmployeesCommand
    {
        private readonly IRepository<PermissionPerEmployees> Repository;
        private readonly IPermissionPerEmployeesApplication Application;

        public PermissionPerEmployeesCommand(IRepository<PermissionPerEmployees> repository,
            IPermissionPerEmployeesApplication application)
        {
            Repository = repository;
            Application = application;
        }

        public Dictionary<string, object> Delete(Dictionary<string, object> data)
        {
            var response = new Dictionary<string, object>();
            try
            {
                response = Application.Validate(data);
                if (response.ContainsKey("Error"))
                    return response;

                var entity = (PermissionPerEmployees)data["Entity"];
                Repository.Delete(entity);
                Repository.SaveChanges();
                Repository.Detached(entity);

                response["Entity"] = entity;
                response["Action"] = Action.DELETED;
                return response;
            }
            catch (Exception ex)
            {
                LogsHelper.Log(ex);
                response["Error"] = ex.ToString();
                response["Action"] = Action.ERROR;
                return response;
            }
        }

        public Dictionary<string, object> Insert(Dictionary<string, object> data)
        {
            var response = new Dictionary<string, object>();
            try
            {
                response = Application.Validate(data);
                if (response.ContainsKey("Error"))
                    return response;

                var entity = (PermissionPerEmployees)data["Entity"];
                Repository.Add(entity);
                Repository.SaveChanges();
                Repository.Detached(entity);

                response["Entity"] = entity;
                response["Action"] = Action.INSERTED;
                return response;
            }
            catch (Exception ex)
            {
                LogsHelper.Log(ex);
                response["Error"] = ex.ToString();
                response["Action"] = Action.ERROR;
                return response;
            }
        }

        public Dictionary<string, object> Update(Dictionary<string, object> data)
        {
            var response = new Dictionary<string, object>();
            try
            {
                response = Application.Validate(data);
                if (response.ContainsKey("Error"))
                    return response;

                var entity = (PermissionPerEmployees)data["Entity"];
                Repository.Update(entity);
                Repository.SaveChanges();
                Repository.Detached(entity);

                response["Entity"] = entity;
                response["Action"] = Action.UPDATED;
                return response;
            }
            catch (Exception ex)
            {
                LogsHelper.Log(ex);
                response["Error"] = ex.ToString();
                response["Action"] = Action.ERROR;
                return response;
            }
        }
    }
}