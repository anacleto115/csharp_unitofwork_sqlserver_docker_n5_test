using LIBApplicationCore.Applications;
using LIBLogs;
using System;
using System.Net;
using Confluent.Kafka;
using System.Collections.Generic;
using Action = LIBUtilities.Action;

namespace LIBApplicationContext.Applications
{
    public class KafkaApplication : IKafkaApplication
    {
        private string servers = "host1:9092,host2:9092",
                       topic = "N5Transactions";

        public Dictionary<string, object> Insert(Dictionary<string, object> data)
        {
            var response = new Dictionary<string, object>();
            try
            {
                var config = new ProducerConfig
                {
                    BootstrapServers = servers,
                    ClientId = Dns.GetHostName(),
                };

                var id = Guid.NewGuid().ToString("N");
                var message = data["Audit"].ToString();
                var producer = new ProducerBuilder<string, string>(config).Build();
                producer.Produce(topic, new Message<string, string> { Key = id, Value = message });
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