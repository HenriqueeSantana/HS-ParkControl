using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using HS_ParkControl.Data;

namespace HS_ParkControl;

public partial class FrmLogin : Form
{
    private readonly GerenciadorUsuarios _gerenciador = new();
    private bool _modoCadastro;

    public UsuarioAutenticado? Usuario { get; private set; }

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern nint SendMessage(nint hWnd, int msg, int wParam, int lParam);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(nint hwnd, int attr, ref int attrValue, int attrSize);

    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;
    private const int CS_DROPSHADOW = 0x00020000;
    private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    private const int DWMWCP_ROUND = 2;

    private static bool EhWindows11 => Environment.OSVersion.Version.Build >= 22000;

    public FrmLogin()
    {
        InitializeComponent();
        DoubleBuffered = true;

        ArredondarControle(badgeLogo, 12);
        ArredondarControle(btnEntrar, 8);
        AplicarIconesMarca();

        btnFechar.MouseEnter += (_, _) => btnFechar.ForeColor = Color.White;
        btnFechar.MouseLeave += (_, _) => btnFechar.ForeColor = Color.FromArgb(100, 116, 139);

        // Se ainda não existe nenhum usuário cadastrado, já abre no modo Criar conta
        _modoCadastro = !_gerenciador.ExisteAlgumUsuario();
        AtualizarModo();
    }

    private void AplicarIconesMarca()
    {
        var pastaBase = AppContext.BaseDirectory;
        var caminhoIco = Path.Combine(pastaBase, "hs_parkcontrol.ico");
        if (File.Exists(caminhoIco))
            Icon = new Icon(caminhoIco);

        var caminhoPng = Path.Combine(pastaBase, "hs_parkcontrol.png");
        if (File.Exists(caminhoPng))
        {
            using var original = Image.FromFile(caminhoPng);
            var miniatura = new Bitmap(badgeLogo.Width, badgeLogo.Height);
            using (var g = Graphics.FromImage(miniatura))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.DrawImage(original, 0, 0, miniatura.Width, miniatura.Height);
            }
            badgeLogo.BackColor = Color.Transparent;
            badgeLogo.Text = string.Empty;
            badgeLogo.Image = miniatura;
            badgeLogo.Region = null;
        }
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ClassStyle |= CS_DROPSHADOW;
            return cp;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (EhWindows11)
        {
            var preferencia = DWMWCP_ROUND;
            _ = DwmSetWindowAttribute(Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preferencia, sizeof(int));
        }
        else
        {
            ArredondarControle(this, 14);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(Color.FromArgb(203, 213, 225), 1.5f);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }

    private void ArrastarJanela(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture();
        SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
    }

    private static void ArredondarControle(Control controle, int raio)
    {
        if (controle.Width <= 0 || controle.Height <= 0) return;
        using var path = new GraphicsPath();
        var d = raio * 2;
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(controle.Width - d, 0, d, d, 270, 90);
        path.AddArc(controle.Width - d, controle.Height - d, d, d, 0, 90);
        path.AddArc(0, controle.Height - d, d, d, 90, 90);
        path.CloseAllFigures();
        controle.Region = new Region(path);
    }

    private void AtualizarModo()
    {
        lblErro.Text = string.Empty;
        txtSenha.Clear();
        txtConfirmarSenha.Clear();

        if (_modoCadastro)
        {
            lblSubtitulo.Text = "Crie sua conta (banco exclusivo)";
            lblConfirmarSenha.Visible = true;
            txtConfirmarSenha.Visible = true;
            btnEntrar.Text = "Criar conta e entrar";
            lnkAlternarModo.Text = "Já tem uma conta? Entrar";
        }
        else
        {
            lblSubtitulo.Text = "Acesse com seu usuário e senha";
            lblConfirmarSenha.Visible = false;
            txtConfirmarSenha.Visible = false;
            btnEntrar.Text = "Entrar";
            lnkAlternarModo.Text = "Não tem conta? Criar uma agora";
        }

        // Posiciona relativo ao último campo visível (não quebra em monitor 125%/150%)
        var yBase = _modoCadastro ? txtConfirmarSenha.Bottom : txtSenha.Bottom;
        chkMostrarSenha.Top = yBase + LogicalToDeviceUnits(10);
        lblErro.Top = chkMostrarSenha.Bottom + LogicalToDeviceUnits(6);
        btnEntrar.Top = lblErro.Bottom + LogicalToDeviceUnits(6);
        lnkAlternarModo.Top = btnEntrar.Bottom + LogicalToDeviceUnits(10);

        ClientSize = new Size(ClientSize.Width, lnkAlternarModo.Bottom + LogicalToDeviceUnits(22));

        if (!EhWindows11 && IsHandleCreated)
            ArredondarControle(this, 14);

        Invalidate();
    }

    private void chkMostrarSenha_CheckedChanged(object sender, EventArgs e)
    {
        var ocultar = !chkMostrarSenha.Checked;
        txtSenha.UseSystemPasswordChar = ocultar;
        txtConfirmarSenha.UseSystemPasswordChar = ocultar;
    }

    private void lnkAlternarModo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        _modoCadastro = !_modoCadastro;
        AtualizarModo();
        txtUsuario.Focus();
    }

    private void btnEntrar_Click(object sender, EventArgs e)
    {
        lblErro.Text = string.Empty;
        var usuario = txtUsuario.Text.Trim();
        var senha = txtSenha.Text;

        if (_modoCadastro)
        {
            if (senha != txtConfirmarSenha.Text)
            {
                lblErro.Text = "As senhas não conferem.";
                txtConfirmarSenha.Clear();
                txtConfirmarSenha.Focus();
                return;
            }

            var cadastro = _gerenciador.Cadastrar(usuario, senha);
            if (!cadastro.Sucesso || cadastro.Usuario is null)
            {
                lblErro.Text = cadastro.Mensagem;
                return;
            }

            Usuario = cadastro.Usuario;
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        var login = _gerenciador.Autenticar(usuario, senha);
        if (!login.Sucesso || login.Usuario is null)
        {
            lblErro.Text = login.Mensagem;
            txtSenha.Clear();
            txtSenha.Focus();
            return;
        }

        Usuario = login.Usuario;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnFechar_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}