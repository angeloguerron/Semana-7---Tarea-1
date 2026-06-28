namespace MonitoreoAmbiental.WinForms.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel panelCabecera = null!;
    private Label lblMarca = null!;
    private Label lblTitulo = null!;
    private Label lblUsuario = null!;
    private Label lblRol = null!;
    private Button btnCerrarSesion = null!;
    private Panel panelMenu = null!;
    private Button btnInicio = null!;
    private Button btnUsuarios = null!;
    private Button btnDispositivos = null!;
    private Button btnMediciones = null!;
    private Button btnAuditoria = null!;
    private Panel panelContenido = null!;
    private TableLayoutPanel tablaIndicadores = null!;
    private Label lblCantidadUsuarios = null!;
    private Label lblCantidadDispositivos = null!;
    private Label lblCantidadMediciones = null!;
    private Label lblCantidadBloqueos = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        panelCabecera = new Panel();
        lblMarca = new Label();
        lblTitulo = new Label();
        lblUsuario = new Label();
        lblRol = new Label();
        btnCerrarSesion = new Button();
        panelMenu = new Panel();
        btnInicio = new Button();
        btnUsuarios = new Button();
        btnDispositivos = new Button();
        btnMediciones = new Button();
        btnAuditoria = new Button();
        panelContenido = new Panel();
        tablaIndicadores = new TableLayoutPanel();
        panelCabecera.SuspendLayout();
        panelMenu.SuspendLayout();
        panelContenido.SuspendLayout();
        SuspendLayout();
        panelCabecera.BackColor = Color.FromArgb(43, 48, 54);
        panelCabecera.Controls.Add(lblMarca);
        panelCabecera.Controls.Add(lblTitulo);
        panelCabecera.Controls.Add(lblUsuario);
        panelCabecera.Controls.Add(lblRol);
        panelCabecera.Controls.Add(btnCerrarSesion);
        panelCabecera.Dock = DockStyle.Top;
        panelCabecera.Height = 68;
        lblMarca.AutoSize = true;
        lblMarca.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblMarca.ForeColor = Color.White;
        lblMarca.Location = new Point(24, 20);
        lblMarca.Text = "CLIMA PUYO | OPERACIONES";
        lblTitulo.AutoSize = true;
        lblTitulo.Font = new Font("Segoe UI", 11F);
        lblTitulo.ForeColor = Color.Gainsboro;
        lblTitulo.Location = new Point(330, 24);
        lblTitulo.Text = "Resumen general";
        lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblUsuario.ForeColor = Color.White;
        lblUsuario.Location = new Point(805, 12);
        lblUsuario.Size = new Size(230, 22);
        lblUsuario.TextAlign = ContentAlignment.MiddleRight;
        lblRol.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblRol.ForeColor = Color.Gainsboro;
        lblRol.Location = new Point(805, 35);
        lblRol.Size = new Size(230, 22);
        lblRol.TextAlign = ContentAlignment.MiddleRight;
        btnCerrarSesion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCerrarSesion.BackColor = Color.FromArgb(205, 75, 67);
        btnCerrarSesion.FlatStyle = FlatStyle.Flat;
        btnCerrarSesion.ForeColor = Color.White;
        btnCerrarSesion.Location = new Point(1050, 15);
        btnCerrarSesion.Size = new Size(105, 38);
        btnCerrarSesion.Text = "Salir";
        btnCerrarSesion.Click += btnCerrarSesion_Click;
        panelMenu.BackColor = Color.White;
        panelMenu.Controls.Add(btnInicio);
        panelMenu.Controls.Add(btnUsuarios);
        panelMenu.Controls.Add(btnDispositivos);
        panelMenu.Controls.Add(btnMediciones);
        panelMenu.Controls.Add(btnAuditoria);
        panelMenu.Dock = DockStyle.Top;
        panelMenu.Height = 56;
        ConfigurarMenu(btnInicio, "Resumen", 24);
        ConfigurarMenu(btnUsuarios, "Usuarios", 182);
        ConfigurarMenu(btnDispositivos, "Dispositivos", 340);
        ConfigurarMenu(btnMediciones, "Mediciones", 498);
        ConfigurarMenu(btnAuditoria, "Auditoria", 656);
        btnUsuarios.Tag = "Admin";
        btnDispositivos.Tag = "Admin,Operador,Consulta";
        btnMediciones.Tag = "Admin,Operador,Consulta";
        btnAuditoria.Tag = "Admin";
        btnInicio.Click += btnInicio_Click;
        btnUsuarios.Click += btnUsuarios_Click;
        btnDispositivos.Click += btnDispositivos_Click;
        btnMediciones.Click += btnMediciones_Click;
        btnAuditoria.Click += btnAuditoria_Click;
        panelContenido.BackColor = Color.FromArgb(238, 242, 243);
        panelContenido.Controls.Add(tablaIndicadores);
        panelContenido.Dock = DockStyle.Fill;
        panelContenido.Padding = new Padding(34, 50, 34, 30);
        tablaIndicadores.ColumnCount = 4;
        tablaIndicadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tablaIndicadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tablaIndicadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tablaIndicadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tablaIndicadores.Controls.Add(CrearIndicador("USUARIOS", out lblCantidadUsuarios, Color.FromArgb(25, 117, 145)), 0, 0);
        tablaIndicadores.Controls.Add(CrearIndicador("ESTACIONES", out lblCantidadDispositivos, Color.FromArgb(68, 91, 123)), 1, 0);
        tablaIndicadores.Controls.Add(CrearIndicador("LECTURAS", out lblCantidadMediciones, Color.FromArgb(218, 153, 43)), 2, 0);
        tablaIndicadores.Controls.Add(CrearIndicador("BLOQUEOS", out lblCantidadBloqueos, Color.FromArgb(205, 75, 67)), 3, 0);
        tablaIndicadores.Dock = DockStyle.Top;
        tablaIndicadores.Height = 170;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1180, 700);
        Controls.Add(panelContenido);
        Controls.Add(panelMenu);
        Controls.Add(panelCabecera);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(1080, 700);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Clima Puyo - Consola de operaciones";
        WindowState = FormWindowState.Maximized;
        Load += MainForm_Load;
        panelCabecera.ResumeLayout(false);
        panelCabecera.PerformLayout();
        panelMenu.ResumeLayout(false);
        panelContenido.ResumeLayout(false);
        ResumeLayout(false);
    }

    private static void ConfigurarMenu(Button button, string text, int left)
    {
        button.BackColor = Color.White;
        button.FlatStyle = FlatStyle.Flat;
        button.Location = new Point(left, 8);
        button.Size = new Size(150, 40);
        button.Text = text;
    }

    private static Panel CrearIndicador(string title, out Label value, Color accent)
    {
        var panel = new Panel { BackColor = Color.White, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 14, 0) };
        panel.Controls.Add(new Panel { BackColor = accent, Dock = DockStyle.Left, Width = 5 });
        value = new Label { AutoSize = true, Font = new Font("Segoe UI", 28F, FontStyle.Bold), Location = new Point(28, 35), Text = "-" };
        panel.Controls.Add(value);
        panel.Controls.Add(new Label { AutoSize = true, ForeColor = Color.DimGray, Location = new Point(30, 108), Text = title });
        return panel;
    }
}
