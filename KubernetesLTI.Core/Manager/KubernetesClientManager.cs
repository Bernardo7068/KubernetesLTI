using k8s;
using System;
using System.IO;

namespace KubernetesLTI.Core.Manager
{
    public static class KubernetesClientManager
    {
        private static IKubernetes? _client;

        private static string? _lastPath;

        public static IKubernetes GetClient(string? configPath = null)
        {
            // Se o caminho mudar ou o cliente for nulo, recria
            if (_client == null || (_lastPath != null && configPath != null && _lastPath != configPath))
            {
                // Se não for passado caminho, usa o padrão
                string path = configPath ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "kubeconfig.yaml");
                _lastPath = path;

                if (!File.Exists(path))
                {
                    throw new FileNotFoundException($"O ficheiro de configuração não foi encontrado em: {path}");
                }

                try
                {
                    var config = KubernetesClientConfiguration.BuildConfigFromConfigFile(path);
                    
                    // IMPORTANTE: Por segurança em ambientes Lab
                    config.SkipTlsVerify = true; 

                    _client = new Kubernetes(config);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Erro ao processar o ficheiro kubeconfig: {ex.Message}", ex);
                }
            }

            return _client!;
        }
    }
}