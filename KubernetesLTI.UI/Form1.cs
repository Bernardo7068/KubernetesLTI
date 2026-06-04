using System;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Linq;
using System.Drawing;
using System.Collections.Generic;
using KubernetesLTI.Core.Services;
using KubernetesLTI.Core.Models;

namespace KubernetesLTI.UI
{
    public partial class Form1 : Form
    {
        private readonly string _kubeconfigPath;
        private readonly DashboardService _dashboardService;
        private readonly NodeService _nodeService;
        private readonly NamespaceService _namespaceService;
        private readonly PodService _podService;
        private readonly DeploymentService _deploymentService;
        private readonly NetworkService _networkService;

        private readonly System.Windows.Forms.Timer _refreshTimer = new();

        public Form1(string kubeconfigPath)
        {
            _kubeconfigPath = kubeconfigPath;

            // Inicializamos os serviços com o caminho específico
            _dashboardService = new DashboardService(kubeconfigPath);
            _nodeService = new NodeService(kubeconfigPath);
            _namespaceService = new NamespaceService(kubeconfigPath);
            _podService = new PodService(kubeconfigPath);
            _deploymentService = new DeploymentService(kubeconfigPath);
            _networkService = new NetworkService(kubeconfigPath);

            InitializeComponent();

            // Aplicar cor de fundo clara às abas
            foreach (TabPage page in tabControl.TabPages) { page.BackColor = ColorBackground; }

            MapearEventosDosBotoes();
            ConfigurarAutoRefresh();
        }

        private void ConfigurarAutoRefresh()
        {
            _refreshTimer.Interval = 30000; // 30 segundos
            _refreshTimer.Tick += async (s, e) => await CarregarTudoAsync();
            _refreshTimer.Start();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            await Task.Delay(500);

            try
            {
                await CarregarTudoAsync();
            }
            catch (Exception ex)
            {
                TratarErro("Inicialização", ex);
            }
        }

        private void MapearEventosDosBotoes()
        {
            if (btnSyncAll != null) btnSyncAll.Click += async (s, e) => await CarregarTudoAsync();
            if (btnRefreshNodes != null) btnRefreshNodes.Click += async (s, e) => await RefreshNodesAsync();
            if (btnRefreshNs != null) btnRefreshNs.Click += async (s, e) => { await RefreshNamespacesAsync(); await PopulateNamespaceDropdownsAsync(); };
            if (btnCreateNs != null) btnCreateNs.Click += async (s, e) => await CreateNamespaceAsync();
            if (btnDeleteNs != null) btnDeleteNs.Click += async (s, e) => await DeleteNamespaceAsync();

            if (btnRefreshPods != null) btnRefreshPods.Click += async (s, e) => await RefreshPodsAsync(cmbFilterPodNs.SelectedItem?.ToString() ?? "Todos");
            if (btnFilterPods != null) btnFilterPods.Click += async (s, e) => await RefreshPodsAsync(cmbFilterPodNs.SelectedItem?.ToString() ?? "Todos");
            if (btnCreatePod != null) btnCreatePod.Click += async (s, e) => await CreatePodAsync();
            if (btnDeletePod != null) btnDeletePod.Click += async (s, e) => await DeletePodAsync();
            if (btnPodLogs != null) btnPodLogs.Click += async (s, e) => await ShowPodLogsAsync();

            if (btnRefreshDeploy != null) btnRefreshDeploy.Click += async (s, e) => await RefreshDeploymentsAsync(cmbFilterDeployNs.SelectedItem?.ToString() ?? "Todos");
            if (btnFilterDeploy != null) btnFilterDeploy.Click += async (s, e) => await RefreshDeploymentsAsync(cmbFilterDeployNs.SelectedItem?.ToString() ?? "Todos");
            if (btnCreateDeploy != null) btnCreateDeploy.Click += async (s, e) => await CreateDeploymentAsync();
            if (btnDeleteDeploy != null) btnDeleteDeploy.Click += async (s, e) => await DeleteDeploymentAsync();

            if (btnRefreshServices != null) btnRefreshServices.Click += async (s, e) => await RefreshServicesAsync(cmbFilterServiceNs.SelectedItem?.ToString() ?? "Todos");
            if (btnFilterServices != null) btnFilterServices.Click += async (s, e) => await RefreshServicesAsync(cmbFilterServiceNs.SelectedItem?.ToString() ?? "Todos");
            if (btnCreateService != null) btnCreateService.Click += async (s, e) => await CreateServiceAsync();
            if (btnDeleteService != null) btnDeleteService.Click += async (s, e) => await DeleteServiceAsync();

            if (btnRefreshIngresses != null) btnRefreshIngresses.Click += async (s, e) => await RefreshIngressesAsync(cmbFilterIngressNs.SelectedItem?.ToString() ?? "Todos");
            if (btnFilterIngresses != null) btnFilterIngresses.Click += async (s, e) => await RefreshIngressesAsync(cmbFilterIngressNs.SelectedItem?.ToString() ?? "Todos");
            if (btnCreateIngress != null) btnCreateIngress.Click += async (s, e) => await CreateIngressAsync();
            if (btnDeleteIngress != null) btnDeleteIngress.Click += async (s, e) => await DeleteIngressAsync();

            if (btnLogout != null) btnLogout.Click += (s, e) => { this.Tag = "LOGOUT"; this.Close(); };

            // Formatação de Status e Percentagens
            dgvPods.CellFormatting += Dgv_StatusCellFormatting;
            dgvNodes.CellFormatting += Dgv_StatusCellFormatting;
            dgvDeployments.CellFormatting += Dgv_StatusCellFormatting;
            dgvDetailedMetrics.CellFormatting += Dgv_MetricsCellFormatting;
        }

