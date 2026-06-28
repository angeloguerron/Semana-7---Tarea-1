namespace MonitoreoAmbiental.WinForms.Forms;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;
    private Panel panelFondo = null!;
    private Panel panelTarjeta = null!;
    private Panel panelBanner = null!;
    private Label lblMarca = null!;
    private Label lblTitulo = null!;
    private Label lblUsuario = null!;
    private TextBox txtUsuario = null!;
    private Label lblClave = null!;
    private TextBox txtClave = null!;
    private Label lblAyuda = null!;
    private Button btnIngresar = null!;
    private Label lblEstado = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        panelFondo = new Panel();
        panelTarjeta = new Panel();
        panelBanner = new Panel();
        lblMarca = new Label();
        lblTitulo = new Label();
        lblUsuario = new Label();
        txtUsuario = new TextBox();
        lblClave = new Label();
        txtClave = new TextBox();
        lblAyuda = new Label();
        btnIngresar = new Button();
        lblEstado = new Label();
        panelFondo.SuspendLayout();
        panelTarjeta.SuspendLayout();
        panelBanner.SuspendLayout();
        SuspendLayout();
        panelFondo.BackColor = Color.FromArgb(43, 48, 54);
        panelFondo.Controls.Add(panelTarjeta);
        panelFondo.Dock = DockStyle.Fill;
        panelTarjeta.Anchor = AnchorStyles.None;
        panelTarjeta.BackColor = Color.White;
        panelTarjeta.Controls.Add(panelBanner);
        panelTarjeta.Controls.Add(lblTitulo);
        panelTarjeta.Controls.Add(lblUsuario);
        panelTarjeta.Controls.Add(txtUsuario);
        panelTarjeta.Controls.Add(lblClave);
        panelTarjeta.Controls.Add(txtClave);
        panelTarjeta.Controls.Add(lblAyuda);
        panelTarjeta.Controls.Add(btnIngresar);
        panelTarjeta.Controls.Add(lblEstado);
        panelTarjeta.Location = new Point(225, 35);
        panelTarjeta.Size = new Size(480, 540);
        panelBanner.BackColor = Color.FromArgb(25, 117, 145);
        panelBanner.Controls.Add(lblMarca);
        panelBanner.Dock = DockStyle.Top;
        panelBanner.Height = 132;
        lblMarca.Dock = DockStyle.Fill;
        lblMarca.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblMarca.ForeColor = Color.White;
        lblMarca.Text = "CLIMA PUYO\nCENTRO DE OPERACIONES";
        lblMarca.TextAlign = ContentAlignment.MiddleCenter;
        lblTitulo.AutoSize = true;
        lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTitulo.Location = new Point(48, 165);
        lblTitulo.Text = "Identificacion del operador";
        lblUsuario.AutoSize = true;
        lblUsuario.Location = new Point(48, 221);
        lblUsuario.Text = "Usuario";
        txtUsuario.Location = new Point(48, 245);
        txtUsuario.Size = new Size(384, 25);
        txtUsuario.Text = "admin";
        lblClave.AutoSize = true;
        lblClave.Location = new Point(48, 290);
        lblClave.Text = "Contrasena";
        txtClave.Location = new Point(48, 314);
        txtClave.Size = new Size(384, 25);
        txtClave.Text = "Admin123*";
        txtClave.UseSystemPasswordChar = true;
        lblAyuda.AutoSize = true;
        lblAyuda.ForeColor = Color.DimGray;
        lblAyuda.Location = new Point(48, 360);
        lblAyuda.Text = "Perfiles disponibles: admin, operador y consulta";
        btnIngresar.BackColor = Color.FromArgb(25, 117, 145);
        btnIngresar.FlatStyle = FlatStyle.Flat;
        btnIngresar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnIngresar.ForeColor = Color.White;
        btnIngresar.Location = new Point(48, 402);
        btnIngresar.Size = new Size(384, 45);
        btnIngresar.Text = "Abrir consola";
        btnIngresar.Click += btnIngresar_Click;
        lblEstado.AutoSize = true;
        lblEstado.ForeColor = Color.Firebrick;
        lblEstado.Location = new Point(48, 469);
        AcceptButton = btnIngresar;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(930, 610);
        Controls.Add(panelFondo);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(860, 580);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Clima Puyo - Acceso";
        Shown += Form1_Shown;
        panelFondo.ResumeLayout(false);
        panelTarjeta.ResumeLayout(false);
        panelTarjeta.PerformLayout();
        panelBanner.ResumeLayout(false);
        ResumeLayout(false);
    }
}
