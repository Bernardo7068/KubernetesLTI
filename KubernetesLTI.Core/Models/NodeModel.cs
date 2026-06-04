using System;

namespace KubernetesLTI.Core.Models
{
    public class NodeModel
    {
        public required string Name { get; set; }
        public required string Status { get; set; }
        public required string IPAddress { get; set; }
        public required string OsImage { get; set; }
        public string? KubeletVersion { get; set; }
        public string? CpuCapacity { get; set; }
        public string? MemoryCapacity { get; set; }
        public DateTime? CreationTime { get; set; }

        public string Age => CreationTime.HasValue ? CalculateAge(CreationTime.Value) : "N/A";

        private string CalculateAge(DateTime creation)
        {
            var diff = DateTime.UtcNow - creation;
            if (diff.TotalDays >= 1) return $"{(int)diff.TotalDays}d";
            if (diff.TotalHours >= 1) return $"{(int)diff.TotalHours}h";
            return $"{(int)diff.TotalMinutes}m";
        }
    }
}