        private void Dgv_MetricsCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null || e.CellStyle == null) return;
            string colName = dgvDetailedMetrics.Columns[e.ColumnIndex].Name;

            // Formatar colunas de percentagem (CPU, RAM, DISK)
            if (colName.Contains("Percentage"))
            {
                if (double.TryParse(e.Value.ToString(), out double val))
                {
                    e.Value = $"{(int)Math.Round(val)}%";
                    e.FormattingApplied = true;
                }
            }
        }

        private async Task CarregarTudoAsync()
        {
            lblStatus.Text = "Sincronizando cluster...";
            await RefreshDashboardAsync();
            await RefreshNodesAsync();
            await RefreshNamespacesAsync();
            await PopulateNamespaceDropdownsAsync();
            await RefreshPodsAsync(cmbFilterPodNs.SelectedItem?.ToString() ?? "Todos");
            await RefreshDeploymentsAsync(cmbFilterDeployNs.SelectedItem?.ToString() ?? "Todos");
            await RefreshServicesAsync(cmbFilterServiceNs.SelectedItem?.ToString() ?? "Todos");
            await RefreshIngressesAsync(cmbFilterIngressNs.SelectedItem?.ToString() ?? "Todos");
            lblStatus.Text = $"Última atualização: {DateTime.Now:HH:mm:ss}";
        }

        private async Task PopulateNamespaceDropdownsAsync()
        {
            try
            {
                string currentFilterPod = cmbFilterPodNs.SelectedItem?.ToString() ?? "Todos";
                string currentFilterDeploy = cmbFilterDeployNs.SelectedItem?.ToString() ?? "Todos";
                string currentFilterService = cmbFilterServiceNs.SelectedItem?.ToString() ?? "Todos";
                string currentFilterIngress = cmbFilterIngressNs.SelectedItem?.ToString() ?? "Todos";
                string currentTargetPod = cmbTargetPodNs.SelectedItem?.ToString() ?? "default";
                string currentTargetDeploy = cmbTargetDeployNs.SelectedItem?.ToString() ?? "default";
                string currentTargetService = cmbTargetServiceNs.SelectedItem?.ToString() ?? "default";
                string currentTargetIngress = cmbTargetIngressNs.SelectedItem?.ToString() ?? "default";

                var namespaces = await _namespaceService.GetNamespacesAsync();
                var nsList = namespaces.Select(n => n.Name).ToList();
                List<string> filterList = ["Todos", .. nsList];

                UpdateCombo(cmbFilterPodNs, filterList, currentFilterPod);
                UpdateCombo(cmbFilterDeployNs, filterList, currentFilterDeploy);
                UpdateCombo(cmbFilterServiceNs, filterList, currentFilterService);
                UpdateCombo(cmbFilterIngressNs, filterList, currentFilterIngress);

                UpdateCombo(cmbTargetPodNs, nsList, currentTargetPod);
                UpdateCombo(cmbTargetDeployNs, nsList, currentTargetDeploy);
                UpdateCombo(cmbTargetServiceNs, nsList, currentTargetService);
                UpdateCombo(cmbTargetIngressNs, nsList, currentTargetIngress);
            }
            catch (Exception ex) { TratarErro("Carregar Dropdowns", ex); }
        }

        private void Dgv_StatusCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null || e.CellStyle == null) return;
            string val = e.Value.ToString()?.ToLower() ?? "";
            if (val.Contains("running") || val.Contains("ready") || val.Contains("ativo")) e.CellStyle.ForeColor = ColorSuccess;
            else if (val.Contains("error") || val.Contains("failed") || val.Contains("crash") || val.Contains("terminating")) e.CellStyle.ForeColor = ColorDanger;
            else if (val.Contains("pending") || val.Contains("waiting")) e.CellStyle.ForeColor = Color.Orange;
        }

        private static void UpdateCombo(ComboBox combo, List<string> items, string defaultVal)
        {
            combo.Items.Clear();
            combo.Items.AddRange([.. items]);
            if (combo.Items.Contains(defaultVal)) combo.SelectedItem = defaultVal;
            else if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        }

        // REDESENHADOR CUSTOMIZADO DAS COMBOS (ALTO CONTRASTE)
        private void ComboBox_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || sender == null) return;
            var combo = (ComboBox)sender;

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            // Fundo Menta Claro se selecionado, Branco puro se normal
            Color itemBgColor = isSelected ? ColorSelection : Color.White;

            using (var brush = new SolidBrush(itemBgColor))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            // Texto SEMPRE em Carvão Profundo para contraste estrito e leitura sem esforço
            TextRenderer.DrawText(
                e.Graphics,
                combo.Items[e.Index]?.ToString() ?? "",
                combo.Font!,
                e.Bounds,
                ColorTextDark,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter
            );
        }

        #region OPERAÇÕES CORE API

        private async Task RefreshDashboardAsync()
        {
            try
            {
                var overview = await _dashboardService.GetClusterOverviewAsync();
                var metrics = await _dashboardService.GetDetailedMetricsAsync();

                // Objetos
                lblTotalNodes.Text = overview.TotalNodes.ToString();
                lblTotalPods.Text = overview.TotalPods.ToString();
                lblTotalNamespaces.Text = overview.TotalNamespaces.ToString();
                lblTotalDeployments.Text = overview.TotalDeployments.ToString();

                // Detalhe por Máquina
                dgvDetailedMetrics.DataSource = metrics;

                // Cálculo de Totais Cluster (CPU, RAM, DISK)
                double totalCpuCap = 0, totalCpuUsage = 0;
                double totalMemCap = 0, totalMemUsage = 0;
                double totalDiskCap = 0, totalDiskUsage = 0;

                foreach (var m in metrics)
                {
                    // Parsing simples de volta para cálculo de percentagem global
                    totalCpuCap += ExtractValue(m.CpuCapacity); totalCpuUsage += ExtractValue(m.CpuUsage);
                    totalMemCap += ExtractValue(m.MemoryCapacity); totalMemUsage += ExtractValue(m.MemoryUsage);
                    totalDiskCap += ExtractValue(m.DiskCapacity); totalDiskUsage += ExtractValue(m.DiskUsage);
                }

                UpdateResourceCard(lblCpuTotal, lblCpuPerc, "CPU", totalCpuUsage, totalCpuCap);
                UpdateResourceCard(lblMemTotal, lblMemPerc, "RAM", totalMemUsage, totalMemCap, true);
                UpdateResourceCard(lblDiskTotal, lblDiskPerc, "DISK", totalDiskUsage, totalDiskCap, true);
            }
            catch (Exception ex) { TratarErro("Dashboard", ex); }
        }

        private void UpdateResourceCard(Label lblVal, Label lblPerc, string type, double used, double cap, bool isBytes = false)
        {
            double perc = cap > 0 ? (used / cap) * 100 : 0;
            // Percentagem arredondada às unidades para um look mais limpo
            lblPerc.Text = $"{(int)Math.Round(perc)}%";
            
            // Formatação amigável: Cores para CPU, Bytes para RAM/Disco
            // Escala correta: usado/1000.0 e cap/1000.0 para converter millicores em Cores
            lblVal.Text = isBytes ? $"{FormatValue(used)} / {FormatValue(cap)}" : $"{(used/1000.0):F2} / {(cap/1000.0):F1} Cores";
            
            // Ajustar largura da barra de progresso interna
            var pIn = this.Controls.Find("pIn_" + type + "TOTAL", true).FirstOrDefault() as Panel;
            if (pIn != null && pIn.Parent != null)
            {
                pIn.Width = (int)((Math.Min(100, perc) / 100.0) * pIn.Parent.Width);
                pIn.BackColor = perc > 90 ? Color.Red : perc > 70 ? Color.Orange : pIn.BackColor;
            }
        }

        private double ExtractValue(string s) 
        {
            if (string.IsNullOrEmpty(s)) return 0;
            
            // Normalizar a string: substituir vírgulas por pontos e remover tudo o que não seja dígito ou ponto
            string normalized = s.Replace(',', '.');
            string numericPart = new string(normalized.Where(c => char.IsDigit(c) || c == '.').ToArray());
            
            if (!double.TryParse(numericPart, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double value))
                return 0;

            // Ajustar escala conforme a unidade
            if (s.Contains("Cores")) return value * 1000.0; // Converte para millicores
            if (s.EndsWith("m")) return value; // Já está em millicores
            
            if (s.Contains("GiB")) return value * 1024.0;
            if (s.Contains("TiB")) return value * 1024.0 * 1024.0;
            if (s.Contains("KiB")) return value / 1024.0;
            if (s.Contains(" B")) return value / (1024.0 * 1024.0);

            return value; // Assume MiB como base para memória se não houver sufixo
        }

        private string FormatValue(double valMiB) 
        {
            if (valMiB < 1024) return $"{valMiB:F1} MiB";
            if (valMiB < 1024 * 1024) return $"{(valMiB / 1024.0):F1} GiB";
            return $"{(valMiB / (1024.0 * 1024.0)):F1} TiB";
        }

        private async Task RefreshNodesAsync() { try { dgvNodes.DataSource = await _nodeService.GetNodesAsync(); } catch (Exception ex) { TratarErro("Lista de Nós", ex); } }
        private async Task RefreshNamespacesAsync() { try { dgvNamespaces.DataSource = await _namespaceService.GetNamespacesAsync(); } catch (Exception ex) { TratarErro("Lista de Namespaces", ex); } }
        private async Task RefreshPodsAsync(string ns) { try { dgvPods.DataSource = await _podService.GetPodsAsync(ns); } catch (Exception ex) { TratarErro("Lista de Pods", ex); } }
        private async Task RefreshDeploymentsAsync(string ns) { try { dgvDeployments.DataSource = await _deploymentService.GetDeploymentsAsync(ns); } catch (Exception ex) { TratarErro("Lista de Deployments", ex); } }
        private async Task RefreshServicesAsync(string ns) { try { dgvServices.DataSource = await _networkService.GetServicesAsync(ns); } catch (Exception ex) { TratarErro("Lista de Serviços", ex); } }

        private async Task RefreshIngressesAsync(string ns)
        {
            try { dgvIngresses.DataSource = await _networkService.GetIngressesAsync(ns); }
            catch (Exception ex) { TratarErro("Lista de Ingresses", ex); }
        }

        private async Task CreateNamespaceAsync()
        {
            string name = txtNamespaceName.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;
            try
            {
                await _namespaceService.CreateNamespaceAsync(name);
                txtNamespaceName.Clear(); await RefreshNamespacesAsync(); await PopulateNamespaceDropdownsAsync(); await RefreshDashboardAsync();
            }
            catch (Exception ex) { TratarErro("Criar Namespace", ex); }
        }

        private async Task DeleteNamespaceAsync()
        {
            if (dgvNamespaces.CurrentRow?.DataBoundItem is NamespaceModel item)
            {
                if (MessageBox.Show($"Deseja eliminar o Namespace '{item.Name}'?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No) return;
                try { await _namespaceService.DeleteNamespaceAsync(item.Name); await RefreshNamespacesAsync(); await PopulateNamespaceDropdownsAsync(); await RefreshDashboardAsync(); } catch (Exception ex) { TratarErro("Eliminar Namespace", ex); }
            }
        }

        private async Task CreatePodAsync()
        {
            string ns = cmbTargetPodNs.SelectedItem?.ToString() ?? "default";
            string image = cmbPodImage.Text.Trim();
            string name = txtPodName.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;
            try
            {
                await _podService.CreatePodAsync(name, image, ns);
                txtPodName.Clear(); await RefreshPodsAsync(ns); await RefreshDashboardAsync();
            }
            catch (Exception ex) { TratarErro("Lançar Pod", ex); }
        }

        private async Task DeletePodAsync()
        {
            if (dgvPods.CurrentRow?.DataBoundItem is PodModel item)
            {
                if (MessageBox.Show($"Eliminar Pod '{item.Name}'?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.No) return;
                try { await _podService.DeletePodAsync(item.Name, item.Namespace); await RefreshPodsAsync(item.Namespace); await RefreshDashboardAsync(); } catch (Exception ex) { TratarErro("Eliminar Pod", ex); }
            }
        }

        private async Task CreateDeploymentAsync()
        {
            string ns = cmbTargetDeployNs.SelectedItem?.ToString() ?? "default";
            string image = cmbDeployImage.Text.Trim();
            string name = txtDeployName.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;
            try
            {
                await _deploymentService.CreateDeploymentAsync(name, image, (int)numDeployReplicas.Value, ns);
                txtDeployName.Clear(); await RefreshDeploymentsAsync(ns); await RefreshDashboardAsync();
            }
            catch (Exception ex) { TratarErro("Criar Deployment", ex); }
        }

        private async Task DeleteDeploymentAsync()
        {
            if (dgvDeployments.CurrentRow?.DataBoundItem is DeploymentModel item)
            {
                if (MessageBox.Show($"Eliminar Deployment '{item.Name}'?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.No) return;
                try { await _deploymentService.DeleteDeploymentAsync(item.Name, item.Namespace); await RefreshDeploymentsAsync(item.Namespace); await RefreshDashboardAsync(); } catch (Exception ex) { TratarErro("Eliminar Deployment", ex); }
            }
        }

        private async Task CreateServiceAsync()
        {
            string ns = cmbTargetServiceNs.SelectedItem?.ToString() ?? "default";
            string name = txtServiceName.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;
            try
            {
                await _networkService.CreateServiceAsync(name, (int)numServicePort.Value, ns);
                txtServiceName.Clear(); await RefreshServicesAsync(ns);
            }
            catch (Exception ex) { TratarErro("Criar Serviço", ex); }
        }

        private async Task DeleteServiceAsync()
        {
            if (dgvServices.CurrentRow?.DataBoundItem is ServiceModel item)
            {
                if (MessageBox.Show($"Eliminar Serviço '{item.Name}'?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.No) return;
                try { await _networkService.DeleteServiceAsync(item.Name, item.Namespace); await RefreshServicesAsync(item.Namespace); } catch (Exception ex) { TratarErro("Eliminar Serviço", ex); }
            }
        }

        private async Task CreateIngressAsync()
        {
            string ns = cmbTargetIngressNs.SelectedItem?.ToString() ?? "default";
            if (string.IsNullOrEmpty(txtIngressName.Text)) return;
            try
            {
                await _networkService.CreateIngressAsync(txtIngressName.Text.Trim(), txtIngressHost.Text.Trim(), txtIngressSvc.Text.Trim(), (int)numIngressPort.Value, ns);
                txtIngressName.Clear(); txtIngressHost.Clear(); txtIngressSvc.Clear();
                await RefreshIngressesAsync(ns);
            }
            catch (Exception ex) { TratarErro("Criar Ingress", ex); }
        }

        private async Task DeleteIngressAsync()
        {
            if (dgvIngresses.CurrentRow?.DataBoundItem is IngressModel item)
            {
                if (MessageBox.Show($"Eliminar Ingress '{item.Name}'?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.No) return;
                try { await _networkService.DeleteIngressAsync(item.Name, item.Namespace); await RefreshIngressesAsync(item.Namespace); }
                catch (Exception ex) { TratarErro("Eliminar Ingress", ex); }
            }
        }

        private async Task ShowPodLogsAsync()
        {
            if (dgvPods.CurrentRow?.DataBoundItem is PodModel item)
            {
                try
                {
                    lblStatus.Text = $"A obter logs de {item.Name}...";
                    string logs = await _podService.GetPodLogsAsync(item.Name, item.Namespace);
                    
                    Form logForm =  new Form { Text = $"Logs: {item.Name}", Size = new Size(800, 600), StartPosition = FormStartPosition.CenterParent };
                    TextBox txtLogs = new TextBox { Multiline = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical, ReadOnly = true, Font = new Font("Consolas", 9), Text = logs, BackColor = Color.Black, ForeColor = Color.LightGray };
                    logForm.Controls.Add(txtLogs);
                    logForm.ShowDialog();
                    lblStatus.Text = "Pronto";
                }
                catch (Exception ex) { TratarErro("Logs do Pod", ex); }
            }
        }

        private void TratarErro(string contexto, Exception ex)
        {
            lblStatus.Text = $"ERRO: {contexto}";
            lblStatus.ForeColor = Color.Red;
            MessageBox.Show($"Falha na operação [{contexto}]:\n{ex.Message}", "Erro K8s", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        #endregion
    }
}