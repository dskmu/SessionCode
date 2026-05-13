using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SessionShPP
{
    internal class VirtualServer
    {
        public int CPU { get; set; }
        public int Memory { get; set; }
        public string OperatingSystem { get; set; }
        public List<string> NetworkConfiguration { get; set; } = new();
        public List<string> AdditionalOptions { get; set; } = new();


        public string GetServerDetails()
        {
            StringBuilder details = new StringBuilder();

            details.AppendLine($"CPU: {CPU} cores");
            details.AppendLine($"Memory: {Memory} GB");
            details.AppendLine($"Operating System: {OperatingSystem}");

            details.AppendLine("Network Configuration:");
            foreach (var config in NetworkConfiguration)
            {
                details.AppendLine($"- {config}");
            }

            details.AppendLine("Additional Options:");
            foreach (var option in AdditionalOptions)
            {
                details.AppendLine($"- {option}");
            }

            return details.ToString();
        }

    }
}
