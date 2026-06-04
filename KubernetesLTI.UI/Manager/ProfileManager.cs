using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace KubernetesLTI.UI.Manager
{
    public class ClusterProfile
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ConfigFilePath { get; set; } = string.Empty;
    }

    public static class ProfileManager
    {
        private static readonly string BasePath = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string ProfilesFolder = Path.Combine(BasePath, "Profiles");
        private static readonly string JsonPath = Path.Combine(BasePath, "clusters.json");

        static ProfileManager()
        {
            if (!Directory.Exists(ProfilesFolder)) Directory.CreateDirectory(ProfilesFolder);
            if (!File.Exists(JsonPath)) File.WriteAllText(JsonPath, "[]");
        }

        public static List<ClusterProfile> LoadProfiles()
        {
            try
            {
                string json = File.ReadAllText(JsonPath);
                return JsonSerializer.Deserialize<List<ClusterProfile>>(json) ?? new List<ClusterProfile>();
            }
            catch { return new List<ClusterProfile>(); }
        }

        public static ClusterProfile AddProfile(string name, string originalYamlPath)
        {
            if (!File.Exists(originalYamlPath)) throw new FileNotFoundException("Ficheiro YAML não encontrado.");

            var profiles = LoadProfiles();
            var id = Guid.NewGuid();
            var newFileName = $"{id}.yaml";
            var destinationPath = Path.Combine(ProfilesFolder, newFileName);

            File.Copy(originalYamlPath, destinationPath, true);

            var newProfile = new ClusterProfile 
            { 
                Id = id, 
                Name = name, 
                ConfigFilePath = destinationPath 
            };

            profiles.Add(newProfile);
            SaveProfiles(profiles);
            return newProfile;
        }

        private static void SaveProfiles(List<ClusterProfile> profiles)
        {
            string json = JsonSerializer.Serialize(profiles, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(JsonPath, json);
        }
    }
}
