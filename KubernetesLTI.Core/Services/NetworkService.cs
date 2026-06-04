using k8s;
using k8s.Models;
using KubernetesLTI.Core.Exceptions;
using KubernetesLTI.Core.Manager;
using KubernetesLTI.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KubernetesLTI.Core.Services
{
    public class NetworkService(string? kubeconfigPath = null)
    {
        private readonly string? _kubeconfigPath = kubeconfigPath;

        public async Task<List<ServiceModel>> GetServicesAsync(string namespaceName = "default")
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                var svcList = string.IsNullOrEmpty(namespaceName) || namespaceName == "Todos"
                    ? await client.CoreV1.ListServiceForAllNamespacesAsync()
                    : await client.CoreV1.ListNamespacedServiceAsync(namespaceName);

                var result = new List<ServiceModel>();
                foreach (var item in svcList.Items)
                {
                    result.Add(new ServiceModel
                    {
                        Name = item.Metadata.Name,
                        Namespace = item.Metadata.NamespaceProperty,
                        Type = item.Spec.Type,
                        ClusterIP = item.Spec.ClusterIP,
                        CreationTime = item.Metadata.CreationTimestamp
                    });
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao listar Services: {ex.Message}", ex);
            }
        }

        public async Task CreateServiceAsync(string name, int port = 80, string namespaceName = "default")
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                var service = new V1Service
                {
                    Metadata = new V1ObjectMeta { Name = name },
                    Spec = new V1ServiceSpec
                    {
                        Selector = new Dictionary<string, string> { { "app", name } },
                        Ports = new List<V1ServicePort> { new V1ServicePort { Port = port } },
                        Type = "ClusterIP"
                    }
                };
                await client.CoreV1.CreateNamespacedServiceAsync(service, namespaceName);
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao criar Service '{name}': {ex.Message}", ex);
            }
        }

        public async Task DeleteServiceAsync(string name, string namespaceName = "default")
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                await client.CoreV1.DeleteNamespacedServiceAsync(name, namespaceName);
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao eliminar Service '{name}': {ex.Message}", ex);
            }
        }

        public async Task<List<IngressModel>> GetIngressesAsync(string namespaceName = "default")
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                var ingressList = string.IsNullOrEmpty(namespaceName) || namespaceName == "Todos"
                    ? await client.NetworkingV1.ListIngressForAllNamespacesAsync()
                    : await client.NetworkingV1.ListNamespacedIngressAsync(namespaceName);

                var result = new List<IngressModel>();
                foreach (var item in ingressList.Items)
                {
                    var hosts = new List<string>();
                    foreach (var rule in item.Spec.Rules ?? [])
                    {
                        if (!string.IsNullOrEmpty(rule.Host)) hosts.Add(rule.Host);
                    }

                    result.Add(new IngressModel
                    {
                        Name = item.Metadata.Name,
                        Namespace = item.Metadata.NamespaceProperty,
                        ClassName = item.Spec.IngressClassName ?? "None",
                        Hosts = string.Join(", ", hosts),
                        CreationTime = item.Metadata.CreationTimestamp
                    });
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao listar Ingresses: {ex.Message}", ex);
            }
        }

        public async Task CreateIngressAsync(string name, string host, string serviceName, int servicePort, string namespaceName = "default")
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                var ingress = new V1Ingress
                {
                    Metadata = new V1ObjectMeta { Name = name },
                    Spec = new V1IngressSpec
                    {
                        Rules = new List<V1IngressRule>
                        {
                            new V1IngressRule
                            {
                                Host = host,
                                Http = new V1HTTPIngressRuleValue
                                {
                                    Paths = new List<V1HTTPIngressPath>
                                    {
                                        new V1HTTPIngressPath
                                        {
                                            Path = "/",
                                            PathType = "Prefix",
                                            Backend = new V1IngressBackend
                                            {
                                                Service = new V1IngressServiceBackend
                                                {
                                                    Name = serviceName,
                                                    Port = new V1ServiceBackendPort { Number = servicePort }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                };
                await client.NetworkingV1.CreateNamespacedIngressAsync(ingress, namespaceName);
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao criar Ingress '{name}': {ex.Message}", ex);
            }
        }

        public async Task DeleteIngressAsync(string name, string namespaceName = "default")
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                await client.NetworkingV1.DeleteNamespacedIngressAsync(name, namespaceName);
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao eliminar Ingress '{name}': {ex.Message}", ex);
            }
        }
    }
}