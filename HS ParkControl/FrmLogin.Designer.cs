namespace HS_ParkControl
{
    partial class FrmLogin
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
            panelTopo = new Panel();
            btnFechar = new Button();
            badgeLogo = new Label();
            lblMarca = new Label();
            lblSubtitulo = new Label();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblSenha = new Label();
            txtSenha = new TextBox();
            lblConfirmarSenha = new Label();
            txtConfirmarSenha = new TextBox();
            chkMostrarSenha = new CheckBox();
            lblErro = new Label();
            btnEntrar = new Button();
            lnkAlternarModo = new LinkLabel();
            panelTopo.SuspendLayout();
            SuspendLayout();

            // panelTopo
            panelTopo.BackColor = Color.White;
            panelTopo.Controls.Add(btnFechar);
            panelTopo.Dock = DockStyle.Top;
            panelTopo.Location = new Point(1, 1);
            panelTopo.Name = "panelTopo";
            panelTopo.Size = new Size(398, 42);
            panelTopo.TabIndex = 0;
            panelTopo.MouseDown += ArrastarJanela;

            // btnFechar
            btnFechar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFechar.BackColor = Color.White;
            btnFechar.Cursor = Cursors.Hand;
            btnFechar.FlatAppearance.BorderSize = 0;
            btnFechar.FlatAppearance.MouseDownBackColor = Color.FromArgb(190, 18, 60);
            btnFechar.FlatAppearance.MouseOverBackColor = Color.FromArgb(225, 29, 72);
            btnFechar.FlatStyle = FlatStyle.Flat;
            btnFechar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFechar.ForeColor = Color.FromArgb(100, 116, 139);
            btnFechar.Location = new Point(362, 4);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(32, 32);
            btnFechar.TabIndex = 0;
            btnFechar.Text = "✕";
            btnFechar.UseVisualStyleBackColor = false;
            btnFechar.Click += btnFechar_Click;

            // badgeLogo
            badgeLogo.BackColor = Color.FromArgb(79, 70, 229);
            badgeLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            badgeLogo.ForeColor = Color.White;
            badgeLogo.Location = new Point(172, 46);
            badgeLogo.Name = "badgeLogo";
            badgeLogo.Size = new Size(56, 56);
            badgeLogo.TabIndex = 1;
            badgeLogo.Text = "HS";
            badgeLogo.TextAlign = ContentAlignment.MiddleCenter;
            badgeLogo.MouseDown += ArrastarJanela;

            // lblMarca
            lblMarca.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblMarca.ForeColor = Color.FromArgb(15, 23, 42);
            lblMarca.Location = new Point(32, 112);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(336, 30);
            lblMarca.TabIndex = 2;
            lblMarca.Text = "HS ParkControl";
            lblMarca.TextAlign = ContentAlignment.MiddleCenter;
            lblMarca.MouseDown += ArrastarJanela;

            // lblSubtitulo
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitulo.Location = new Point(32, 142);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(336, 22);
            lblSubtitulo.TabIndex = 3;
            lblSubtitulo.Text = "Acesse com seu usuário e senha";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtitulo.MouseDown += ArrastarJanela;

            // lblUsuario
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsuario.ForeColor = Color.FromArgb(51, 65, 85);
            lblUsuario.Location = new Point(40, 178);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(52, 15);
            lblUsuario.TabIndex = 4;
            lblUsuario.Text = "Usuário";

            // txtUsuario
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Font = new Font("Segoe UI", 10.5F);
            txtUsuario.Location = new Point(40, 198);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(320, 26);
            txtUsuario.TabIndex = 5;

            // lblSenha
            lblSenha.AutoSize = true;
            lblSenha.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSenha.ForeColor = Color.FromArgb(51, 65, 85);
            lblSenha.Location = new Point(40, 236);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(42, 15);
            lblSenha.TabIndex = 6;
            lblSenha.Text = "Senha";

            // txtSenha
            txtSenha.BorderStyle = BorderStyle.FixedSingle;
            txtSenha.Font = new Font("Segoe UI", 10.5F);
            txtSenha.Location = new Point(40, 256);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(320, 26);
            txtSenha.TabIndex = 7;
            txtSenha.UseSystemPasswordChar = true;

            // lblConfirmarSenha
            lblConfirmarSenha.AutoSize = true;
            lblConfirmarSenha.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblConfirmarSenha.ForeColor = Color.FromArgb(51, 65, 85);
            lblConfirmarSenha.Location = new Point(40, 294);
            lblConfirmarSenha.Name = "lblConfirmarSenha";
            lblConfirmarSenha.Size = new Size(102, 15);
            lblConfirmarSenha.TabIndex = 8;
            lblConfirmarSenha.Text = "Confirmar senha";

            // txtConfirmarSenha
            txtConfirmarSenha.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmarSenha.Font = new Font("Segoe UI", 10.5F);
            txtConfirmarSenha.Location = new Point(40, 314);
            txtConfirmarSenha.Name = "txtConfirmarSenha";
            txtConfirmarSenha.Size = new Size(320, 26);
            txtConfirmarSenha.TabIndex = 9;
            txtConfirmarSenha.UseSystemPasswordChar = true;

            // chkMostrarSenha
            chkMostrarSenha.AutoSize = true;
            chkMostrarSenha.Font = new Font("Segoe UI", 8.5F);
            chkMostrarSenha.ForeColor = Color.FromArgb(100, 116, 139);
            chkMostrarSenha.Location = new Point(40, 348);
            chkMostrarSenha.Name = "chkMostrarSenha";
            chkMostrarSenha.Size = new Size(106, 19);
            chkMostrarSenha.TabIndex = 10;
            chkMostrarSenha.Text = "Mostrar senha";
            chkMostrarSenha.UseVisualStyleBackColor = true;
            chkMostrarSenha.CheckedChanged += chkMostrarSenha_CheckedChanged;

            // lblErro
            lblErro.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblErro.ForeColor = Color.FromArgb(225, 29, 72);
            lblErro.Location = new Point(40, 372);
            lblErro.Name = "lblErro";
            lblErro.Size = new Size(320, 24);
            lblErro.TabIndex = 11;
            lblErro.TextAlign = ContentAlignment.MiddleCenter;

            // btnEntrar
            btnEntrar.BackColor = Color.FromArgb(79, 70, 229);
            btnEntrar.Cursor = Cursors.Hand;
            btnEntrar.FlatAppearance.BorderSize = 0;
            btnEntrar.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 56, 202);
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEntrar.ForeColor = Color.White;
            btnEntrar.Location = new Point(40, 404);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(320, 42);
            btnEntrar.TabIndex = 12;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += btnEntrar_Click;

            // lnkAlternarModo
            lnkAlternarModo.ActiveLinkColor = Color.FromArgb(67, 56, 202);
            lnkAlternarModo.Font = new Font("Segoe UI", 9F);
            lnkAlternarModo.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkAlternarModo.LinkColor = Color.FromArgb(79, 70, 229);
            lnkAlternarModo.Location = new Point(40, 456);
            lnkAlternarModo.Name = "lnkAlternarModo";
            lnkAlternarModo.Size = new Size(320, 22);
            lnkAlternarModo.TabIndex = 13;
            lnkAlternarModo.TabStop = true;
            lnkAlternarModo.Text = "Não tem conta? Criar uma agora";
            lnkAlternarModo.TextAlign = ContentAlignment.MiddleCenter;
            lnkAlternarModo.LinkClicked += lnkAlternarModo_LinkClicked;

            // FrmLogin
            AcceptButton = btnEntrar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(400, 500);
            Controls.Add(lnkAlternarModo);
            Controls.Add(btnEntrar);
            Controls.Add(lblErro);
            Controls.Add(chkMostrarSenha);
            Controls.Add(txtConfirmarSenha);
            Controls.Add(lblConfirmarSenha);
            Controls.Add(txtSenha);
            Controls.Add(lblSenha);
            Controls.Add(txtUsuario);
            Controls.Add(lblUsuario);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblMarca);
            Controls.Add(badgeLogo);
            Controls.Add(panelTopo);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmLogin";
            Padding = new Padding(1);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HS ParkControl — Login";
            MouseDown += ArrastarJanela;
            panelTopo.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelTopo;
        private Button btnFechar;
        private Label badgeLogo;
        private Label lblMarca;
        private Label lblSubtitulo;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblSenha;
        private TextBox txtSenha;
        private Label lblConfirmarSenha;
        private TextBox txtConfirmarSenha;
        private CheckBox chkMostrarSenha;
        private Label lblErro;
        private Button btnEntrar;
        private LinkLabel lnkAlternarModo;
    }
}