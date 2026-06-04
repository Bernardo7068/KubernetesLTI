using k8s;
using k8s.Models;
using KubernetesLTI.Core.Exceptions;
using KubernetesLTI.Core.Manager;
using KubernetesLTI.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace KubernetesLTI.Core.Services
{
    public class NamespaceService(string? kubeconfigPath = null)
    {
        private readonly string? _kubeconfigPath = kubeconfigPath;

        public async Task<List<NamespaceModel>> GetNamespacesAsync()
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                var nsList = await client.CoreV1.ListNamespaceAsync();
                var result = new List<NamespaceModel>();

                foreach (var item in nsList.Items)
                {
                    result.Add(new NamespaceModel
                    {
                        Name = item.Metadata.Name,
                        Status = item.Status.Phase,
                        CreationTime = item.Metadata.CreationTimestamp
                    });
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao listar Namespaces: {ex.Message}", ex);
            }
        }

        public async Task CreateNamespaceAsync(string name)
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                var newNs = new V1Namespace { Metadata = new V1ObjectMeta { Name = name } };
                await client.CoreV1.CreateNamespaceAsync(newNs);
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao criar Namespace '{name}': {ex.Message}", ex);
            }
        }

        public async Task DeleteNamespaceAsync(string name)
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                await client.CoreV1.DeleteNamespaceAsync(name);
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao eliminar Namespace '{name}': {ex.Message}", ex);
            }
        }
    }
}