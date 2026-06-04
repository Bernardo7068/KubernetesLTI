using System;
using System.Drawing;
using System.Windows.Forms;

namespace KubernetesLTI.UI
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cmbClusters;
        private Button btnConnect, btnBrowse, btnSave;
        private TextBox txtNewName;
        private Label lblSelectedFile;

        // Nova Paleta Premium: Tons de Grafite, Carvão e Cinzas Limpos (Sem Blues)
        private readonly Color ColorBg = Color.FromArgb(247, 249, 250);         // Fundo claro purificado
        private readonly Color ColorTextDark = Color.FromArgb(45, 55, 72);       // Grafite escuro para leitura
        private readonly Color ColorTextMuted = Color.FromArgb(113, 128, 150);   // Cinza neutro para legendas
        private readonly Color ColorPrimary = Color.FromArgb(45, 55, 72);       // Botão Principal Grafite
        private readonly Color ColorPrimaryHover = Color.FromArgb(26, 32, 44);   // Grafite profundo
        private readonly Color ColorSuccess = Color.FromArgb(47, 133, 90);       // Verde contido para sucesso
        private readonly Color ColorSuccessHover = Color.FromArgb(34, 97, 65);
        private readonly Color ColorGrayBtn = Color.FromArgb(237, 242, 247);     // Cinza claro para botões secundários
        private readonly Color ColorGrayBtnHover = Color.FromArgb(217, 226, 236);
        private readonly Color ColorSelection = Color.FromArgb(226, 232, 240);   // ESTA COR SUBSTITUI O AZUL NA SELEÇÃO!

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.Text = "Kubernetes LTI - Autenticação";
            this.Size = new Size(480, 560);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.BackColor = ColorBg;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(35, 30, 35, 30), RowCount = 9, ColumnCount = 1 };
            for (int i = 0; i < 9; i++) layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Título Principal
            var lblHeader = new Label
            {
                Text = "Acesso ao Cluster",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = ColorTextDark,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 25)
            };
            layout.Controls.Add(lblHeader);

            // SECÇÃO EXISTENTE
            layout.Controls.Add(new Label { Text = "AMBIENTE GUARDADO", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = ColorTextMuted, AutoSize = true, Margin = new Padding(0, 0, 0, 6) });

            cmbClusters = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11),
                BackColor = Color.White,
                ForeColor = ColorTextDark,
                Margin = new Padding(0, 0, 0, 15),
                FlatStyle = FlatStyle.Flat,
                // Ativa o desenho manual para intercetar e destruir o azul do Windows
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 28
            };
            cmbClusters.DrawItem += CmbClusters_DrawItem; // Liga ao desenhador customizado
            layout.Controls.Add(cmbClusters);

            btnConnect = CriarBotao("ENTRAR NO PAINEL", ColorPrimary, ColorPrimaryHover, Color.White);
            btnConnect.Click += BtnConnect_Click;
            layout.Controls.Add(btnConnect);

            // Linha divisória
            layout.Controls.Add(new Panel { Height = 1, BackColor = Color.FromArgb(226, 232, 240), Dock = DockStyle.Fill, Margin = new Padding(0, 25, 0, 25) });

            // SECÇÃO NOVO
            layout.Controls.Add(new Label { Text = "REGISTAR NOVO AMBIENTE", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = ColorTextMuted, AutoSize = true, Margin = new Padding(0, 0, 0, 6) });

            txtNewName = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11),
                PlaceholderText = " Nome do Ambiente (ex: MicroK8s Local)",
                Margin = new Padding(0, 0, 0, 12),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = ColorTextDark
            };
            layout.Controls.Add(txtNewName);

            btnBrowse = CriarBotao("SELECIONAR FICHEIRO YAML", ColorGrayBtn, ColorGrayBtnHover, ColorTextDark);
            btnBrowse.Click += BtnBrowse_Click;
            layout.Controls.Add(btnBrowse);

            lblSelectedFile = new Label
            {
                Text = "Nenhum ficheiro selecionado",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = ColorTextMuted,
                AutoSize = true,
                Margin = new Padding(3, 4, 0, 15)
            };
            layout.Controls.Add(lblSelectedFile);

            btnSave = CriarBotao("GUARDAR PERFIL", ColorSuccess, ColorSuccessHover, Color.White);
            btnSave.Click += BtnSave_Click;
            layout.Controls.Add(btnSave);

            this.Controls.Add(layout);
        }

        private Button CriarBotao(string texto, Color corBase, Color corHover, Color corTexto)
        {
            var btn = new Button
            {
                Text = texto,
                BackColor = corBase,
                ForeColor = corTexto,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Height = 44,
                Dock = DockStyle.Top,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 4)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = corHover;
            return btn;
        }
    }
}