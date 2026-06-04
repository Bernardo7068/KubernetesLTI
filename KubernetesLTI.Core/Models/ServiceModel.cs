using System;

namespace KubernetesLTI.Core.Models
{
    public class ServiceModel
    {
        public required string Name { get; set; }
        public required string Namespace { get; set; }
        public required string Type { get; set; }
        public required string ClusterIP { get; set; }
        public DateTime? CreationTime { get; set; }
    }
}
