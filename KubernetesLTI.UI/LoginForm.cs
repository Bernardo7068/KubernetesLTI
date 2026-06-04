using System;
using System.Drawing;
using System.Windows.Forms;
using KubernetesLTI.UI.Manager;
using System.Linq;
using System.IO;

namespace KubernetesLTI.UI
{
    public partial class LoginForm : Form
    {
        public string SelectedKubeconfig { get; private set; } = string.Empty;
        private string _tempYamlPath = string.Empty;

        public LoginForm()
        {
            InitializeComponent();
            CarregarProfiles();
        }

        private void CarregarProfiles()
        {
            if (cmbClusters == null) return;
            
            cmbClusters.Items.Clear();
            var profiles = ProfileManager.LoadProfiles();
            foreach (var p in profiles) cmbClusters.Items.Add(p.Name);
            if (cmbClusters.Items.Count > 0) cmbClusters.SelectedIndex = 0;
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "Kubeconfig (*.yaml;*.yml)|*.yaml;*.yml|Todos os ficheiros (*.*)|*.*" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _tempYamlPath = ofd.FileName;
                if (lblSelectedFile != null)
                {
                    lblSelectedFile.Text = $"📄 {Path.GetFileName(_tempYamlPath)}";
                    lblSelectedFile.ForeColor = ColorTextDark;
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (txtNewName == null || string.IsNullOrWhiteSpace(txtNewName.Text) || string.IsNullOrEmpty(_tempYamlPath))
            {
                MessageBox.Show("Preencha o nome do ambiente e selecione um ficheiro YAML válido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ProfileManager.AddProfile(txtNewName.Text.Trim(), _tempYamlPath);
                txtNewName.Clear();
                
                if (lblSelectedFile != null)
                {
                    lblSelectedFile.Text = "Nenhum ficheiro selecionado";
                    lblSelectedFile.ForeColor = ColorTextMuted;
                }
                
                _tempYamlPath = string.Empty;
                CarregarProfiles();
                MessageBox.Show("Cluster registado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Falha ao guardar perfil: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            if (cmbClusters?.SelectedItem == null) return;

            var name = cmbClusters.SelectedItem.ToString();
            var profile = ProfileManager.LoadProfiles().FirstOrDefault(p => p.Name == name);

            if (profile != null && File.Exists(profile.ConfigFilePath))
            {
                SelectedKubeconfig = profile.ConfigFilePath;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("O ficheiro de configuração deste perfil não foi encontrado no disco.", "Erro de Configuração", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // O TRUQUE MÁGICO: Este método redesenha o menu e apaga o azul do Windows!
        private void CmbClusters_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || cmbClusters == null) return;

            // Verifica se o rato está em cima do item ou se ele está selecionado
            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            // Se estiver selecionado usa o cinza suave (ColorSelection), caso contrário usa branco puro
            Color itemBgColor = isSelected ? ColorSelection : Color.White;

            // Pinta o fundo do item
            using (var brush = new SolidBrush(itemBgColor))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            // Desenha o texto por cima com o Grafite Escuro
            TextRenderer.DrawText(
                e.Graphics,
                cmbClusters.Items[e.Index]?.ToString() ?? string.Empty,
                cmbClusters.Font,
                e.Bounds,
                ColorTextDark,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter
            );
        }
    }
}
