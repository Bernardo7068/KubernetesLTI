using System;

namespace KubernetesLTI.Core.Models
{
    public class NodeMetricsModel
    {
        public string NodeName { get; set; } = string.Empty;
        
        // CPU
        public string CpuUsage { get; set; } = "0";
        public string CpuCapacity { get; set; } = "0";
        public double CpuPercentage { get; set; }
        
        // Memory
        public string MemoryUsage { get; set; } = "0";
        public string MemoryCapacity { get; set; } = "0";
        public double MemoryPercentage { get; set; }
        
        // Disk
        public string DiskUsage { get; set; } = "0";
        public string DiskCapacity { get; set; } = "0";
        public double DiskPercentage { get; set; }

        public string Status { get; set; } = "Unknown";
    }
}
