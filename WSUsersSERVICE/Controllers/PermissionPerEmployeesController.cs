using LIBApplicationCore.Applications;
using LIBApplicationCore.Commands;
using LIBApplicationCore.Queries;
using LIBDomainContext;
using LIBLogs;
using LIBServiceCore;
using LIBUtilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using Kafka = LIBUtilities.Kafka;

namespace WSUsersSERVICE.Controllers
{
    public class PermissionPerEmployeesController : Service, IPermissionPerEmployeesService
    {
        public PermissionPerEmployeesController(IPermissionPerEmployeesCommand iPermissionPerEmployeesCommand,
            IPermissionPerEmployeesQuery iPermissionPerEmployeesQuery, IKafkaApplication iKafkaApplication)
        {
            this.IHandlerCommand = iPermissionPerEmployeesCommand;
            this.IHandlerQuery = iPermissionPerEmployeesQuery;
            this.IKafkaApplication = iKafkaApplication;
        }

        [HttpPost]
        [Route("api/[controller]/Find")]
        public string Find()
        {
            var response = new Dictionary<string, object>();
            try
            {
                var income = GetValue();
                var data = JsonHelper.ConvertToObject(income);
                LoadSettings();
                response = IHandlerQuery.Find(data);
                if (!response.ContainsKey("Error"))
                {
                    data["Audit"] = Kafka.get.ToString();
                    IKafkaApplication.Insert(data);
                }
                return JsonHelper.ConvertToString(response);
            }
            catch (Exception ex)
            {
                LogsHelper.Log(ex);
                response["Error"] = ex.ToString();
                response["Response"] = "ERROR";
                return JsonHelper.ConvertToString(response);
            }
        }

        [HttpPost]
        [Route("api/[controller]/List")]
        public string List()
        {
            var response = new Dictionary<string, object>();
            try
            {
                var income = GetValue();
                var data = JsonHelper.ConvertToObject(income);
                LoadSettings();
                response = IHandlerQuery.List(data);
                if (!response.ContainsKey("Error"))
                {
                    data["Audit"] = Kafka.get.ToString();
                    IKafkaApplication.Insert(data);
                }
                return JsonHelper.ConvertToString(response);
            }
            catch (Exception ex)
            {
                LogsHelper.Log(ex);
                response["Error"] = ex.ToString();
                response["Response"] = "ERROR";
                return JsonHelper.ConvertToString(response);
            }
        }

        [HttpPost]
        [Route("api/[controller]/Where")]
        public string Where()
        {
            var response = new Dictionary<string, object>();
            try
            {
                var income = GetValue();
                var data = JsonHelper.ConvertToObject(income);
                LoadSettings();
                response = IHandlerQuery.Where(data);
                if (!response.ContainsKey("Error"))
                {
                    data["Audit"] = Kafka.get.ToString();
                    IKafkaApplication.Insert(data);
                }
                return JsonHelper.ConvertToString(response);
            }
            catch (Exception ex)
            {
                LogsHelper.Log(ex);
                response["Error"] = ex.ToString();
                response["Response"] = "ERROR";
                return JsonHelper.ConvertToString(response);
            }
        }

        [HttpPost]
        [Route("api/[controller]/Insert")]
        public string Insert()
        {
            var response = new Dictionary<string, object>();
            try
            {
                var income = GetValue();
                var data = JsonHelper.ConvertToObject(income);
                LoadSettings();
                response = IHandlerCommand.Insert(data);
                if (!response.ContainsKey("Error"))
                {
                    data["Audit"] = Kafka.request.ToString();
                    IKafkaApplication.Insert(data);
                }
                return JsonHelper.ConvertToString(response);
            }
            catch (Exception ex)
            {
                LogsHelper.Log(ex);
                response["Error"] = ex.ToString();
                response["Response"] = "ERROR";
                return JsonHelper.ConvertToString(response);
            }
        }

        [HttpPost]
        [Route("api/[controller]/Update")]
        public string Update()
        {
            var response = new Dictionary<string, object>();
            try
            {
                var income = GetValue();
                var data = JsonHelper.ConvertToObject(income);
                LoadSettings();
                response = IHandlerCommand.Update(data);
                if (!response.ContainsKey("Error"))
                {
                    data["Audit"] = Kafka.modify.ToString();
                    IKafkaApplication.Insert(data);
                }
                return JsonHelper.ConvertToString(response);
            }
            catch (Exception ex)
            {
                LogsHelper.Log(ex);
                response["Error"] = ex.ToString();
                response["Response"] = "ERROR";
                return JsonHelper.ConvertToString(response);
            }
        }

        [HttpPost]
        [Route("api/[controller]/Delete")]
        public string Delete()
        {
            var response = new Dictionary<string, object>();
            try
            {
                var income = GetValue();
                var data = JsonHelper.ConvertToObject(income);
                LoadSettings();
                response = IHandlerCommand.Delete(data);
                if (!response.ContainsKey("Error"))
                {
                    data["Audit"] = Kafka.request.ToString();
                    IKafkaApplication.Insert(data);
                }
                return JsonHelper.ConvertToString(response);
            }
            catch (Exception ex)
            {
                LogsHelper.Log(ex);
                response["Error"] = ex.ToString();
                response["Response"] = "ERROR";
                return JsonHelper.ConvertToString(response);
            }
        }
    }
}