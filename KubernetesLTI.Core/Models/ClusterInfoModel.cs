using System;
using System.Collections.Generic;
using System.Text;

namespace KubernetesLTI.Core.Models
{
    public class ClusterInfoModel
    {
        public int TotalNodes { get; set; }
        public int TotalPods { get; set; }
        public int TotalNamespaces { get; set; }
        public int TotalDeployments { get; set; }
        public string CpuTotal { get; set; } = "0";
        public string MemoryTotal { get; set; } = "0";
    }
}
