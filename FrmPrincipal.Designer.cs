namespace HS_ParkControl
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            flowMenu = new FlowLayoutPanel();
            btnMenuDashboard = new Button();
            btnMenuFlow = new Button();
            btnMenuSpots = new Button();
            btnMenuMensalistas = new Button();
            btnMenuHistory = new Button();
            btnMenuSettings = new Button();
            panelFooterSidebar = new Panel();
            btnTrocarConta = new Button();
            barraOcupacao = new ProgressBar();
            lblOcupacao = new Label();
            panelHeaderSidebar = new Panel();
            lblSubMarca = new Label();
            lblMarca = new Label();
            badgeLogo = new Label();
            panelDireita = new Panel();
            conteudoPanel = new Panel();
            panelTopbar = new Panel();
            btnMinimizar = new Button();
            btnNovaEntrada = new Button();
            lblRelogio = new Label();
            btnFechar = new Button();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            panelSidebar.SuspendLayout();
            flowMenu.SuspendLayout();
            panelFooterSidebar.SuspendLayout();
            panelHeaderSidebar.SuspendLayout();
            panelDireita.SuspendLayout();
            panelTopbar.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.White;
            panelSidebar.Controls.Add(flowMenu);
            panelSidebar.Controls.Add(panelFooterSidebar);
            panelSidebar.Controls.Add(panelHeaderSidebar);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(1, 1);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(235, 758);
            panelSidebar.TabIndex = 0;
            panelSidebar.MouseDown += ArrastarJanela;
            // 
            // flowMenu
            // 
            flowMenu.BackColor = Color.White;
            flowMenu.Controls.Add(btnMenuDashboard);
            flowMenu.Controls.Add(btnMenuFlow);
            flowMenu.Controls.Add(btnMenuSpots);
            flowMenu.Controls.Add(btnMenuMensalistas);
            flowMenu.Controls.Add(btnMenuHistory);
            flowMenu.Controls.Add(btnMenuSettings);
            flowMenu.Dock = DockStyle.Fill;
            flowMenu.FlowDirection = FlowDirection.TopDown;
            flowMenu.Location = new Point(0, 68);
            flowMenu.Name = "flowMenu";
            flowMenu.Padding = new Padding(12, 14, 12, 12);
            flowMenu.Size = new Size(235, 572);
            flowMenu.TabIndex = 0;
            flowMenu.WrapContents = false;
            flowMenu.MouseDown += ArrastarJanela;
            // 
            // btnMenuDashboard
            // 
            btnMenuDashboard.BackColor = Color.FromArgb(238, 242, 255);
            btnMenuDashboard.Cursor = Cursors.Hand;
            btnMenuDashboard.FlatAppearance.BorderSize = 0;
            btnMenuDashboard.FlatStyle = FlatStyle.Flat;
            btnMenuDashboard.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMenuDashboard.ForeColor = Color.FromArgb(79, 70, 229);
            btnMenuDashboard.Location = new Point(12, 16);
            btnMenuDashboard.Margin = new Padding(0, 2, 0, 2);
            btnMenuDashboard.Name = "btnMenuDashboard";
            btnMenuDashboard.Size = new Size(208, 40);
            btnMenuDashboard.TabIndex = 0;
            btnMenuDashboard.Text = "  Visão Geral";
            btnMenuDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuDashboard.UseVisualStyleBackColor = false;
            // 
            // btnMenuFlow
            // 
            btnMenuFlow.BackColor = Color.White;
            btnMenuFlow.Cursor = Cursors.Hand;
            btnMenuFlow.FlatAppearance.BorderSize = 0;
            btnMenuFlow.FlatStyle = FlatStyle.Flat;
            btnMenuFlow.Font = new Font("Segoe UI", 9.5F);
            btnMenuFlow.ForeColor = Color.FromArgb(100, 116, 139);
            btnMenuFlow.Location = new Point(12, 60);
            btnMenuFlow.Margin = new Padding(0, 2, 0, 2);
            btnMenuFlow.Name = "btnMenuFlow";
            btnMenuFlow.Size = new Size(208, 40);
            btnMenuFlow.TabIndex = 1;
            btnMenuFlow.Text = "  Entradas e Saídas";
            btnMenuFlow.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuFlow.UseVisualStyleBackColor = false;
            // 
            // btnMenuSpots
            // 
            btnMenuSpots.BackColor = Color.White;
            btnMenuSpots.Cursor = Cursors.Hand;
            btnMenuSpots.FlatAppearance.BorderSize = 0;
            btnMenuSpots.FlatStyle = FlatStyle.Flat;
            btnMenuSpots.Font = new Font("Segoe UI", 9.5F);
            btnMenuSpots.ForeColor = Color.FromArgb(100, 116, 139);
            btnMenuSpots.Location = new Point(12, 104);
            btnMenuSpots.Margin = new Padding(0, 2, 0, 2);
            btnMenuSpots.Name = "btnMenuSpots";
            btnMenuSpots.Size = new Size(208, 40);
            btnMenuSpots.TabIndex = 2;
            btnMenuSpots.Text = "  Mapa de Vagas";
            btnMenuSpots.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuSpots.UseVisualStyleBackColor = false;
            // 
            // btnMenuMensalistas
            // 
            btnMenuMensalistas.BackColor = Color.White;
            btnMenuMensalistas.Cursor = Cursors.Hand;
            btnMenuMensalistas.FlatAppearance.BorderSize = 0;
            btnMenuMensalistas.FlatStyle = FlatStyle.Flat;
            btnMenuMensalistas.Font = new Font("Segoe UI", 9.5F);
            btnMenuMensalistas.ForeColor = Color.FromArgb(100, 116, 139);
            btnMenuMensalistas.Location = new Point(12, 148);
            btnMenuMensalistas.Margin = new Padding(0, 2, 0, 2);
            btnMenuMensalistas.Name = "btnMenuMensalistas";
            btnMenuMensalistas.Size = new Size(208, 40);
            btnMenuMensalistas.TabIndex = 3;
            btnMenuMensalistas.Text = "  Mensalistas";
            btnMenuMensalistas.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuMensalistas.UseVisualStyleBackColor = false;
            // 
            // btnMenuHistory
            // 
            btnMenuHistory.BackColor = Color.White;
            btnMenuHistory.Cursor = Cursors.Hand;
            btnMenuHistory.FlatAppearance.BorderSize = 0;
            btnMenuHistory.FlatStyle = FlatStyle.Flat;
            btnMenuHistory.Font = new Font("Segoe UI", 9.5F);
            btnMenuHistory.ForeColor = Color.FromArgb(100, 116, 139);
            btnMenuHistory.Location = new Point(12, 192);
            btnMenuHistory.Margin = new Padding(0, 2, 0, 2);
            btnMenuHistory.Name = "btnMenuHistory";
            btnMenuHistory.Size = new Size(208, 40);
            btnMenuHistory.TabIndex = 4;
            btnMenuHistory.Text = "  Histórico";
            btnMenuHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuHistory.UseVisualStyleBackColor = false;
            // 
            // btnMenuSettings
            // 
            btnMenuSettings.BackColor = Color.White;
            btnMenuSettings.Cursor = Cursors.Hand;
            btnMenuSettings.FlatAppearance.BorderSize = 0;
            btnMenuSettings.FlatStyle = FlatStyle.Flat;
            btnMenuSettings.Font = new Font("Segoe UI", 9.5F);
            btnMenuSettings.ForeColor = Color.FromArgb(100, 116, 139);
            btnMenuSettings.Location = new Point(12, 236);
            btnMenuSettings.Margin = new Padding(0, 2, 0, 2);
            btnMenuSettings.Name = "btnMenuSettings";
            btnMenuSettings.Size = new Size(208, 40);
            btnMenuSettings.TabIndex = 5;
            btnMenuSettings.Text = "  Configurações";
            btnMenuSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuSettings.UseVisualStyleBackColor = false;
            // 
            // panelFooterSidebar
            // 
            panelFooterSidebar.Controls.Add(btnTrocarConta);
            panelFooterSidebar.Controls.Add(barraOcupacao);
            panelFooterSidebar.Controls.Add(lblOcupacao);
            panelFooterSidebar.Dock = DockStyle.Bottom;
            panelFooterSidebar.Location = new Point(0, 640);
            panelFooterSidebar.Name = "panelFooterSidebar";
            panelFooterSidebar.Padding = new Padding(16, 10, 16, 14);
            panelFooterSidebar.Size = new Size(235, 118);
            panelFooterSidebar.TabIndex = 1;
            panelFooterSidebar.MouseDown += ArrastarJanela;
            // 
            // btnTrocarConta
            // 
            btnTrocarConta.BackColor = Color.FromArgb(248, 250, 252);
            btnTrocarConta.Cursor = Cursors.Hand;
            btnTrocarConta.Dock = DockStyle.Bottom;
            btnTrocarConta.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnTrocarConta.FlatAppearance.BorderSize = 1;
            btnTrocarConta.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
            btnTrocarConta.FlatStyle = FlatStyle.Flat;
            btnTrocarConta.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            btnTrocarConta.ForeColor = Color.FromArgb(190, 18, 60);
            btnTrocarConta.Location = new Point(16, 70);
            btnTrocarConta.Name = "btnTrocarConta";
            btnTrocarConta.Size = new Size(203, 34);
            btnTrocarConta.TabIndex = 2;
            btnTrocarConta.Text = "Sair / Trocar conta";
            btnTrocarConta.UseVisualStyleBackColor = false;
            // 
            // barraOcupacao
            // 
            barraOcupacao.Dock = DockStyle.Top;
            barraOcupacao.Location = new Point(16, 32);
            barraOcupacao.Name = "barraOcupacao";
            barraOcupacao.Size = new Size(203, 14);
            barraOcupacao.Style = ProgressBarStyle.Continuous;
            barraOcupacao.TabIndex = 0;
            barraOcupacao.Value = 20;
            // 
            // lblOcupacao
            // 
            lblOcupacao.Dock = DockStyle.Top;
            lblOcupacao.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblOcupacao.ForeColor = Color.FromArgb(100, 116, 139);
            lblOcupacao.Location = new Point(16, 10);
            lblOcupacao.Name = "lblOcupacao";
            lblOcupacao.Size = new Size(203, 22);
            lblOcupacao.TabIndex = 1;
            lblOcupacao.Text = "Ocupação: 4/20 (20%)";
            lblOcupacao.MouseDown += ArrastarJanela;
            // 
            // panelHeaderSidebar
            // 
            panelHeaderSidebar.Controls.Add(lblSubMarca);
            panelHeaderSidebar.Controls.Add(lblMarca);
            panelHeaderSidebar.Controls.Add(badgeLogo);
            panelHeaderSidebar.Dock = DockStyle.Top;
            panelHeaderSidebar.Location = new Point(0, 0);
            panelHeaderSidebar.Name = "panelHeaderSidebar";
            panelHeaderSidebar.Padding = new Padding(18, 14, 18, 10);
            panelHeaderSidebar.Size = new Size(235, 68);
            panelHeaderSidebar.TabIndex = 2;
            panelHeaderSidebar.MouseDown += ArrastarJanela;
            // 
            // lblSubMarca
            // 
            lblSubMarca.AutoSize = true;
            lblSubMarca.Font = new Font("Segoe UI", 8.25F);
            lblSubMarca.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubMarca.Location = new Point(62, 36);
            lblSubMarca.Name = "lblSubMarca";
            lblSubMarca.Size = new Size(98, 13);
            lblSubMarca.TabIndex = 0;
            lblSubMarca.Text = "Controle Desktop";
            lblSubMarca.MouseDown += ArrastarJanela;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMarca.ForeColor = Color.FromArgb(15, 23, 42);
            lblMarca.Location = new Point(62, 16);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(115, 20);
            lblMarca.TabIndex = 1;
            lblMarca.Text = "HS ParkControl";
            lblMarca.MouseDown += ArrastarJanela;
            // 
            // badgeLogo
            // 
            badgeLogo.BackColor = Color.FromArgb(79, 70, 229);
            badgeLogo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            badgeLogo.ForeColor = Color.White;
            badgeLogo.Location = new Point(16, 15);
            badgeLogo.Name = "badgeLogo";
            badgeLogo.Size = new Size(38, 38);
            badgeLogo.TabIndex = 2;
            badgeLogo.Text = "HS";
            badgeLogo.TextAlign = ContentAlignment.MiddleCenter;
            badgeLogo.MouseDown += ArrastarJanela;
            // 
            // panelDireita
            // 
            panelDireita.BackColor = Color.FromArgb(248, 250, 252);
            panelDireita.Controls.Add(conteudoPanel);
            panelDireita.Controls.Add(panelTopbar);
            panelDireita.Dock = DockStyle.Fill;
            panelDireita.Location = new Point(236, 1);
            panelDireita.Name = "panelDireita";
            panelDireita.Size = new Size(1003, 758);
            panelDireita.TabIndex = 1;
            // 
            // conteudoPanel
            // 
            conteudoPanel.BackColor = Color.FromArgb(248, 250, 252);
            conteudoPanel.Dock = DockStyle.Fill;
            conteudoPanel.Location = new Point(0, 68);
            conteudoPanel.Name = "conteudoPanel";
            conteudoPanel.Padding = new Padding(24);
            conteudoPanel.Size = new Size(1003, 690);
            conteudoPanel.TabIndex = 0;
            // 
            // panelTopbar
            // 
            panelTopbar.BackColor = Color.White;
            panelTopbar.Controls.Add(btnMinimizar);
            panelTopbar.Controls.Add(btnNovaEntrada);
            panelTopbar.Controls.Add(lblRelogio);
            panelTopbar.Controls.Add(btnFechar);
            panelTopbar.Controls.Add(lblSubtitulo);
            panelTopbar.Controls.Add(lblTitulo);
            panelTopbar.Dock = DockStyle.Top;
            panelTopbar.Location = new Point(0, 0);
            panelTopbar.Name = "panelTopbar";
            panelTopbar.Padding = new Padding(24, 10, 12, 10);
            panelTopbar.Size = new Size(1003, 68);
            panelTopbar.TabIndex = 1;
            panelTopbar.MouseDown += ArrastarJanela;
            // 
            // btnMinimizar
            // 
            btnMinimizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMinimizar.BackColor = Color.White;
            btnMinimizar.Cursor = Cursors.Hand;
            btnMinimizar.FlatAppearance.BorderSize = 0;
            btnMinimizar.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnMinimizar.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnMinimizar.FlatStyle = FlatStyle.Flat;
            btnMinimizar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMinimizar.ForeColor = Color.FromArgb(100, 116, 139);
            btnMinimizar.Location = new Point(939, 0);
            btnMinimizar.Name = "btnMinimizar";
            btnMinimizar.Size = new Size(34, 34);
            btnMinimizar.TabIndex = 6;
            btnMinimizar.Text = "—";
            btnMinimizar.UseVisualStyleBackColor = false;
            btnMinimizar.Click += btnMinimizar_Click;
            // 
            // btnNovaEntrada
            // 
            btnNovaEntrada.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNovaEntrada.BackColor = Color.FromArgb(79, 70, 229);
            btnNovaEntrada.Cursor = Cursors.Hand;
            btnNovaEntrada.FlatAppearance.BorderSize = 0;
            btnNovaEntrada.FlatStyle = FlatStyle.Flat;
            btnNovaEntrada.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            btnNovaEntrada.ForeColor = Color.White;
            btnNovaEntrada.Location = new Point(758, 19);
            btnNovaEntrada.Name = "btnNovaEntrada";
            btnNovaEntrada.Size = new Size(138, 36);
            btnNovaEntrada.TabIndex = 0;
            btnNovaEntrada.Text = "+ Nova Entrada";
            btnNovaEntrada.UseVisualStyleBackColor = false;
            // 
            // lblRelogio
            // 
            lblRelogio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRelogio.Font = new Font("Consolas", 10F, FontStyle.Bold);
            lblRelogio.ForeColor = Color.FromArgb(100, 116, 139);
            lblRelogio.Location = new Point(664, 22);
            lblRelogio.Name = "lblRelogio";
            lblRelogio.Size = new Size(88, 36);
            lblRelogio.TabIndex = 1;
            lblRelogio.Text = "00:00:00";
            lblRelogio.TextAlign = ContentAlignment.MiddleCenter;
            lblRelogio.MouseDown += ArrastarJanela;
            // 
            // btnFechar
            // 
            btnFechar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFechar.BackColor = Color.White;
            btnFechar.Cursor = Cursors.Hand;
            btnFechar.FlatAppearance.BorderSize = 0;
            btnFechar.FlatAppearance.MouseDownBackColor = Color.FromArgb(190, 18, 60);
            btnFechar.FlatAppearance.MouseOverBackColor = Color.FromArgb(225, 29, 72);
            btnFechar.FlatStyle = FlatStyle.Flat;
            btnFechar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFechar.ForeColor = Color.FromArgb(100, 116, 139);
            btnFechar.Location = new Point(969, 0);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(34, 34);
            btnFechar.TabIndex = 4;
            btnFechar.Text = "✕";
            btnFechar.UseVisualStyleBackColor = false;
            btnFechar.Click += btnFechar_Click;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 8.75F);
            lblSubtitulo.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitulo.Location = new Point(25, 38);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(329, 15);
            lblSubtitulo.TabIndex = 2;
            lblSubtitulo.Text = "Acompanhe vagas, veículos no pátio e movimentação do dia";
            lblSubtitulo.MouseDown += ArrastarJanela;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitulo.Location = new Point(24, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(108, 25);
            lblTitulo.TabIndex = 3;
            lblTitulo.Text = "Visão Geral";
            lblTitulo.MouseDown += ArrastarJanela;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1240, 760);
            Controls.Add(panelDireita);
            Controls.Add(panelSidebar);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimumSize = new Size(1050, 680);
            Name = "FrmPrincipal";
            Padding = new Padding(1);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HS ParkControl";
            MouseDown += ArrastarJanela;
            panelSidebar.ResumeLayout(false);
            flowMenu.ResumeLayout(false);
            panelFooterSidebar.ResumeLayout(false);
            panelHeaderSidebar.ResumeLayout(false);
            panelHeaderSidebar.PerformLayout();
            panelDireita.ResumeLayout(false);
            panelTopbar.ResumeLayout(false);
            panelTopbar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSidebar;
        private Panel panelHeaderSidebar;
        private Label badgeLogo;
        private Label lblMarca;
        private Label lblSubMarca;
        private FlowLayoutPanel flowMenu;
        private Button btnMenuDashboard;
        private Button btnMenuFlow;
        private Button btnMenuSpots;
        private Button btnMenuMensalistas;
        private Button btnMenuHistory;
        private Button btnMenuSettings;
        private Panel panelFooterSidebar;
        private Label lblOcupacao;
        private ProgressBar barraOcupacao;
        private Button btnTrocarConta;
        private Panel panelDireita;
        private Panel panelTopbar;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblRelogio;
        private Button btnNovaEntrada;
        private Panel conteudoPanel;
        private Button btnMinimizar;
        private Button btnFechar;
    }
}