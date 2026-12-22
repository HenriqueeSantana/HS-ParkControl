using HS_ParkControl.Data;
using HS_ParkControl.Models;
using HS_ParkControl.Services;
using Timer = System.Windows.Forms.Timer;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using System.Text;

namespace HS_ParkControl;

public partial class FrmPrincipal : Form
{
    private readonly BancoGaragem? _banco;
    private readonly string _nomeUsuario = string.Empty;
    private ConfiguracaoGaragem _config = new();
    private List<RegistroEstacionamento> _registros = [];
    private List<Mensalista> _mensalistas = [];
    private string _viewAtual = "dashboard";

    public bool TrocarConta { get; private set; }

    // Paleta moderna
    private static readonly Color CorFundo = Color.FromArgb(248, 250, 252);
    private static readonly Color CorBranco = Color.White;
    private static readonly Color CorBorda = Color.FromArgb(226, 232, 240);
    private static readonly Color CorTexto = Color.FromArgb(15, 23, 42);
    private static readonly Color CorTextoSuave = Color.FromArgb(100, 116, 139);
    private static readonly Color CorPrimaria = Color.FromArgb(79, 70, 229);
    private static readonly Color CorPrimariaClara = Color.FromArgb(238, 242, 255);
    private static readonly Color CorVerde = Color.FromArgb(5, 150, 105);
    private static readonly Color CorVerdeClaro = Color.FromArgb(236, 253, 245);
    private static readonly Color CorAmbar = Color.FromArgb(217, 119, 6);
    private static readonly Color CorAmbarClaro = Color.FromArgb(255, 251, 235);

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern nint SendMessage(nint hWnd, int msg, int wParam, int lParam);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(nint hwnd, int attr, ref int attrValue, int attrSize);

    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 0x2;
    private const int CS_DROPSHADOW = 0x00020000;
    private const int WS_MINIMIZEBOX = 0x00020000;
    private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    private const int DWMWCP_ROUND = 2;
    private const int RaioCantos = 14;

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ClassStyle |= CS_DROPSHADOW;
            cp.Style |= WS_MINIMIZEBOX;
            return cp;
        }
    }

    private static bool EhWindows11 => Environment.OSVersion.Version.Build >= 22000;

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (EhWindows11)
        {
            var preferencia = DWMWCP_ROUND;
            _ = DwmSetWindowAttribute(Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preferencia, sizeof(int));
        }
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        AplicarCantosArredondados();
        Invalidate();
    }

    private void AplicarCantosArredondados()
    {
        if (EhWindows11) return;

        if (WindowState != FormWindowState.Normal)
        {
            Region = null;
            return;
        }
        ArredondarControle(this, RaioCantos);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (WindowState == FormWindowState.Normal)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(203, 213, 225), 1.5f);
            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }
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

    private readonly Dictionary<string, Button> _botoesMenu = [];
    private readonly Timer _relogioTimer = new() { Interval = 1000 };

    // Mantido vazio apenas para o Visual Studio Designer abrir a tela
    public FrmPrincipal()
    {
        InitializeComponent();
    }

    public FrmPrincipal(UsuarioAutenticado usuario)
    {
        InitializeComponent();
        DoubleBuffered = true;

        _nomeUsuario = usuario.Login;
        _banco = new BancoGaragem(usuario.CaminhoBanco);
        RecarregarDadosBanco();

        ConectarControlesDesigner();
        NavegarPara("dashboard");

        lblRelogio.Text = DateTime.Now.ToString("HH:mm:ss");
        _relogioTimer.Tick += (_, _) => lblRelogio.Text = DateTime.Now.ToString("HH:mm:ss");
        _relogioTimer.Start();
    }

    private void RecarregarDadosBanco()
    {
        if (_banco is null) return;
        _config = _banco.CarregarConfiguracao();
        _registros = _banco.ListarRegistros();
        _mensalistas = _banco.ListarMensalistas();
        Text = $"{_config.NomeGaragem} — {_nomeUsuario}";
        lblMarca.Text = _config.NomeGaragem;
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

    private void ConectarControlesDesigner()
    {
        Text = $"{_config.NomeGaragem} — {_nomeUsuario}";
        lblMarca.Text = _config.NomeGaragem;
        lblSubMarca.Text = $"Olá, {_nomeUsuario}";
        AplicarIconesMarca();

        panelSidebar.Paint += (_, e) =>
        {
            using var pen = new Pen(CorBorda);
            e.Graphics.DrawLine(pen, panelSidebar.Width - 1, 0, panelSidebar.Width - 1, panelSidebar.Height);
        };
        panelTopbar.Paint += (_, e) =>
        {
            using var pen = new Pen(CorBorda);
            e.Graphics.DrawLine(pen, 0, panelTopbar.Height - 1, panelTopbar.Width, panelTopbar.Height - 1);
        };

        _botoesMenu["dashboard"] = btnMenuDashboard;
        _botoesMenu["flow"] = btnMenuFlow;
        _botoesMenu["spots"] = btnMenuSpots;
        _botoesMenu["mensalistas"] = btnMenuMensalistas;
        _botoesMenu["history"] = btnMenuHistory;
        _botoesMenu["settings"] = btnMenuSettings;

        foreach (var (chave, btn) in _botoesMenu)
        {
            var destino = chave;
            btn.Click += (_, _) => NavegarPara(destino);
        }

        btnNovaEntrada.Click += (_, _) => NavegarPara("flow");

        btnTrocarConta.Click += (_, _) =>
        {
            var resp = MessageBox.Show(
                "Deseja sair desta conta e voltar para a tela de login?",
                _config.NomeGaragem,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resp != DialogResult.Yes) return;

            TrocarConta = true;
            Close();
        };
    }

    private bool EhMensalistaEmDia(string placa) =>
        _mensalistas.Any(m => m.EmDia && m.Placa.Equals(placa, StringComparison.OrdinalIgnoreCase));

    private void AdicionarRegistro(string placa, string modelo, TipoVeiculo tipo, string vaga, DateTime entrada, string obs = "")
    {
        var reg = new RegistroEstacionamento
        {
            Placa = placa.Trim().ToUpperInvariant(),
            Modelo = modelo.Trim(),
            Tipo = tipo,
            Vaga = vaga,
            HoraEntrada = entrada,
            Observacao = obs.Trim()
        };

        _banco?.InserirRegistro(reg);
        _registros.Insert(0, reg);
    }

    private void AtualizarIndicadoresSidebar()
    {
        var ocupadas = ObterVagasOcupadas().Count;
        var cap = Math.Max(1, _config.TotalVagas);
        var pct = Math.Min(100, (int)Math.Round(ocupadas * 100.0 / cap));
        barraOcupacao.Maximum = 100;
        barraOcupacao.Value = pct;
        lblOcupacao.Text = $"Ocupação: {ocupadas}/{_config.TotalVagas} ({pct}%)";
    }

    private void NavegarPara(string view)
    {
        _viewAtual = view;
        foreach (var (chave, btn) in _botoesMenu)
        {
            var ativo = chave == view;
            btn.BackColor = ativo ? CorPrimariaClara : CorBranco;
            btn.ForeColor = ativo ? CorPrimaria : CorTextoSuave;
            btn.Font = new Font("Segoe UI", 9.5f, ativo ? FontStyle.Bold : FontStyle.Regular);
        }

        (lblTitulo.Text, lblSubtitulo.Text) = view switch
        {
            "dashboard" => ("Visão Geral", "Acompanhe vagas, veículos no pátio e movimentação do dia"),
            "flow" => ("Entradas e Saídas", "Registre a entrada de veículos e dê saída com cálculo automático"),
            "spots" => ("Mapa de Vagas", "Grade interativa de vagas livres, avulsas e de mensalistas"),
            "mensalistas" => ("Mensalistas", "Gerencie clientes com plano mensal e vagas fixas"),
            "history" => ("Histórico", "Registro das saídas finalizadas e valores recebidos"),
            "settings" => ("Configurações", "Capacidade da garagem, regras de cobrança e backup"),
            _ => ("Visão Geral", "")
        };

        AtualizarIndicadoresSidebar();
        conteudoPanel.Controls.Clear();

        Control tela = view switch
        {
            "dashboard" => CriarTelaDashboard(),
            "flow" => CriarTelaFluxo(),
            "spots" => CriarTelaMapaVagas(),
            "mensalistas" => CriarTelaMensalistas(),
            "history" => CriarTelaHistorico(),
            "settings" => CriarTelaConfiguracoes(),
            _ => CriarTelaDashboard()
        };
        tela.Dock = DockStyle.Fill;
        conteudoPanel.Controls.Add(tela);
    }

    private Control CriarTelaDashboard()
    {
        var ativos = _registros.Where(r => r.EstaAtivo).ToList();
        var finalizadosHoje = _registros.Where(r => !r.EstaAtivo && r.HoraSaida?.Date == DateTime.Today).ToList();
        var livres = Math.Max(0, _config.TotalVagas - ObterVagasOcupadas().Count);
        var receitaHoje = finalizadosHoje.Sum(r => r.ValorPago);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 118));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var kpiGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 14)
        };
        for (int i = 0; i < 4; i++)
            kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        kpiGrid.Controls.Add(CriarCardKpi("VAGAS LIVRES", livres.ToString(), $"de {_config.TotalVagas} vagas totais", CorVerde), 0, 0);
        kpiGrid.Controls.Add(CriarCardKpi("NO PÁTIO", ativos.Count.ToString(), "veículos estacionados", CorAmbar), 1, 0);
        kpiGrid.Controls.Add(CriarCardKpi("SAÍDAS HOJE", finalizadosHoje.Count.ToString(), "finalizadas", CorPrimaria), 2, 0);
        kpiGrid.Controls.Add(CriarCardKpi("CAIXA DO DIA", receitaHoje.ToString("C2"), "receita confirmada", CorVerde), 3, 0);

        var cardTabela = new Panel { Dock = DockStyle.Fill, BackColor = CorBranco, Padding = new Padding(16) };

        var topoTabela = new Panel { Dock = DockStyle.Top, Height = 40 };
        var lblTabela = new Label
        {
            Text = "Veículos no Pátio (clique em 'Dar Saída' para finalizar)",
            Dock = DockStyle.Left,
            Width = 420,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = CorTexto,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var txtBusca = new TextBox
        {
            Dock = DockStyle.Right,
            Width = 260,
            PlaceholderText = "Buscar placa, modelo ou vaga...",
            Font = new Font("Segoe UI", 9.5f),
            BorderStyle = BorderStyle.FixedSingle
        };
        topoTabela.Controls.Add(txtBusca);
        topoTabela.Controls.Add(lblTabela);

        var grid = CriarDataGridBase();
        grid.Columns.Add("Placa", "Placa");
        grid.Columns.Add("Modelo", "Modelo");
        grid.Columns.Add("Tipo", "Tipo");
        grid.Columns.Add("Vaga", "Vaga");
        grid.Columns.Add("Entrada", "Entrada");
        grid.Columns.Add("Permanencia", "Permanência");
        grid.Columns.Add("ValorEst", "Valor Est.");
        grid.Columns.Add(new DataGridViewButtonColumn
        {
            Name = "Acao",
            HeaderText = "Ação",
            Text = "Dar Saída",
            UseColumnTextForButtonValue = true,
            Width = 110
        });

        void PreencherGrid(string filtro)
        {
            grid.Rows.Clear();
            var termo = filtro.Trim();
            var filtrados = string.IsNullOrEmpty(termo)
                ? ativos
                : ativos.Where(r =>
                    r.Placa.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    r.Modelo.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    r.Vaga.Contains(termo, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var r in filtrados)
            {
                var ehMensalista = EhMensalistaEmDia(r.Placa);
                var est = ehMensalista ? 0m : CalculadoraTarifa.Calcular(r.HoraEntrada, r.Tipo, _config);
                var idx = grid.Rows.Add(
                    r.Placa,
                    string.IsNullOrWhiteSpace(r.Modelo) ? "-" : r.Modelo,
                    r.Tipo.ToString(),
                    r.Vaga,
                    r.HoraEntrada.ToString("HH:mm"),
                    CalculadoraTarifa.FormatarDuracao(r.HoraEntrada),
                    ehMensalista ? "Mensalista" : est.ToString("C2")
                );
                grid.Rows[idx].Tag = r.Id;
            }
            grid.ClearSelection();
        }

        txtBusca.TextChanged += (_, _) => PreencherGrid(txtBusca.Text);
        grid.HandleCreated += (_, _) => PreencherGrid(txtBusca.Text);
        grid.CellContentClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "Acao" && grid.Rows[e.RowIndex].Tag is int id)
                AbrirDialogoSaida(id);
        };

        cardTabela.Controls.Add(grid);
        cardTabela.Controls.Add(topoTabela);

        root.Controls.Add(kpiGrid, 0, 0);
        root.Controls.Add(cardTabela, 0, 1);
        return root;
    }

    private static Panel CriarCardKpi(string titulo, string valor, string subtitulo, Color corDestaque)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = CorBranco,
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(16, 14, 16, 12)
        };
        var lblT = new Label
        {
            Text = titulo,
            Dock = DockStyle.Top,
            Height = 20,
            Font = new Font("Segoe UI", 7.8f, FontStyle.Bold),
            ForeColor = CorTextoSuave
        };
        var lblV = new Label
        {
            Text = valor,
            Dock = DockStyle.Top,
            Height = 42,
            Font = new Font("Segoe UI", 20f, FontStyle.Bold),
            ForeColor = corDestaque
        };
        var lblS = new Label
        {
            Text = subtitulo,
            Dock = DockStyle.Top,
            Height = 20,
            Font = new Font("Segoe UI", 8.25f),
            ForeColor = CorTextoSuave
        };
        card.Controls.Add(lblS);
        card.Controls.Add(lblV);
        card.Controls.Add(lblT);
        return card;
    }

    private Control CriarTelaFluxo()
    {
        var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var cardForm = new Panel { Dock = DockStyle.Fill, BackColor = CorBranco, Padding = new Padding(20), Margin = new Padding(0, 0, 16, 0) };
        var lblForm = new Label { Text = "Registrar Entrada", Location = new Point(20, 18), AutoSize = true, Font = new Font("Segoe UI", 11.5f, FontStyle.Bold), ForeColor = CorTexto };

        var lblPlaca = new Label { Text = "Placa *", Location = new Point(20, 58), AutoSize = true, ForeColor = CorTextoSuave };
        var txtPlaca = new TextBox { Location = new Point(20, 80), Width = 300, CharacterCasing = CharacterCasing.Upper, MaxLength = 8, Font = new Font("Consolas", 11f, FontStyle.Bold) };

        var lblModelo = new Label { Text = "Modelo / Cor", Location = new Point(20, 120), AutoSize = true, ForeColor = CorTextoSuave };
        var txtModelo = new TextBox { Location = new Point(20, 142), Width = 300 };

        var lblTipo = new Label { Text = "Tipo", Location = new Point(20, 180), AutoSize = true, ForeColor = CorTextoSuave };
        var cboTipo = new ComboBox { Location = new Point(20, 202), Width = 144, DropDownStyle = ComboBoxStyle.DropDownList };
        cboTipo.Items.AddRange([TipoVeiculo.Carro, TipoVeiculo.Moto, TipoVeiculo.Caminhonete]);
        cboTipo.SelectedIndex = 0;

        var lblVaga = new Label { Text = "Vaga *", Location = new Point(176, 180), AutoSize = true, ForeColor = CorTextoSuave };
        var cboVaga = new ComboBox { Location = new Point(176, 202), Width = 144, DropDownStyle = ComboBoxStyle.DropDownList };
        foreach (var v in ObterVagasLivres()) cboVaga.Items.Add(v);
        if (cboVaga.Items.Count > 0) cboVaga.SelectedIndex = 0;

        var lblObs = new Label { Text = "Observação", Location = new Point(20, 240), AutoSize = true, ForeColor = CorTextoSuave };
        var txtObs = new TextBox { Location = new Point(20, 262), Width = 300 };

        var btnSalvar = new Button
        {
            Text = "Confirmar Entrada",
            Location = new Point(20, 312),
            Size = new Size(300, 40),
            BackColor = CorPrimaria,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSalvar.FlatAppearance.BorderSize = 0;
        btnSalvar.Click += (_, _) =>
        {
            var placa = txtPlaca.Text.Trim().ToUpperInvariant().Replace(" ", "");
            if (placa.Length < 5)
            {
                MessageBox.Show("Informe uma placa válida.", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboVaga.SelectedItem is not string vaga)
            {
                MessageBox.Show("Não há vagas livres disponíveis.", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_registros.Any(r => r.EstaAtivo && r.Placa == placa))
            {
                MessageBox.Show($"A placa {placa} já está no pátio.", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AdicionarRegistro(placa, txtModelo.Text, (TipoVeiculo)cboTipo.SelectedItem!, vaga, DateTime.Now, txtObs.Text);
            MessageBox.Show($"Entrada de {placa} registrada na vaga {vaga}!", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Information);
            NavegarPara("flow");
        };

        cardForm.Controls.AddRange([lblForm, lblPlaca, txtPlaca, lblModelo, txtModelo, lblTipo, cboTipo, lblVaga, cboVaga, lblObs, txtObs, btnSalvar]);

        var cardLista = new Panel { Dock = DockStyle.Fill, BackColor = CorBranco, Padding = new Padding(16) };
        var lblLista = new Label { Text = "Veículos Ativos (Saída Rápida)", Dock = DockStyle.Top, Height = 32, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = CorTexto };
        var grid = CriarDataGridBase();
        grid.Columns.Add("Vaga", "Vaga");
        grid.Columns.Add("Placa", "Placa");
        grid.Columns.Add("Modelo", "Modelo");
        grid.Columns.Add("Entrada", "Entrada");
        grid.Columns.Add("ValorEst", "Valor Est.");
        grid.Columns.Add(new DataGridViewButtonColumn { Name = "Acao", HeaderText = "Ação", Text = "Saída", UseColumnTextForButtonValue = true, Width = 90 });

        foreach (var r in _registros.Where(x => x.EstaAtivo))
        {
            var ehMensalista = EhMensalistaEmDia(r.Placa);
            var est = ehMensalista ? 0m : CalculadoraTarifa.Calcular(r.HoraEntrada, r.Tipo, _config);
            var idx = grid.Rows.Add(r.Vaga, r.Placa, r.Modelo, r.HoraEntrada.ToString("HH:mm"), ehMensalista ? "Mensalista" : est.ToString("C2"));
            grid.Rows[idx].Tag = r.Id;
        }
        grid.HandleCreated += (_, _) => grid.ClearSelection();
        grid.CellContentClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "Acao" && grid.Rows[e.RowIndex].Tag is int id)
                AbrirDialogoSaida(id);
        };

        cardLista.Controls.Add(grid);
        cardLista.Controls.Add(lblLista);

        split.Controls.Add(cardForm, 0, 0);
        split.Controls.Add(cardLista, 1, 0);
        return split;
    }

    private Control CriarTelaMapaVagas()
    {
        var card = new Panel { Dock = DockStyle.Fill, BackColor = CorBranco, Padding = new Padding(20), AutoScroll = true };
        var lbl = new Label
        {
            Text = "Verde: livre  |  Âmbar: avulso no pátio  |  Azul: vaga reservada de mensalista",
            Dock = DockStyle.Top,
            Height = 32,
            ForeColor = CorTextoSuave
        };

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(0, 8, 0, 0)
        };

        var ativosPorVaga = _registros
            .Where(r => r.EstaAtivo)
            .ToDictionary(r => r.Vaga, r => r, StringComparer.OrdinalIgnoreCase);

        var mensalistasPorVaga = _mensalistas
            .Where(m => m.EmDia && !string.IsNullOrWhiteSpace(m.Vaga))
            .GroupBy(m => m.Vaga, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        foreach (var vaga in GerarLabelsVagas())
        {
            var ocupadaAvulso = ativosPorVaga.TryGetValue(vaga, out var reg);
            var reservadaMensalista = mensalistasPorVaga.TryGetValue(vaga, out var mensalista);

            Color fundo, textoCor, bordaCor;
            string texto;

            if (reservadaMensalista && mensalista is not null)
            {
                fundo = CorPrimariaClara;
                textoCor = CorPrimaria;
                bordaCor = Color.FromArgb(165, 180, 252);
                texto = $"{vaga}\n{mensalista.Placa}\nMENSALISTA";
            }
            else if (ocupadaAvulso && reg is not null)
            {
                fundo = CorAmbarClaro;
                textoCor = CorAmbar;
                bordaCor = Color.FromArgb(252, 211, 77);
                texto = $"{vaga}\n{reg.Placa}\n{reg.Tipo}";
            }
            else
            {
                fundo = CorVerdeClaro;
                textoCor = CorVerde;
                bordaCor = Color.FromArgb(110, 231, 183);
                texto = $"{vaga}\nLIVRE\n+ Estacionar";
            }

            var tile = new Button
            {
                Size = new Size(165, 92),
                Margin = new Padding(0, 0, 12, 12),
                FlatStyle = FlatStyle.Flat,
                BackColor = fundo,
                ForeColor = textoCor,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Text = texto,
                Cursor = Cursors.Hand
            };
            tile.FlatAppearance.BorderColor = bordaCor;
            tile.FlatAppearance.BorderSize = 2;
            tile.Click += (_, _) =>
            {
                if (ocupadaAvulso && reg is not null)
                    AbrirDialogoSaida(reg.Id);
                else if (reservadaMensalista && mensalista is not null)
                    MessageBox.Show(
                        $"Vaga {vaga} reservada para mensalista:\n\nNome: {mensalista.Nome}\nPlaca: {mensalista.Placa}\nTelefone: {mensalista.Telefone}\nVencimento: {mensalista.DataVencimento:dd/MM/yyyy}",
                        _config.NomeGaragem,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                else
                    NavegarPara("flow");
            };
            flow.Controls.Add(tile);
        }

        card.Controls.Add(flow);
        card.Controls.Add(lbl);
        return card;
    }

    private Control CriarTelaMensalistas()
    {
        var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        // Formulário de cadastro
        var cardForm = new Panel { Dock = DockStyle.Fill, BackColor = CorBranco, Padding = new Padding(20), Margin = new Padding(0, 0, 16, 0) };
        var lblForm = new Label { Text = "Novo Mensalista", Location = new Point(20, 18), AutoSize = true, Font = new Font("Segoe UI", 11.5f, FontStyle.Bold), ForeColor = CorTexto };

        var lblNome = new Label { Text = "Nome *", Location = new Point(20, 56), AutoSize = true, ForeColor = CorTextoSuave };
        var txtNome = new TextBox { Location = new Point(20, 76), Width = 300 };

        var lblTel = new Label { Text = "Telefone", Location = new Point(20, 112), AutoSize = true, ForeColor = CorTextoSuave };
        var txtTel = new TextBox { Location = new Point(20, 132), Width = 300 };

        var lblPlaca = new Label { Text = "Placa *", Location = new Point(20, 168), AutoSize = true, ForeColor = CorTextoSuave };
        var txtPlaca = new TextBox { Location = new Point(20, 188), Width = 144, CharacterCasing = CharacterCasing.Upper, MaxLength = 8, Font = new Font("Consolas", 10.5f, FontStyle.Bold) };

        var lblTipo = new Label { Text = "Tipo", Location = new Point(176, 168), AutoSize = true, ForeColor = CorTextoSuave };
        var cboTipo = new ComboBox { Location = new Point(176, 188), Width = 144, DropDownStyle = ComboBoxStyle.DropDownList };
        cboTipo.Items.AddRange([TipoVeiculo.Carro, TipoVeiculo.Moto, TipoVeiculo.Caminhonete]);
        cboTipo.SelectedIndex = 0;

        var lblModelo = new Label { Text = "Modelo / Cor", Location = new Point(20, 224), AutoSize = true, ForeColor = CorTextoSuave };
        var txtModelo = new TextBox { Location = new Point(20, 244), Width = 300 };

        var lblValor = new Label { Text = "Valor Mensal (R$)", Location = new Point(20, 280), AutoSize = true, ForeColor = CorTextoSuave };
        var numValor = new NumericUpDown { Location = new Point(20, 300), Width = 144, DecimalPlaces = 2, Maximum = 5000, Value = 250m };

        var lblVenc = new Label { Text = "Vencimento", Location = new Point(176, 280), AutoSize = true, ForeColor = CorTextoSuave };
        var dtpVenc = new DateTimePicker { Location = new Point(176, 300), Width = 144, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(30) };

        var lblVaga = new Label { Text = "Vaga Fixa *", Location = new Point(20, 336), AutoSize = true, ForeColor = CorTextoSuave };
        var cboVaga = new ComboBox { Location = new Point(20, 356), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
        foreach (var v in ObterVagasLivres()) cboVaga.Items.Add(v);
        if (cboVaga.Items.Count > 0) cboVaga.SelectedIndex = 0;

        var btnCadastrar = new Button
        {
            Text = "Cadastrar Mensalista",
            Location = new Point(20, 404),
            Size = new Size(300, 40),
            BackColor = CorPrimaria,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnCadastrar.FlatAppearance.BorderSize = 0;
        btnCadastrar.Click += (_, _) =>
        {
            var nome = txtNome.Text.Trim();
            var placa = txtPlaca.Text.Trim().ToUpperInvariant().Replace(" ", "");
            if (nome.Length < 2 || placa.Length < 5)
            {
                MessageBox.Show("Informe o nome e uma placa válida.", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboVaga.SelectedItem is not string vaga)
            {
                MessageBox.Show("Não há vagas livres para reservar.", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var novo = new Mensalista
            {
                Nome = nome,
                Telefone = txtTel.Text.Trim(),
                Placa = placa,
                Vaga = vaga,
                Modelo = txtModelo.Text.Trim(),
                Tipo = (TipoVeiculo)cboTipo.SelectedItem!,
                ValorMensal = numValor.Value,
                DataVencimento = dtpVenc.Value.Date
            };

            if (_banco is null) return;
            var res = _banco.InserirMensalista(novo);
            if (!res.Sucesso)
            {
                MessageBox.Show(res.Mensagem, _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _mensalistas.Add(novo);
            MessageBox.Show(res.Mensagem, _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Information);
            NavegarPara("mensalistas");
        };

        cardForm.Controls.AddRange([lblForm, lblNome, txtNome, lblTel, txtTel, lblPlaca, txtPlaca, lblTipo, cboTipo, lblModelo, txtModelo, lblValor, numValor, lblVenc, dtpVenc, lblVaga, cboVaga, btnCadastrar]);

        // Lista de mensalistas com busca
        var cardLista = new Panel { Dock = DockStyle.Fill, BackColor = CorBranco, Padding = new Padding(16) };
        var topoLista = new Panel { Dock = DockStyle.Top, Height = 40 };
        var lblLista = new Label
        {
            Text = $"Mensalistas ({_mensalistas.Count})",
            Dock = DockStyle.Left,
            Width = 220,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = CorTexto,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var txtBusca = new TextBox
        {
            Dock = DockStyle.Right,
            Width = 250,
            PlaceholderText = "Buscar nome, placa, vaga ou modelo...",
            Font = new Font("Segoe UI", 9.5f),
            BorderStyle = BorderStyle.FixedSingle
        };
        topoLista.Controls.Add(txtBusca);
        topoLista.Controls.Add(lblLista);

        var grid = CriarDataGridBase();
        grid.Columns.Add("Nome", "Nome");
        grid.Columns.Add("Placa", "Placa");
        grid.Columns.Add("Vaga", "Vaga");
        grid.Columns.Add("Modelo", "Modelo");
        grid.Columns.Add("Valor", "Mensalidade");
        grid.Columns.Add("Vencimento", "Vencimento");
        grid.Columns.Add("Status", "Status");
        grid.Columns.Add(new DataGridViewButtonColumn { Name = "Editar", HeaderText = "", Text = "Editar", UseColumnTextForButtonValue = true, Width = 62 });
        grid.Columns.Add(new DataGridViewButtonColumn { Name = "Renovar", HeaderText = "", Text = "+30d", UseColumnTextForButtonValue = true, Width = 58 });
        grid.Columns.Add(new DataGridViewButtonColumn { Name = "Remover", HeaderText = "", Text = "Excluir", UseColumnTextForButtonValue = true, Width = 64 });

        void PreencherGrid(string filtro)
        {
            grid.Rows.Clear();
            var termo = filtro.Trim();
            var filtrados = string.IsNullOrEmpty(termo)
                ? _mensalistas
                : _mensalistas.Where(m =>
                    m.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    m.Placa.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    m.Vaga.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    m.Modelo.Contains(termo, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var m in filtrados)
            {
                var idx = grid.Rows.Add(
                    m.Nome,
                    m.Placa,
                    string.IsNullOrWhiteSpace(m.Vaga) ? "-" : m.Vaga,
                    string.IsNullOrWhiteSpace(m.Modelo) ? "-" : m.Modelo,
                    m.ValorMensal.ToString("C2"),
                    m.DataVencimento.ToString("dd/MM/yyyy"),
                    m.EmDia ? "Em dia" : "Vencido"
                );
                grid.Rows[idx].Tag = m.Id;
                grid.Rows[idx].Cells["Status"].Style.ForeColor = m.EmDia ? CorVerde : Color.FromArgb(225, 29, 72);
            }
            grid.ClearSelection();
        }

        txtBusca.TextChanged += (_, _) => PreencherGrid(txtBusca.Text);
        grid.HandleCreated += (_, _) => PreencherGrid(txtBusca.Text);
        grid.CellContentClick += (_, e) =>
        {
            if (e.RowIndex < 0 || grid.Rows[e.RowIndex].Tag is not int id) return;
            var m = _mensalistas.FirstOrDefault(x => x.Id == id);
            if (m is null) return;

            var col = grid.Columns[e.ColumnIndex].Name;
            if (col == "Editar")
            {
                AbrirDialogoEditarMensalista(m);
            }
            else if (col == "Renovar")
            {
                var baseData = m.DataVencimento.Date >= DateTime.Today ? m.DataVencimento.Date : DateTime.Today;
                m.DataVencimento = baseData.AddDays(30);
                _banco?.AtualizarVencimentoMensalista(m.Id, m.DataVencimento);
                MessageBox.Show($"Plano de {m.Nome} renovado até {m.DataVencimento:dd/MM/yyyy}!", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Information);
                PreencherGrid(txtBusca.Text);
            }
            else if (col == "Remover")
            {
                var resp = MessageBox.Show($"Remover o mensalista {m.Nome} ({m.Placa})?", _config.NomeGaragem, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resp != DialogResult.Yes) return;
                _banco?.RemoverMensalista(m.Id);
                _mensalistas.Remove(m);
                NavegarPara("mensalistas");
            }
        };

        cardLista.Controls.Add(grid);
        cardLista.Controls.Add(topoLista);

        split.Controls.Add(cardForm, 0, 0);
        split.Controls.Add(cardLista, 1, 0);
        return split;
    }

    private void AbrirDialogoEditarMensalista(Mensalista m)
    {
        using var dlg = new Form
        {
            Text = $"Editar Mensalista — {m.Placa}",
            Size = new Size(380, 490),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            BackColor = CorBranco
        };

        var lblNome = new Label { Text = "Nome *", Location = new Point(24, 18), AutoSize = true, ForeColor = CorTextoSuave };
        var txtNome = new TextBox { Location = new Point(24, 38), Width = 316, Text = m.Nome };

        var lblTel = new Label { Text = "Telefone", Location = new Point(24, 74), AutoSize = true, ForeColor = CorTextoSuave };
        var txtTel = new TextBox { Location = new Point(24, 94), Width = 316, Text = m.Telefone };

        var lblPlaca = new Label { Text = "Placa *", Location = new Point(24, 130), AutoSize = true, ForeColor = CorTextoSuave };
        var txtPlaca = new TextBox { Location = new Point(24, 150), Width = 152, CharacterCasing = CharacterCasing.Upper, MaxLength = 8, Font = new Font("Consolas", 10.5f, FontStyle.Bold), Text = m.Placa };

        var lblTipo = new Label { Text = "Tipo", Location = new Point(188, 130), AutoSize = true, ForeColor = CorTextoSuave };
        var cboTipo = new ComboBox { Location = new Point(188, 150), Width = 152, DropDownStyle = ComboBoxStyle.DropDownList };
        cboTipo.Items.AddRange([TipoVeiculo.Carro, TipoVeiculo.Moto, TipoVeiculo.Caminhonete]);
        cboTipo.SelectedItem = m.Tipo;

        var lblModelo = new Label { Text = "Modelo / Cor", Location = new Point(24, 186), AutoSize = true, ForeColor = CorTextoSuave };
        var txtModelo = new TextBox { Location = new Point(24, 206), Width = 316, Text = m.Modelo };

        var lblValor = new Label { Text = "Valor Mensal (R$)", Location = new Point(24, 242), AutoSize = true, ForeColor = CorTextoSuave };
        var numValor = new NumericUpDown { Location = new Point(24, 262), Width = 152, DecimalPlaces = 2, Maximum = 5000, Value = Math.Clamp(m.ValorMensal, 0, 5000) };

        var lblVenc = new Label { Text = "Vencimento", Location = new Point(188, 242), AutoSize = true, ForeColor = CorTextoSuave };
        var dtpVenc = new DateTimePicker { Location = new Point(188, 262), Width = 152, Format = DateTimePickerFormat.Short, Value = m.DataVencimento };

        var lblVaga = new Label { Text = "Vaga Fixa *", Location = new Point(24, 298), AutoSize = true, ForeColor = CorTextoSuave };
        var cboVaga = new ComboBox { Location = new Point(24, 318), Width = 316, DropDownStyle = ComboBoxStyle.DropDownList };
        var vagasDisponiveis = ObterVagasLivres();
        if (!string.IsNullOrWhiteSpace(m.Vaga) && !vagasDisponiveis.Contains(m.Vaga, StringComparer.OrdinalIgnoreCase))
            vagasDisponiveis.Insert(0, m.Vaga);
        foreach (var v in vagasDisponiveis.OrderBy(x => x))
            cboVaga.Items.Add(v);
        if (!string.IsNullOrWhiteSpace(m.Vaga) && cboVaga.Items.Contains(m.Vaga))
            cboVaga.SelectedItem = m.Vaga;
        else if (cboVaga.Items.Count > 0)
            cboVaga.SelectedIndex = 0;

        var chkAtivo = new CheckBox { Text = "Plano ativo", Location = new Point(24, 356), AutoSize = true, Checked = m.Ativo, ForeColor = CorTexto };

        var btnCancelar = new Button
        {
            Text = "Cancelar",
            Location = new Point(108, 396),
            Size = new Size(106, 38),
            BackColor = CorBranco,
            ForeColor = CorTexto,
            FlatStyle = FlatStyle.Flat,
            DialogResult = DialogResult.Cancel
        };

        var btnSalvar = new Button
        {
            Text = "Salvar Alterações",
            Location = new Point(222, 396),
            Size = new Size(118, 38),
            BackColor = CorPrimaria,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSalvar.FlatAppearance.BorderSize = 0;
        btnSalvar.Click += (_, _) =>
        {
            var nome = txtNome.Text.Trim();
            var placa = txtPlaca.Text.Trim().ToUpperInvariant().Replace(" ", "");
            if (nome.Length < 2 || placa.Length < 5)
            {
                MessageBox.Show("Informe o nome e uma placa válida.", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboVaga.SelectedItem is not string vaga)
            {
                MessageBox.Show("Selecione uma vaga fixa.", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var copia = new Mensalista
            {
                Id = m.Id,
                Nome = nome,
                Telefone = txtTel.Text.Trim(),
                Placa = placa,
                Vaga = vaga,
                Modelo = txtModelo.Text.Trim(),
                Tipo = (TipoVeiculo)cboTipo.SelectedItem!,
                ValorMensal = numValor.Value,
                DataVencimento = dtpVenc.Value.Date,
                Ativo = chkAtivo.Checked
            };

            if (_banco is null) return;
            var res = _banco.AtualizarMensalista(copia);
            if (!res.Sucesso)
            {
                MessageBox.Show(res.Mensagem, _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            m.Nome = copia.Nome;
            m.Telefone = copia.Telefone;
            m.Placa = copia.Placa;
            m.Vaga = copia.Vaga;
            m.Modelo = copia.Modelo;
            m.Tipo = copia.Tipo;
            m.ValorMensal = copia.ValorMensal;
            m.DataVencimento = copia.DataVencimento;
            m.Ativo = copia.Ativo;

            MessageBox.Show(res.Mensagem, _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Information);
            dlg.DialogResult = DialogResult.OK;
            dlg.Close();
        };

        dlg.Controls.AddRange([lblNome, txtNome, lblTel, txtTel, lblPlaca, txtPlaca, lblTipo, cboTipo, lblModelo, txtModelo, lblValor, numValor, lblVenc, dtpVenc, lblVaga, cboVaga, chkAtivo, btnCancelar, btnSalvar]);
        dlg.AcceptButton = btnSalvar;
        dlg.CancelButton = btnCancelar;

        if (dlg.ShowDialog(this) == DialogResult.OK)
            NavegarPara("mensalistas");
    }

    private Control CriarTelaHistorico()
    {
        var finalizados = _registros.Where(x => !x.EstaAtivo).OrderByDescending(x => x.HoraSaida).ToList();
        var card = new Panel { Dock = DockStyle.Fill, BackColor = CorBranco, Padding = new Padding(16) };

        var topoBusca = new Panel { Dock = DockStyle.Top, Height = 44 };
        var lblHist = new Label
        {
            Text = "Saídas Finalizadas",
            Dock = DockStyle.Left,
            Width = 220,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = CorTexto,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var btnFechamento = new Button
        {
            Text = "Fechamento do Dia",
            Dock = DockStyle.Right,
            Width = 158,
            BackColor = CorPrimaria,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.0f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnFechamento.FlatAppearance.BorderSize = 0;
        btnFechamento.Click += (_, _) => AbrirFechamentoDoDia();

        var espaco = new Panel { Dock = DockStyle.Right, Width = 10 };

        var txtBusca = new TextBox
        {
            Dock = DockStyle.Right,
            Width = 240,
            PlaceholderText = "Buscar placa, modelo ou vaga...",
            Font = new Font("Segoe UI", 9.5f),
            BorderStyle = BorderStyle.FixedSingle
        };
        topoBusca.Controls.Add(txtBusca);
        topoBusca.Controls.Add(espaco);
        topoBusca.Controls.Add(btnFechamento);
        topoBusca.Controls.Add(lblHist);

        var grid = CriarDataGridBase();
        grid.Columns.Add("Data", "Data");
        grid.Columns.Add("Placa", "Placa");
        grid.Columns.Add("Modelo", "Modelo");
        grid.Columns.Add("Tipo", "Tipo");
        grid.Columns.Add("Vaga", "Vaga");
        grid.Columns.Add("Entrada", "Entrada");
        grid.Columns.Add("Saida", "Saída");
        grid.Columns.Add("Duracao", "Duração");
        grid.Columns.Add("Pagamento", "Pagamento");
        grid.Columns.Add("Valor", "Valor Pago");
        grid.Columns.Add(new DataGridViewButtonColumn { Name = "Comprovante", HeaderText = "", Text = "Recibo", UseColumnTextForButtonValue = true, Width = 72 });

        void PreencherGrid(string filtro)
        {
            grid.Rows.Clear();
            var termo = filtro.Trim();
            var filtrados = string.IsNullOrEmpty(termo)
                ? finalizados
                : finalizados.Where(r =>
                    r.Placa.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    r.Modelo.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                    r.Vaga.Contains(termo, StringComparison.OrdinalIgnoreCase)).ToList();

            foreach (var r in filtrados)
            {
                var idx = grid.Rows.Add(
                    r.HoraSaida?.ToString("dd/MM/yyyy") ?? "-",
                    r.Placa,
                    r.Modelo,
                    r.Tipo.ToString(),
                    r.Vaga,
                    r.HoraEntrada.ToString("HH:mm"),
                    r.HoraSaida?.ToString("HH:mm") ?? "-",
                    CalculadoraTarifa.FormatarDuracao(r.HoraEntrada, r.HoraSaida),
                    r.FormaPagamento ?? "-",
                    r.ValorPago.ToString("C2")
                );
                grid.Rows[idx].Tag = r.Id;
            }
            grid.ClearSelection();
        }

        txtBusca.TextChanged += (_, _) => PreencherGrid(txtBusca.Text);
        grid.HandleCreated += (_, _) => PreencherGrid(txtBusca.Text);
        grid.CellContentClick += (_, e) =>
        {
            if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "Comprovante") return;
            if (grid.Rows[e.RowIndex].Tag is not int id) return;
            var reg = _registros.FirstOrDefault(x => x.Id == id);
            if (reg is not null) MostrarComprovanteSaida(reg);
        };

        card.Controls.Add(grid);
        card.Controls.Add(topoBusca);
        return card;
    }

    private void AbrirFechamentoDoDia()
    {
        using var dlg = new Form
        {
            Text = "Fechamento do Dia / Relatório",
            Size = new Size(500, 520),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            BackColor = CorBranco
        };

        var lblData = new Label { Text = "Data do fechamento:", Location = new Point(20, 20), AutoSize = true, ForeColor = CorTextoSuave };
        var dtpData = new DateTimePicker { Location = new Point(150, 16), Width = 140, Format = DateTimePickerFormat.Short, Value = DateTime.Today };

        var txtRelatorio = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = CorFundo,
            ForeColor = CorTexto,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Consolas", 9.5f),
            Location = new Point(20, 56),
            Size = new Size(444, 355),
            TabStop = false
        };

        string GerarTextoFechamento(DateTime data, out List<RegistroEstacionamento> saidasDia)
        {
            saidasDia = _registros
                .Where(r => !r.EstaAtivo && r.HoraSaida?.Date == data.Date)
                .OrderBy(r => r.HoraSaida)
                .ToList();

            var linha = new string('-', 44);
            var sb = new StringBuilder();
            sb.AppendLine(linha);
            sb.AppendLine($"         {_config.NomeGaragem}");
            sb.AppendLine($"        FECHAMENTO DE {data:dd/MM/yyyy}");
            sb.AppendLine(linha);
            sb.AppendLine($"Operador          : {_nomeUsuario}");
            sb.AppendLine($"Emitido em        : {DateTime.Now:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Saídas no dia     : {saidasDia.Count}");
            sb.AppendLine($"Ainda no pátio    : {_registros.Count(r => r.EstaAtivo)}");
            sb.AppendLine(linha);
            sb.AppendLine("RESUMO POR FORMA DE PAGAMENTO");

            var grupos = saidasDia
                .GroupBy(r => string.IsNullOrWhiteSpace(r.FormaPagamento) ? "Outros" : r.FormaPagamento)
                .OrderByDescending(g => g.Sum(x => x.ValorPago));

            if (!grupos.Any())
            {
                sb.AppendLine("Nenhuma saída registrada nesta data.");
            }
            else
            {
                foreach (var g in grupos)
                {
                    var qtd = g.Count();
                    var totalGrupo = g.Sum(x => x.ValorPago);
                    sb.AppendLine($"{g.Key,-20} {qtd,3}x  {totalGrupo,12:C2}");
                }
            }

            sb.AppendLine(linha);
            sb.AppendLine($"TOTAL RECEBIDO    : {saidasDia.Sum(r => r.ValorPago):C2}");
            sb.AppendLine(linha);

            if (saidasDia.Count > 0)
            {
                sb.AppendLine("DETALHE DAS SAÍDAS");
                foreach (var r in saidasDia)
                    sb.AppendLine($"{r.HoraSaida:HH:mm} {r.Placa,-8} {r.Vaga,-4} {r.ValorPago,9:C2} ({r.FormaPagamento})");
            }

            return sb.ToString();
        }

        void AtualizarRelatorio() => txtRelatorio.Text = GerarTextoFechamento(dtpData.Value.Date, out _);
        dtpData.ValueChanged += (_, _) => AtualizarRelatorio();
        AtualizarRelatorio();

        var btnImprimir = new Button
        {
            Text = "Imprimir",
            Location = new Point(20, 426),
            Size = new Size(104, 38),
            BackColor = CorPrimaria,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.0f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnImprimir.FlatAppearance.BorderSize = 0;
        btnImprimir.Click += (_, _) => ImprimirTexto($"Fechamento_{dtpData.Value:yyyyMMdd}", txtRelatorio.Text, dlg);

        var btnTxt = new Button
        {
            Text = "Salvar .txt",
            Location = new Point(132, 426),
            Size = new Size(108, 38),
            BackColor = CorVerde,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.0f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnTxt.FlatAppearance.BorderSize = 0;
        btnTxt.Click += (_, _) =>
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Salvar Relatório em TXT",
                Filter = "Arquivo de texto (*.txt)|*.txt",
                FileName = $"Fechamento_{dtpData.Value:yyyyMMdd}.txt"
            };
            if (sfd.ShowDialog(dlg) != DialogResult.OK) return;

            File.WriteAllText(sfd.FileName, txtRelatorio.Text, Encoding.UTF8);
            MessageBox.Show("Relatório TXT salvo com sucesso!", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        var btnCsv = new Button
        {
            Text = "Exportar .csv",
            Location = new Point(248, 426),
            Size = new Size(112, 38),
            BackColor = CorAmbar,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.0f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnCsv.FlatAppearance.BorderSize = 0;
        btnCsv.Click += (_, _) =>
        {
            GerarTextoFechamento(dtpData.Value.Date, out var saidasDia);
            using var sfd = new SaveFileDialog
            {
                Title = "Exportar Relatório em CSV (Excel)",
                Filter = "Planilha CSV (*.csv)|*.csv",
                FileName = $"Fechamento_{dtpData.Value:yyyyMMdd}.csv"
            };
            if (sfd.ShowDialog(dlg) != DialogResult.OK) return;

            var csv = new StringBuilder();
            csv.AppendLine("Data;Placa;Modelo;Tipo;Vaga;Entrada;Saida;Duracao;FormaPagamento;ValorPago");
            foreach (var r in saidasDia)
            {
                csv.AppendLine($"{r.HoraSaida:dd/MM/yyyy};{r.Placa};{r.Modelo.Replace(';', ' ')};{r.Tipo};{r.Vaga};{r.HoraEntrada:HH:mm};{r.HoraSaida:HH:mm};{CalculadoraTarifa.FormatarDuracao(r.HoraEntrada, r.HoraSaida)};{r.FormaPagamento};{r.ValorPago:F2}");
            }
            csv.AppendLine($";;;;;;;;TOTAL;{saidasDia.Sum(r => r.ValorPago):F2}");

            File.WriteAllText(sfd.FileName, csv.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            MessageBox.Show("Relatório CSV exportado com sucesso!", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        var btnFechar = new Button
        {
            Text = "Fechar",
            Location = new Point(368, 426),
            Size = new Size(96, 38),
            BackColor = CorBranco,
            ForeColor = CorTexto,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.0f),
            DialogResult = DialogResult.OK
        };

        dlg.Controls.AddRange([lblData, dtpData, txtRelatorio, btnImprimir, btnTxt, btnCsv, btnFechar]);
        dlg.AcceptButton = btnFechar;
        dlg.ShowDialog(this);
    }

    private Control CriarTelaConfiguracoes()
    {
        var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));

        var card = new Panel { Dock = DockStyle.Fill, BackColor = CorBranco, Padding = new Padding(24), Margin = new Padding(0, 0, 16, 0) };
        var lblCfgTitulo = new Label { Text = "Parâmetros da Garagem", Location = new Point(24, 20), AutoSize = true, Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = CorTexto };

        var lblVagas = new Label { Text = "Total de Vagas", Location = new Point(24, 68), AutoSize = true, ForeColor = CorTextoSuave };
        var numVagas = new NumericUpDown { Location = new Point(24, 90), Width = 140, Minimum = 4, Maximum = 100, Value = _config.TotalVagas };

        var lblHora1 = new Label { Text = "1ª Hora — Carro (R$)", Location = new Point(24, 134), AutoSize = true, ForeColor = CorTextoSuave };
        var numHora1 = new NumericUpDown { Location = new Point(24, 156), Width = 140, DecimalPlaces = 2, Maximum = 500, Value = _config.PrimeiraHoraCarro };

        var lblHoraAdd = new Label { Text = "Hora Adicional (R$)", Location = new Point(190, 134), AutoSize = true, ForeColor = CorTextoSuave };
        var numHoraAdd = new NumericUpDown { Location = new Point(190, 156), Width = 140, DecimalPlaces = 2, Maximum = 500, Value = _config.HoraAdicional };

        var lblTol = new Label { Text = "Tolerância (min)", Location = new Point(24, 200), AutoSize = true, ForeColor = CorTextoSuave };
        var numTol = new NumericUpDown { Location = new Point(24, 222), Width = 140, Maximum = 120, Value = _config.ToleranciaMinutos };

        var btnSalvar = new Button
        {
            Text = "Salvar Configurações",
            Location = new Point(24, 274),
            Size = new Size(190, 38),
            BackColor = CorPrimaria,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSalvar.FlatAppearance.BorderSize = 0;
        btnSalvar.Click += (_, _) =>
        {
            var ocupadas = ObterVagasOcupadas().Count;
            if ((int)numVagas.Value < ocupadas)
            {
                MessageBox.Show($"A capacidade não pode ser menor que as vagas ocupadas/reservadas ({ocupadas}).", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _config.TotalVagas = (int)numVagas.Value;
            _config.PrimeiraHoraCarro = numHora1.Value;
            _config.HoraAdicional = numHoraAdd.Value;
            _config.ToleranciaMinutos = (int)numTol.Value;
            _banco?.SalvarConfiguracao(_config);
            AtualizarIndicadoresSidebar();
            MessageBox.Show("Configurações salvas!", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        card.Controls.AddRange([lblCfgTitulo, lblVagas, numVagas, lblHora1, numHora1, lblHoraAdd, numHoraAdd, lblTol, numTol, btnSalvar]);

        // Backup e Restauração
        var cardBackup = new Panel { Dock = DockStyle.Fill, BackColor = CorBranco, Padding = new Padding(24) };
        var lblBkTitulo = new Label { Text = "Backup e Restauração", Location = new Point(24, 20), AutoSize = true, Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = CorTexto };
        var nomeArquivoDb = _banco is null ? "-" : Path.GetFileName(_banco.CaminhoArquivo);
        var lblBkDesc = new Label
        {
            Text = $"Salve uma cópia segura do seu banco de dados ou restaure um backup anterior.\n\nBanco atual desta conta:\n{nomeArquivoDb}",
            Location = new Point(24, 62),
            Size = new Size(340, 86),
            ForeColor = CorTextoSuave
        };

        var btnBackup = new Button
        {
            Text = "Fazer Backup (.db)",
            Location = new Point(24, 162),
            Size = new Size(220, 40),
            BackColor = CorVerde,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnBackup.FlatAppearance.BorderSize = 0;
        btnBackup.Click += (_, _) =>
        {
            if (_banco is null) return;
            using var sfd = new SaveFileDialog
            {
                Title = "Salvar Backup do Banco de Dados",
                Filter = "Banco SQLite (*.db)|*.db",
                FileName = $"Backup_HSParkControl_{_nomeUsuario}_{DateTime.Now:yyyyMMdd_HHmm}.db"
            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _banco.FazerBackup(sfd.FileName);
                MessageBox.Show("Backup criado com sucesso!", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao criar backup:\n{ex.Message}", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };

        var btnRestaurar = new Button
        {
            Text = "Restaurar Backup (.db)",
            Location = new Point(24, 214),
            Size = new Size(220, 40),
            BackColor = CorBranco,
            ForeColor = Color.FromArgb(190, 18, 60),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnRestaurar.FlatAppearance.BorderColor = Color.FromArgb(253, 164, 175);
        btnRestaurar.FlatAppearance.BorderSize = 1;
        btnRestaurar.Click += (_, _) =>
        {
            if (_banco is null) return;
            using var ofd = new OpenFileDialog
            {
                Title = "Selecionar Backup para Restaurar",
                Filter = "Banco SQLite (*.db)|*.db"
            };
            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            var confirma = MessageBox.Show(
                "Atenção: restaurar um backup vai substituir TODOS os registros, mensalistas e configurações atuais desta conta.\n\nDeseja continuar?",
                _config.NomeGaragem,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirma != DialogResult.Yes) return;

            var res = _banco.RestaurarBackup(ofd.FileName);
            MessageBox.Show(res.Mensagem, _config.NomeGaragem, MessageBoxButtons.OK, res.Sucesso ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Sucesso)
            {
                RecarregarDadosBanco();
                NavegarPara("settings");
            }
        };

        cardBackup.Controls.AddRange([lblBkTitulo, lblBkDesc, btnBackup, btnRestaurar]);

        split.Controls.Add(card, 0, 0);
        split.Controls.Add(cardBackup, 1, 0);
        return split;
    }

    private void AbrirDialogoSaida(int id)
    {
        var reg = _registros.FirstOrDefault(r => r.Id == id && r.EstaAtivo);
        if (reg is null) return;

        var agora = DateTime.Now;
        var ehMensalista = EhMensalistaEmDia(reg.Placa);
        var total = ehMensalista ? 0m : CalculadoraTarifa.Calcular(reg.HoraEntrada, reg.Tipo, _config, agora);
        var duracao = CalculadoraTarifa.FormatarDuracao(reg.HoraEntrada, agora);

        using var dlg = new Form
        {
            Text = "Confirmar Saída — " + reg.Placa,
            Size = new Size(380, 320),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            BackColor = CorBranco
        };

        var lblInfo = new Label
        {
            Location = new Point(22, 20),
            Size = new Size(320, 120),
            Font = new Font("Segoe UI", 9.8f),
            Text = $"Placa: {reg.Placa}\nVeículo: {reg.Modelo} ({reg.Tipo})\nVaga: {reg.Vaga}\nEntrada: {reg.HoraEntrada:HH:mm}  |  Permanência: {duracao}\n\nTotal a cobrar: {(ehMensalista ? "R$ 0,00 (Mensalista em dia)" : total.ToString("C2"))}"
        };
        var lblPag = new Label { Text = "Forma de pagamento:", Location = new Point(22, 152), AutoSize = true, ForeColor = CorTextoSuave };
        var cboPag = new ComboBox { Location = new Point(22, 174), Width = 318, DropDownStyle = ComboBoxStyle.DropDownList };
        cboPag.Items.AddRange(ehMensalista
            ? ["Mensalista", "Pix", "Cartão de Crédito", "Cartão de Débito", "Dinheiro"]
            : ["Pix", "Cartão de Crédito", "Cartão de Débito", "Dinheiro"]);
        cboPag.SelectedIndex = 0;

        var btnConfirmar = new Button
        {
            Text = "Finalizar Saída",
            Location = new Point(190, 222),
            Size = new Size(150, 38),
            BackColor = CorVerde,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            DialogResult = DialogResult.OK
        };
        btnConfirmar.FlatAppearance.BorderSize = 0;

        var btnCancelar = new Button
        {
            Text = "Cancelar",
            Location = new Point(88, 222),
            Size = new Size(92, 38),
            FlatStyle = FlatStyle.Flat,
            DialogResult = DialogResult.Cancel
        };

        dlg.Controls.AddRange([lblInfo, lblPag, cboPag, btnCancelar, btnConfirmar]);
        dlg.AcceptButton = btnConfirmar;
        dlg.CancelButton = btnCancelar;

        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            reg.HoraSaida = agora;
            reg.ValorPago = total;
            reg.FormaPagamento = cboPag.SelectedItem?.ToString() ?? "Pix";
            _banco?.FinalizarSaida(reg);
            MostrarComprovanteSaida(reg);
            NavegarPara(_viewAtual);
        }
    }

    private void MostrarComprovanteSaida(RegistroEstacionamento reg)
    {
        var saida = reg.HoraSaida ?? DateTime.Now;
        var duracao = CalculadoraTarifa.FormatarDuracao(reg.HoraEntrada, saida);
        var linha = new string('-', 36);

        var texto = $"""
            {linha}
                     {_config.NomeGaragem}
                 COMPROVANTE DE SAÍDA
            {linha}
            Operador  : {_nomeUsuario}
            Data      : {saida:dd/MM/yyyy HH:mm}
            {linha}
            Placa     : {reg.Placa}
            Modelo    : {(string.IsNullOrWhiteSpace(reg.Modelo) ? "-" : reg.Modelo)}
            Tipo      : {reg.Tipo}
            Vaga      : {reg.Vaga}
            Entrada   : {reg.HoraEntrada:dd/MM/yyyy HH:mm}
            Saída     : {saida:dd/MM/yyyy HH:mm}
            Tempo     : {duracao}
            Pagamento : {reg.FormaPagamento ?? "-"}
            {linha}
            TOTAL PAGO: {reg.ValorPago:C2}
            {linha}
            Obrigado pela preferência!
            """;

        using var dlg = new Form
        {
            Text = $"Comprovante — {reg.Placa}",
            Size = new Size(430, 445),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            BackColor = CorBranco
        };

        var txtComprovante = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            BackColor = CorFundo,
            ForeColor = CorTexto,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Consolas", 9.5f),
            Location = new Point(20, 18),
            Size = new Size(374, 315),
            Text = texto,
            TabStop = false
        };

        var btnImprimir = new Button
        {
            Text = "Imprimir",
            Location = new Point(20, 348),
            Size = new Size(120, 38),
            BackColor = CorPrimaria,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnImprimir.FlatAppearance.BorderSize = 0;
        btnImprimir.Click += (_, _) => ImprimirTexto($"Comprovante_{reg.Placa}", texto, dlg);

        var btnSalvarTxt = new Button
        {
            Text = "Salvar .txt",
            Location = new Point(148, 348),
            Size = new Size(120, 38),
            BackColor = CorVerde,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSalvarTxt.FlatAppearance.BorderSize = 0;
        btnSalvarTxt.Click += (_, _) =>
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Salvar Comprovante",
                Filter = "Arquivo de texto (*.txt)|*.txt",
                FileName = $"Comprovante_{reg.Placa}_{saida:yyyyMMdd_HHmm}.txt"
            };

            if (sfd.ShowDialog(dlg) != DialogResult.OK) return;

            File.WriteAllText(sfd.FileName, texto, Encoding.UTF8);
            MessageBox.Show("Comprovante salvo com sucesso!", _config.NomeGaragem, MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        var btnFecharComprovante = new Button
        {
            Text = "Fechar",
            Location = new Point(276, 348),
            Size = new Size(118, 38),
            BackColor = CorBranco,
            ForeColor = CorTexto,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f),
            DialogResult = DialogResult.OK
        };

        dlg.Controls.AddRange([txtComprovante, btnImprimir, btnSalvarTxt, btnFecharComprovante]);
        dlg.AcceptButton = btnFecharComprovante;
        dlg.ShowDialog(this);
    }

    private void ImprimirTexto(string nomeDocumento, string texto, IWin32Window owner)
    {
        try
        {
            using var doc = new PrintDocument();
            doc.DocumentName = nomeDocumento;
            doc.PrintPage += (_, ev) =>
            {
                if (ev.Graphics is null) return;
                using var fonte = new Font("Consolas", 9.5f);
                using var brush = new SolidBrush(Color.Black);
                var largura = ev.MarginBounds.Width > 0 ? ev.MarginBounds.Width : 300;
                var area = new RectangleF(16, 16, largura, ev.PageBounds.Height - 32);
                ev.Graphics.DrawString(texto, fonte, brush, area);
                ev.HasMorePages = false;
            };

            using var pd = new PrintDialog
            {
                Document = doc,
                UseEXDialog = true
            };

            if (pd.ShowDialog(owner) == DialogResult.OK)
                doc.Print();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Não foi possível imprimir.\n\nDetalhe: {ex.Message}",
                _config.NomeGaragem,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private HashSet<string> ObterVagasOcupadas()
    {
        var ocupadas = _registros
            .Where(r => r.EstaAtivo)
            .Select(r => r.Vaga)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var m in _mensalistas.Where(m => m.EmDia && !string.IsNullOrWhiteSpace(m.Vaga)))
            ocupadas.Add(m.Vaga);

        return ocupadas;
    }

    private List<string> GerarLabelsVagas()
    {
        var lista = new List<string>(_config.TotalVagas);
        for (int i = 1; i <= _config.TotalVagas; i++)
        {
            var letra = (char)('A' + ((i - 1) / 10));
            var num = ((i - 1) % 10) + 1;
            lista.Add($"{letra}{num:00}");
        }
        return lista;
    }

    private List<string> ObterVagasLivres()
    {
        var ocupadas = ObterVagasOcupadas();
        return GerarLabelsVagas().Where(v => !ocupadas.Contains(v)).ToList();
    }

    private static DataGridView CriarDataGridBase()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = CorBranco,
            BorderStyle = BorderStyle.None,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            EnableHeadersVisualStyles = false,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = CorBorda,
            RowTemplate = { Height = 38 }
        };

        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = CorTextoSuave;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = CorTextoSuave;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.8f, FontStyle.Bold);
        grid.ColumnHeadersHeight = 38;

        grid.DefaultCellStyle.SelectionBackColor = CorPrimariaClara;
        grid.DefaultCellStyle.SelectionForeColor = CorTexto;
        grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

        return grid;
    }

    private void btnFechar_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void btnMinimizar_Click(object sender, EventArgs e)
    {
        WindowState = FormWindowState.Minimized;
    }
}