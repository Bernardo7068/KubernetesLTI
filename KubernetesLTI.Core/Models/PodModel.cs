using System;

namespace KubernetesLTI.Core.Models
{
    public class PodModel
    {
        public required string Name { get; set; }
        public required string Namespace { get; set; }
        public required string Status { get; set; }
        public required string IP { get; set; }
        public string? NodeName { get; set; }
        public string? Image { get; set; }
        public int RestartCount { get; set; }
        public DateTime? CreationTime { get; set; }
        
        // Formatado para exibição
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
