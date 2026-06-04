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
    public class DeploymentService(string? kubeconfigPath = null)
    {
        private readonly string? _kubeconfigPath = kubeconfigPath;

        public async Task<List<DeploymentModel>> GetDeploymentsAsync(string namespaceName = "default")
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                var deployList = string.IsNullOrEmpty(namespaceName) || namespaceName == "Todos"
                    ? await client.AppsV1.ListDeploymentForAllNamespacesAsync()
                    : await client.AppsV1.ListNamespacedDeploymentAsync(namespaceName);

                var result = new List<DeploymentModel>();
                foreach (var item in deployList.Items)
                {
                    var container = item.Spec.Template.Spec.Containers.FirstOrDefault();

                    result.Add(new DeploymentModel
                    {
                        Name = item.Metadata.Name,
                        Namespace = item.Metadata.NamespaceProperty,
                        Replicas = item.Spec.Replicas,
                        AvailableReplicas = item.Status.AvailableReplicas ?? 0,
                        Image = container?.Image,
                        CreationTime = item.Metadata.CreationTimestamp
                    });
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao listar Deployments: {ex.Message}", ex);
            }
        }

        public async Task CreateDeploymentAsync(string name, string image = "nginx", int replicas = 1, string namespaceName = "default")
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                var deployment = new V1Deployment
                {
                    Metadata = new V1ObjectMeta { Name = name },
                    Spec = new V1DeploymentSpec
                    {
                        Replicas = replicas,
                        Selector = new V1LabelSelector { MatchLabels = new Dictionary<string, string> { { "app", name } } },
                        Template = new V1PodTemplateSpec
                        {
                            Metadata = new V1ObjectMeta { Labels = new Dictionary<string, string> { { "app", name } } },
                            Spec = new V1PodSpec { Containers = new List<V1Container> { new V1Container { Name = name, Image = image } } }
                        }
                    }
                };
                await client.AppsV1.CreateNamespacedDeploymentAsync(deployment, namespaceName);
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao criar Deployment '{name}': {ex.Message}", ex);
            }
        }

        public async Task DeleteDeploymentAsync(string name, string namespaceName = "default")
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                await client.AppsV1.DeleteNamespacedDeploymentAsync(name, namespaceName);
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao eliminar Deployment '{name}': {ex.Message}", ex);
            }
        }
    }
}