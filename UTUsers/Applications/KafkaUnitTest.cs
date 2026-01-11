using LIBApplicationContext.Applications;
using LIBApplicationCore.Applications;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using Kafka = LIBUtilities.Kafka;

namespace UTUsers.Applications
{
    [TestClass]
    public class KafkaUnitTest
    {
        private readonly IKafkaApplication IKafkaApplication;

        public KafkaUnitTest()
        {
            IKafkaApplication = new KafkaApplication();
        }

        [TestMethod]
        public void Execute()
        {
            var data = new Dictionary<string, object>();
            data["Audit"] = Kafka.request;
            var response = IKafkaApplication.Insert(data);
            if (response.ContainsKey("Error"))
                throw new Exception("No passed");
        }
    }
}
