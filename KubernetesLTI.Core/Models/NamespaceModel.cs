using System;

namespace KubernetesLTI.Core.Models
{
    public class NamespaceModel
    {
        public required string Name { get; set; }
        public required string Status { get; set; }
        public DateTime? CreationTime { get; set; }
    }
}
