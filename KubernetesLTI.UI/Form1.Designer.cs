using System;
using System.Drawing;
using System.Windows.Forms;

namespace KubernetesLTI.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Elementos Globais da Interface
        private TabControl tabControl;
        private Label lblTotalNodes, lblTotalPods, lblTotalNamespaces, lblTotalDeployments, lblCpuTotal, lblMemTotal, lblDiskTotal;
        private Label lblCpuPerc, lblMemPerc, lblDiskPerc;
        private DataGridView dgvNodes, dgvNamespaces, dgvPods, dgvDeployments, dgvServices, dgvIngresses, dgvDetailedMetrics;

        // Botões para Eventos
        private Button btnSyncAll, btnRefreshNodes, btnRefreshNs, btnCreateNs, btnDeleteNs;
        private Button btnRefreshPods, btnFilterPods, btnCreatePod, btnDeletePod, btnPodLogs;
        private Button btnRefreshDeploy, btnFilterDeploy, btnCreateDeploy, btnDeleteDeploy;
        private Button btnRefreshServices, btnFilterServices, btnCreateService, btnDeleteService;
        private Button btnRefreshIngresses, btnFilterIngresses, btnCreateIngress, btnDeleteIngress;
        private Button btnLogout;

        // ComboBoxes (Preenchidas dinamicamente pelo Form1.cs)
        private ComboBox cmbFilterPodNs, cmbFilterDeployNs, cmbFilterServiceNs, cmbFilterIngressNs;
        private ComboBox cmbTargetPodNs, cmbTargetDeployNs, cmbTargetServiceNs, cmbTargetIngressNs;
        private ComboBox cmbPodImage, cmbDeployImage;

        // Inputs de Dados
        private TextBox txtNamespaceName;
        private TextBox txtPodName, txtDeployName;
        private NumericUpDown numDeployReplicas;
        private TextBox txtServiceName;
        private NumericUpDown numServicePort;
        private TextBox txtIngressName, txtIngressHost, txtIngressSvc;
        private NumericUpDown numIngressPort;

        // Status Strip
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;

        // Paleta Enterprise
        private readonly Color ColorPrimary = Color.FromArgb(45, 55, 72);       
        private readonly Color ColorPrimaryHover = Color.FromArgb(26, 32, 44);   
        private readonly Color ColorDark = Color.FromArgb(74, 85, 104);         
        private readonly Color ColorDarkHover = Color.FromArgb(45, 55, 72);
        private readonly Color ColorSuccess = Color.FromArgb(47, 133, 90);       
        private readonly Color ColorSuccessHover = Color.FromArgb(35, 100, 68);
        private readonly Color ColorDanger = Color.FromArgb(160, 54, 54);        
        private readonly Color ColorBackground = Color.FromArgb(247, 249, 250);  
        private readonly Color ColorCardBg = Color.White;
        private readonly Color ColorSelection = Color.FromArgb(226, 232, 240);   
        private readonly Color ColorTextDark = Color.FromArgb(26, 32, 44);
        private readonly Color ColorTextMuted = Color.FromArgb(113, 128, 150);
        private readonly Color ColorBorder = Color.FromArgb(203, 213, 224);

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.Text = "⚡ Kubernetes LTI - Painel de Gestão Central";
            this.MinimumSize = new Size(1100, 750);
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = ColorBackground;

            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel { Text = "Pronto" };
            statusStrip.Items.Add(lblStatus);
            this.Controls.Add(statusStrip);

            tabControl = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold), Padding = new Point(16, 10) };
            this.Controls.Add(tabControl);

            var tabDash = new TabPage(" Dashboard "); SetupDashboardTab(tabDash); tabControl.TabPages.Add(tabDash);
            var tabNodes = new TabPage(" Nós "); SetupNodesTab(tabNodes); tabControl.TabPages.Add(tabNodes);
            var tabNs = new TabPage(" Namespaces "); SetupNamespacesTab(tabNs); tabControl.TabPages.Add(tabNs);
            var tabPods = new TabPage(" Pods "); SetupPodsTab(tabPods); tabControl.TabPages.Add(tabPods);
            var tabDepl = new TabPage(" Deployments "); SetupDeploymentsTab(tabDepl); tabControl.TabPages.Add(tabDepl);
            var tabNet = new TabPage(" Rede (Svc/Ing) "); SetupNetworkingTab(tabNet); tabControl.TabPages.Add(tabNet);
        }

        #region CONSTRUTORES DE LAYOUT

        private void SetupDashboardTab(TabPage page)
        {
            var mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130)); // Objetos
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130)); // Recursos
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Grelha de Máquinas

            // LINHA 1: Objetos do Cluster
            var gridObj = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1 };
            for (int i = 0; i < 4; i++) gridObj.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            gridObj.Controls.Add(CriarCardDashboard("Nós", out lblTotalNodes, ColorPrimary), 0, 0);
            gridObj.Controls.Add(CriarCardDashboard("Pods", out lblTotalPods, ColorSuccess), 1, 0);
            gridObj.Controls.Add(CriarCardDashboard("Namespaces", out lblTotalNamespaces, Color.FromArgb(221, 107, 32)), 2, 0);
            gridObj.Controls.Add(CriarCardDashboard("Deployments", out lblTotalDeployments, Color.FromArgb(107, 70, 193)), 3, 0);

            // LINHA 2: Recursos do Cluster (CPU, RAM, DISK)
            var gridRec = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            for (int i = 0; i < 3; i++) gridRec.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
            gridRec.Controls.Add(CriarCardRecurso("CPU TOTAL", out lblCpuTotal, out lblCpuPerc, Color.FromArgb(49, 130, 206)), 0, 0);
            gridRec.Controls.Add(CriarCardRecurso("RAM TOTAL", out lblMemTotal, out lblMemPerc, Color.FromArgb(214, 158, 46)), 1, 0);
            gridRec.Controls.Add(CriarCardRecurso("DISCO TOTAL", out lblDiskTotal, out lblDiskPerc, Color.FromArgb(56, 178, 172)), 2, 0);

            // LINHA 3: Detalhe por Máquina + Ações Globais
            var panelBottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 10, 0, 0) };
            panelBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75));
            panelBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            var nodeDetailPanel = new Panel { Dock = DockStyle.Fill };
            var lblTitle = new Label { Text = "MÉTRICAS POR NÓ (MAQUINA)", Dock = DockStyle.Top, Height = 30, Font = new Font("Segoe UI Bold", 10), ForeColor = ColorTextDark, TextAlign = ContentAlignment.BottomLeft };
            dgvDetailedMetrics = new DataGridView(); EstilizarTabela(dgvDetailedMetrics);
            nodeDetailPanel.Controls.Add(dgvDetailedMetrics);
            nodeDetailPanel.Controls.Add(lblTitle);

            var globalActionsPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(15, 30, 15, 15) };
            btnSyncAll = new Button { Text = "🔄 Sincronizar Tudo", Width = 220 };
            EstilizarBotao(btnSyncAll, ColorPrimary, ColorPrimaryHover, Color.White);
            
            btnLogout = new Button { Text = "🔌 Trocar Cluster", Width = 220, Margin = new Padding(0, 10, 0, 0) };
            EstilizarBotao(btnLogout, ColorDanger, Color.FromArgb(120, 38, 38), Color.White);

            var lblInfo = new Label { Text = "KubernetesLTI Engine v1.0\nRefresh: 30s", AutoSize = true, ForeColor = ColorTextMuted, Font = new Font("Segoe UI", 8.5f, FontStyle.Italic), Margin = new Padding(4, 20, 0, 0) };

            globalActionsPanel.Controls.AddRange(new Control[] { btnSyncAll, btnLogout, lblInfo });

            panelBottom.Controls.Add(nodeDetailPanel, 0, 0);
            panelBottom.Controls.Add(globalActionsPanel, 1, 0);

            mainLayout.Controls.Add(gridObj, 0, 0);
            mainLayout.Controls.Add(gridRec, 0, 1);
            mainLayout.Controls.Add(panelBottom, 0, 2);
            page.Controls.Add(mainLayout);
        }

        private Panel CriarCardRecurso(string titulo, out Label lblVal, out Label lblPerc, Color color)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = ColorCardBg, Padding = new Padding(15), BorderStyle = BorderStyle.FixedSingle };
            var lblT = new Label { Text = titulo, Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = ColorTextMuted, Dock = DockStyle.Top, Height = 15 };
            lblPerc = new Label { Text = "0%", Font = new Font("Segoe UI Bold", 12), ForeColor = color, Dock = DockStyle.Right, Width = 60, TextAlign = ContentAlignment.MiddleRight };
            lblVal = new Label { Text = "---", Font = new Font("Segoe UI Semibold", 16), ForeColor = ColorTextDark, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            
            var progressBar = new Panel { Dock = DockStyle.Bottom, Height = 4, BackColor = Color.FromArgb(226, 232, 240) };
            var progressIn = new Panel { Dock = DockStyle.Left, Width = 0, BackColor = color }; // Largura será ajustada via código
            progressBar.Controls.Add(progressIn);
            progressIn.Name = "pIn_" + titulo.Replace(" ", ""); // Tag para encontrar depois se necessário

            card.Controls.AddRange(new Control[] { lblVal, lblPerc, lblT, progressBar });
            return card;
        }

        private void SetupNodesTab(TabPage page)
        {
            dgvNodes = new DataGridView(); EstilizarTabela(dgvNodes);
            var p = CriarPainelAcoes();
            btnRefreshNodes = new Button { Text = "🔄 Atualizar Nós", Width = 200 };
            EstilizarBotao(btnRefreshNodes, ColorPrimary, ColorPrimaryHover, Color.White);
            p.Controls.Add(btnRefreshNodes);
            page.Controls.AddRange(new Control[] { dgvNodes, p });
        }

        private void SetupNamespacesTab(TabPage page)
        {
            dgvNamespaces = new DataGridView(); EstilizarTabela(dgvNamespaces);
            var p = CriarPainelAcoes();
            btnRefreshNs = new Button { Text = "🔄", Width = 50 };
            EstilizarBotao(btnRefreshNs, ColorDark, ColorDarkHover, Color.White);
            var lbl = new Label { Text = "Novo:", AutoSize = true, Margin = new Padding(15, 12, 5, 0), Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = ColorTextDark };
            txtNamespaceName = new TextBox { Size = new Size(200, 30), Margin = new Padding(0, 10, 15, 0), BorderStyle = BorderStyle.FixedSingle };
            btnCreateNs = new Button { Text = "➕ Criar", Width = 110 };
            EstilizarBotao(btnCreateNs, ColorSuccess, ColorSuccessHover, Color.White);
            btnDeleteNs = new Button { Text = "🗑️ Eliminar", Width = 150 };
            EstilizarBotao(btnDeleteNs, ColorDanger, Color.FromArgb(120, 38, 38), Color.White);
            p.Controls.AddRange(new Control[] { btnRefreshNs, lbl, txtNamespaceName, btnCreateNs, btnDeleteNs });
            page.Controls.AddRange(new Control[] { dgvNamespaces, p });
        }

        private void SetupPodsTab(TabPage page)
        {
            dgvPods = new DataGridView(); EstilizarTabela(dgvPods);
            var p = CriarPainelAcoes();
            btnRefreshPods = new Button { Text = "🔄", Width = 45 }; EstilizarBotao(btnRefreshPods, ColorDark, ColorDarkHover, Color.White);
            var lblF = new Label { Text = "Filtro:", AutoSize = true, Margin = new Padding(0, 12, 5, 0), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            var cf = PrepararComboBox(130, out cmbFilterPodNs);
            btnFilterPods = new Button { Text = "Ok", Width = 60 };
            EstilizarBotao(btnFilterPods, ColorDark, ColorDarkHover, Color.White);
            btnDeletePod = new Button { Text = "🗑️ Eliminar", Width = 110 };
            EstilizarBotao(btnDeletePod, ColorDanger, Color.FromArgb(120, 38, 38), Color.White);
            btnPodLogs = new Button { Text = "📝 Logs", Width = 80, Margin = new Padding(0, 4, 30, 0) };
            EstilizarBotao(btnPodLogs, ColorPrimary, ColorPrimaryHover, Color.White);

            var lblN = new Label { Text = "Nome:", AutoSize = true, Margin = new Padding(0, 12, 5, 0) };
            txtPodName = new TextBox { Size = new Size(110, 28), Margin = new Padding(0, 10, 10, 0), BorderStyle = BorderStyle.FixedSingle };
            var lblI = new Label { Text = "Imagem:", AutoSize = true, Margin = new Padding(0, 12, 5, 0) };
            var ci = PrepararComboBox(120, out cmbPodImage, false);
            cmbPodImage.Items.AddRange(new string[] { "nginx", "redis", "mysql", "alpine" }); cmbPodImage.Text = "nginx";
            var lblNs = new Label { Text = "NS:", AutoSize = true, Margin = new Padding(0, 12, 5, 0) };
            var ct = PrepararComboBox(110, out cmbTargetPodNs);
            btnCreatePod = new Button { Text = "🚀 Deploy", Width = 110 };
            EstilizarBotao(btnCreatePod, ColorSuccess, ColorSuccessHover, Color.White);
            p.Controls.AddRange(new Control[] { btnRefreshPods, lblF, cf, btnFilterPods, btnDeletePod, btnPodLogs, lblN, txtPodName, lblI, ci, lblNs, ct, btnCreatePod });
            page.Controls.AddRange(new Control[] { dgvPods, p });
        }

        private void SetupDeploymentsTab(TabPage page)
        {
            dgvDeployments = new DataGridView(); EstilizarTabela(dgvDeployments);
            var p = CriarPainelAcoes();
            btnRefreshDeploy = new Button { Text = "🔄", Width = 45 }; EstilizarBotao(btnRefreshDeploy, ColorDark, ColorDarkHover, Color.White);
            var lblF = new Label { Text = "Filtro:", AutoSize = true, Margin = new Padding(0, 12, 5, 0), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            var cf = PrepararComboBox(130, out cmbFilterDeployNs);
            btnFilterDeploy = new Button { Text = "Ok", Width = 60 };
            EstilizarBotao(btnFilterDeploy, ColorDark, ColorDarkHover, Color.White);
            btnDeleteDeploy = new Button { Text = "🗑️ Eliminar", Width = 110, Margin = new Padding(0, 4, 30, 0) };
            EstilizarBotao(btnDeleteDeploy, ColorDanger, Color.FromArgb(120, 38, 38), Color.White);
            txtDeployName = new TextBox { Size = new Size(100, 28), Margin = new Padding(0, 10, 10, 0), BorderStyle = BorderStyle.FixedSingle };
            var ci = PrepararComboBox(110, out cmbDeployImage, false);
            cmbDeployImage.Items.AddRange(new string[] { "nginx", "redis" }); cmbDeployImage.Text = "nginx";
            numDeployReplicas = new NumericUpDown { Size = new Size(50, 28), Minimum = 1, Value = 1, Margin = new Padding(0, 10, 10, 0) };
            var ct = PrepararComboBox(100, out cmbTargetDeployNs);
            btnCreateDeploy = new Button { Text = "🚀 Criar", Width = 100 };
            EstilizarBotao(btnCreateDeploy, ColorSuccess, ColorSuccessHover, Color.White);
            p.Controls.AddRange(new Control[] { btnRefreshDeploy, lblF, cf, btnFilterDeploy, btnDeleteDeploy, txtDeployName, ci, numDeployReplicas, ct, btnCreateDeploy });
            page.Controls.AddRange(new Control[] { dgvDeployments, p });
        }

        private void SetupNetworkingTab(TabPage page)
        {
            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            // SERVICES
            var pSvc = new Panel { Dock = DockStyle.Fill };
            dgvServices = new DataGridView(); EstilizarTabela(dgvServices);
            var actionsSvc = CriarPainelAcoes(); actionsSvc.Height = 70;
            btnRefreshServices = new Button { Text = "🔄", Width = 45 }; EstilizarBotao(btnRefreshServices, ColorDark, ColorDarkHover, Color.White);
            var lblFS = new Label { Text = "Filtro:", AutoSize = true, Margin = new Padding(0, 10, 5, 0) };
            var cfS = PrepararComboBox(120, out cmbFilterServiceNs);
            btnFilterServices = new Button { Text = "Ok", Width = 50 }; EstilizarBotao(btnFilterServices, ColorDark, ColorDarkHover, Color.White);
            btnDeleteService = new Button { Text = "🗑️ Eliminar", Width = 110 }; EstilizarBotao(btnDeleteService, ColorDanger, ColorDanger, Color.White);
            txtServiceName = new TextBox { Size = new Size(100, 26), BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(10, 8, 5, 0) };
            numServicePort = new NumericUpDown { Size = new Size(60, 26), Minimum = 1, Value = 80, Margin = new Padding(0, 8, 5, 0) };
            var ctS = PrepararComboBox(100, out cmbTargetServiceNs);
            btnCreateService = new Button { Text = "🌐 Add Svc", Width = 100 }; EstilizarBotao(btnCreateService, ColorSuccess, ColorSuccessHover, Color.White);
            actionsSvc.Controls.AddRange(new Control[] { btnRefreshServices, lblFS, cfS, btnFilterServices, btnDeleteService, txtServiceName, numServicePort, ctS, btnCreateService });
            pSvc.Controls.Add(dgvServices); pSvc.Controls.Add(actionsSvc);

            // INGRESS
            var pIng = new Panel { Dock = DockStyle.Fill };
            dgvIngresses = new DataGridView(); EstilizarTabela(dgvIngresses);
            var actionsIng = CriarPainelAcoes(); actionsIng.Height = 70;
            btnRefreshIngresses = new Button { Text = "🔄", Width = 45 }; EstilizarBotao(btnRefreshIngresses, ColorDark, ColorDarkHover, Color.White);
            var lblFI = new Label { Text = "Filtro:", AutoSize = true, Margin = new Padding(0, 10, 5, 0) };
            var cfI = PrepararComboBox(120, out cmbFilterIngressNs);
            btnFilterIngresses = new Button { Text = "Ok", Width = 50 }; EstilizarBotao(btnFilterIngresses, ColorDark, ColorDarkHover, Color.White);
            btnDeleteIngress = new Button { Text = "🗑️ Eliminar", Width = 110 }; EstilizarBotao(btnDeleteIngress, ColorDanger, ColorDanger, Color.White);
            txtIngressName = new TextBox { PlaceholderText = "Nome", Size = new Size(90, 26), BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(10, 8, 5, 0) };
            txtIngressHost = new TextBox { PlaceholderText = "Host", Size = new Size(90, 26), BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 8, 5, 0) };
            txtIngressSvc = new TextBox { PlaceholderText = "Svc Target", Size = new Size(90, 26), BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(0, 8, 5, 0) };
            numIngressPort = new NumericUpDown { Size = new Size(55, 26), Minimum = 1, Value = 80, Margin = new Padding(0, 8, 5, 0) };
            var ctI = PrepararComboBox(100, out cmbTargetIngressNs);
            btnCreateIngress = new Button { Text = "🚀 Add Ing", Width = 100 }; EstilizarBotao(btnCreateIngress, ColorSuccess, ColorSuccessHover, Color.White);
            actionsIng.Controls.AddRange(new Control[] { btnRefreshIngresses, lblFI, cfI, btnFilterIngresses, btnDeleteIngress, txtIngressName, txtIngressHost, txtIngressSvc, numIngressPort, ctI, btnCreateIngress });
            pIng.Controls.Add(dgvIngresses); pIng.Controls.Add(actionsIng);

            split.Controls.Add(pSvc, 0, 0);
            split.Controls.Add(pIng, 0, 1);
            page.Controls.Add(split);
        }

        #endregion

        #region AUXILIARES

        private Panel PrepararComboBox(int width, out ComboBox combo, bool dropList = true)
        {
            var container = new Panel { Size = new Size(width, 28), BackColor = ColorBorder, Padding = new Padding(1), Margin = new Padding(0, 10, 10, 0) };
            combo = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = dropList ? ComboBoxStyle.DropDownList : ComboBoxStyle.DropDown, FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = ColorTextDark, DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 22, Font = new Font("Segoe UI", 9.5f) };
            combo.DrawItem += ComboBox_DrawItem;
            container.Controls.Add(combo);
            return container;
        }

        private void EstilizarTabela(DataGridView dgv)
        {
            dgv.Dock = DockStyle.Fill; dgv.ReadOnly = true; dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None; dgv.RowHeadersVisible = false; dgv.AllowUserToAddRows = false;
            dgv.EnableHeadersVisualStyles = false; dgv.RowTemplate.Height = 36;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(237, 242, 247);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = ColorPrimary;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 42;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.ForeColor = ColorTextDark;
            dgv.DefaultCellStyle.SelectionBackColor = ColorSelection;
            dgv.DefaultCellStyle.SelectionForeColor = ColorTextDark;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 252);
        }

        private void EstilizarBotao(Button btn, Color bg, Color hover, Color fg)
        {
            btn.FlatStyle = FlatStyle.Flat; btn.BackColor = bg; btn.ForeColor = fg;
            btn.Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold); btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand; btn.Height = 36; btn.Margin = new Padding(0, 2, 8, 2);
            btn.FlatAppearance.MouseOverBackColor = hover;
        }

        private Panel CriarCardDashboard(string titulo, out Label lblVal, Color color)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = ColorCardBg, Padding = new Padding(20) };
            var lblT = new Label { Text = titulo.ToUpper(), Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = ColorTextMuted, Dock = DockStyle.Top, Height = 20 };
            lblVal = new Label { Text = "---", Font = new Font("Segoe UI Semibold", 26), ForeColor = ColorTextDark, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            var acc = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = color };
            card.Controls.AddRange(new Control[] { lblVal, lblT, acc });
            return card;
        }

        private FlowLayoutPanel CriarPainelAcoes() => new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 85, BackColor = ColorCardBg, Padding = new Padding(15, 12, 15, 12), BorderStyle = BorderStyle.FixedSingle, FlowDirection = FlowDirection.LeftToRight, WrapContents = true, AutoScroll = true };

        #endregion
    }
}
