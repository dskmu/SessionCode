using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionShPP
{
    internal interface IServerBuilder
    {
        void SetCPU(int cpu);
        void SetMemory(int memory);
        void SetOperatingSystem(string operatingSystem);
        void SetNetworkConfiguration(List<string> networkConfiguration);
        void SetAdditionalOptions(List<string> additionalOptions);
        VirtualServer Build();
    }
}
