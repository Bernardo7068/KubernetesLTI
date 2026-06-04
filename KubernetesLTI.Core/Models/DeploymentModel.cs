using System;

namespace KubernetesLTI.Core.Models
{
    public class DeploymentModel
    {
        public required string Name { get; set; }
        public required string Namespace { get; set; }
        public int? Replicas { get; set; }
        public int? AvailableReplicas { get; set; }
        public string? Image { get; set; }
        public DateTime? CreationTime { get; set; }

        public string Status => $"{AvailableReplicas ?? 0}/{Replicas ?? 0} Ready";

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
