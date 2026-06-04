using System;
using System.Collections.Generic;
using System.Text;

namespace KubernetesLTI.Core.Exceptions
{
    public class KubernetesApiException : Exception
    {
        public KubernetesApiException(string message) : base(message) { }
        public KubernetesApiException(string message, Exception innerException) : base(message, innerException) { }
    }
}