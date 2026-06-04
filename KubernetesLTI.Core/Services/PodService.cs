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
    public class PodService(string? kubeconfigPath = null)
    {
        private readonly string? _kubeconfigPath = kubeconfigPath;

        public async Task<List<PodModel>> GetPodsAsync(string namespaceName = "default")
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                var podList = string.IsNullOrEmpty(namespaceName) || namespaceName == "Todos"
                    ? await client.CoreV1.ListPodForAllNamespacesAsync()
                    : await client.CoreV1.ListNamespacedPodAsync(namespaceName);

                var result = new List<PodModel>();
                foreach (var item in podList.Items)
                {
                    var container = item.Spec.Containers.FirstOrDefault();
                    var restartCount = item.Status.ContainerStatuses?.Sum(s => s.RestartCount) ?? 0;

                    result.Add(new PodModel
                    {
                        Name = item.Metadata.Name,
                        Namespace = item.Metadata.NamespaceProperty,
                        Status = item.Status.Phase,
                        IP = item.Status.PodIP ?? "Pendente",
                        NodeName = item.Spec.NodeName,
                        Image = container?.Image,
                        RestartCount = restartCount,
                        CreationTime = item.Metadata.CreationTimestamp
                    });
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao listar Pods: {ex.Message}", ex);
            }
        }

        public async Task CreatePodAsync(string name, string image = "nginx", string namespaceName = "default")
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                V1Pod pod = new()
                {
                    Metadata = new V1ObjectMeta { Name = name },
                    Spec = new V1PodSpec { Containers = [new V1Container { Name = name, Image = image }] }
                };
                await client.CoreV1.CreateNamespacedPodAsync(pod, namespaceName);
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao criar Pod '{name}': {ex.Message}", ex);
            }
        }

        public async Task DeletePodAsync(string name, string namespaceName = "default")
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                await client.CoreV1.DeleteNamespacedPodAsync(name, namespaceName);
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao eliminar Pod '{name}': {ex.Message}", ex);
            }
        }

        public async Task<string> GetPodLogsAsync(string name, string namespaceName = "default")
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                using var response = await client.CoreV1.ReadNamespacedPodLogWithHttpMessagesAsync(name, namespaceName, tailLines: 200);
                using var reader = new System.IO.StreamReader(response.Body);
                return await reader.ReadToEndAsync();
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao obter logs do Pod '{name}': {ex.Message}", ex);
            }
        }
    }
}