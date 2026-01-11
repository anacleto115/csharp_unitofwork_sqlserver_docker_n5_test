using LIBApplicationCore.Queries;
using LIBDomainContext;
using LIBDomainEntities;
using LIBLogs;
using System;
using System.Collections.Generic;
using System.Linq;
using Action = LIBUtilities.Action;

namespace LIBApplicationContext.Queries
{
    public class PermissionsQuery : IPermissionsQuery
    {
        protected IRepository<Permissions> Repository;

        public PermissionsQuery(IRepository<Permissions> repository)
        {
            Repository = repository;
        }

        public Dictionary<string, object> Find(Dictionary<string, object> data)
        {
            var response = new Dictionary<string, object>();
            try
            {
                if (!data.ContainsKey("Id"))
                {
                    response["Message"] = "lbMissingInfo";
                    response["Action"] = Action.ERROR;
                    return response;
                }

                response["Entity"] = Repository.FindById(
                    x => x.Id == Convert.ToInt32(data["Id"]));
                response["Action"] = Action.DATA;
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

        public Dictionary<string, object> List(Dictionary<string, object> data)
        {
            var response = new Dictionary<string, object>();
            try
            {
                response["Entity"] = Repository.All().ToList();
                response["Action"] = Action.DATA;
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

        public Dictionary<string, object> Where(Dictionary<string, object> data)
        {
            var response = new Dictionary<string, object>();
            try
            {
                if (!data.ContainsKey("Name") ||
                    !data.ContainsKey("Description"))
                {
                    response["Message"] = "lbMissingInfo";
                    response["Action"] = Action.ERROR;
                    return response;
                }

                response["Entity"] = Repository.Where(
                    x => x.Name.Contains(data["Name"].ToString()) ||
                         x.Description.Contains(data["Description"].ToString())).ToList();
                response["Action"] = Action.DATA;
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