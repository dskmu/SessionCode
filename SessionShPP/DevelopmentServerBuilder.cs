using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionShPP
{
    internal class DevelopmentServerBuilder : IServerBuilder
    {
        private VirtualServer _server;
        public DevelopmentServerBuilder()
        {
            _server = new VirtualServer();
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
