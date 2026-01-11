using LIBApplicationCore.Applications;
using LIBDomainEntities;
using LIBLogs;
using LIBUtilities;
using System;
using System.Collections.Generic;
using Action = LIBUtilities.Action;

namespace LIBApplicationContext.Applications
{
    public class PermissionsApplication : IPermissionsApplication
    {
        public Dictionary<string, object> Validate(Dictionary<string, object> data)
        {
            var response = new Dictionary<string, object>();
            try
            {
                if (!data.ContainsKey("Entity"))
                {
                    response["Message"] = "lbMissingInfo";
                    response["Action"] = Action.ERROR;
                    return response;
                }
                data["Entity"] = JsonHelper.ConvertToObject<Permissions>(
                    data["Entity"].ToString());

                var entity = (Permissions)data["Entity"];
                if (string.IsNullOrWhiteSpace(entity.Name) ||
                    string.IsNullOrWhiteSpace(entity.Description) ||
                    entity.PermissionType == 0)
                {
                    response["Message"] = "lbMissingInfo";
                    response["Action"] = Action.ERROR;
                    return response;
                }
                return data;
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