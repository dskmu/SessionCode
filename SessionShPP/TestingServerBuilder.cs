using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionShPP
{
    internal class TestingServerBuilder : IServerBuilder
    {
        private VirtualServer _server;
        public TestingServerBuilder()
        {
            _server = new VirtualServer();

            SetCPU(4);
            SetMemory(16);
            SetOperatingSystem("Ubuntu Testing");

            SetNetworkConfiguration(new List<string>
            {
                "Testing Network",
                "Internal Access"
            });

            SetAdditionalOptions(new List<string>
            {
                "Logging Enabled",
                "Test Environment"
            });
        }
        public void SetCPU(int cpu)
        {
            _server.CPU = cpu;
        }
        public void SetMemory(int memory)
        {
            _server.Memory = memory;
        }
        public void SetOperatingSystem(string operatingSystem)
        {
            _server.OperatingSystem = operatingSystem;
        }
        public void SetNetworkConfiguration(List<string> networkConfiguration)
        {
            _server.NetworkConfiguration = networkConfiguration;
        }
        public void SetAdditionalOptions(List<string> additionalOptions)
        {
            _server.AdditionalOptions = additionalOptions;
        }
        public VirtualServer Build()
        {
            return _server;
        }
    }
}
