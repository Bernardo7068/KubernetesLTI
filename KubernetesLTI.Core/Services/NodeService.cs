using k8s;
using KubernetesLTI.Core.Exceptions;
using KubernetesLTI.Core.Manager;
using KubernetesLTI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KubernetesLTI.Core.Services
{
    public class NodeService(string? kubeconfigPath = null)
    {
        private readonly string? _kubeconfigPath = kubeconfigPath;

        public async Task<List<NodeModel>> GetNodesAsync()
        {
            try
            {
                var client = KubernetesClientManager.GetClient(_kubeconfigPath);
                var nodeList = await client.CoreV1.ListNodeAsync();
                var result = new List<NodeModel>();

                foreach (var item in nodeList.Items)
                {
                    var readyCondition = item.Status.Conditions?.FirstOrDefault(c => c.Type == "Ready");
                    string status = readyCondition != null && readyCondition.Status == "True" ? "Ready" : "Not Ready";
                    var internalIp = item.Status.Addresses?.FirstOrDefault(a => a.Type == "InternalIP")?.Address ?? "N/A";

                    result.Add(new NodeModel
                    {
                        Name = item.Metadata.Name,
                        Status = status,
                        IPAddress = internalIp,
                        OsImage = item.Status.NodeInfo.OsImage,
                        KubeletVersion = item.Status.NodeInfo.KubeletVersion,
                        CpuCapacity = item.Status.Capacity.TryGetValue("cpu", out var cpu) ? cpu.ToString() : "N/A",
                        MemoryCapacity = item.Status.Capacity.TryGetValue("memory", out var mem) ? mem.ToString() : "N/A",
                        CreationTime = item.Metadata.CreationTimestamp
                    });
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new KubernetesApiException($"Erro ao listar Nós: {ex.Message}", ex);
            }
        }
    }
}