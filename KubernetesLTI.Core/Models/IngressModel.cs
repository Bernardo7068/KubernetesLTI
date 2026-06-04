using System;

namespace KubernetesLTI.Core.Models
{
    public class IngressModel
    {
        public string Name { get; set; } = string.Empty;
        public string Namespace { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string Hosts { get; set; } = string.Empty;
        public DateTime? CreationTime { get; set; }
    }
}
