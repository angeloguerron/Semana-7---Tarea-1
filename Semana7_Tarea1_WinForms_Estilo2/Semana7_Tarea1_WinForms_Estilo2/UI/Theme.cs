namespace MonitoreoAmbiental.WinForms.UI;

public static class Theme
{
    public static readonly Color Background = Color.FromArgb(238, 242, 243);
    public static readonly Color Surface = Color.White;
    public static readonly Color Sidebar = Color.FromArgb(43, 48, 54);
    public static readonly Color SidebarHover = Color.FromArgb(62, 68, 75);
    public static readonly Color Primary = Color.FromArgb(25, 117, 145);
    public static readonly Color PrimaryDark = Color.FromArgb(18, 83, 104);
    public static readonly Color Warning = Color.FromArgb(218, 153, 43);
    public static readonly Color Danger = Color.FromArgb(205, 75, 67);
    public static readonly Color Text = Color.FromArgb(35, 41, 46);
    public static readonly Color Muted = Color.FromArgb(103, 114, 120);
    public static readonly Color Border = Color.FromArgb(205, 214, 217);

    public const string IconDashboard = "\u25A6";
    public const string IconUsers = "\u2637";
    public const string IconDevice = "\u25A3";
    public const string IconMeasurement = "\u2103";
    public const string IconAudit = "\u26A0";
    public const string IconLogout = "\u2192";
    public const string IconAdd = "+";
    public const string IconEdit = "\u270E";
    public const string IconDelete = "\u2715";
    public const string IconRefresh = "\u21BB";
    public const string IconSearch = "\u2315";

    public static Button CreateCommandButton(string text, string icon, Color? backColor = null)
    {
        var color = backColor ?? Primary;
        var button = new Button
        {
            AutoSize = false,
            Height = 38,
            Width = 116,
            Text = $"{icon}  {text}",
            Font = new Font("Segoe UI Semibold", 9.5f),
            ForeColor = Color.White,
            BackColor = color,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 8, 0)
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = color == Danger ? Color.FromArgb(174, 57, 51) : PrimaryDark;
        return button;
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Border;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.AutoGenerateColumns = false;
        grid.RowTemplate.Height = 38;
        grid.ColumnHeadersHeight = 42;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Sidebar,
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 9.5f),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            SelectionBackColor = Sidebar,
            SelectionForeColor = Color.White,
            Padding = new Padding(7, 0, 7, 0)
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Surface,
            ForeColor = Text,
            SelectionBackColor = Color.FromArgb(202, 229, 236),
            SelectionForeColor = Text,
            Font = new Font("Segoe UI", 9.5f),
            Padding = new Padding(7, 0, 7, 0)
        };
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 250);
    }

    public static DataGridViewTextBoxColumn TextColumn(string header, string property, int fillWeight = 100) => new()
    {
        HeaderText = header,
        DataPropertyName = property,
        AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
        FillWeight = fillWeight,
        SortMode = DataGridViewColumnSortMode.Automatic
    };
}

public static class UiMessages
{
    public static void Error(Exception ex)
    {
        var message = ex.Message;
        if (ex is MySqlConnector.MySqlException mysql && mysql.Number == 1062)
            message = "Ya existe un registro con ese codigo o nombre de usuario.";
        if (ex is MySqlConnector.MySqlException mysqlFk && mysqlFk.Number == 1451)
            message = "El registro no puede eliminarse porque tiene mediciones relacionadas.";
        MessageBox.Show(message, "No se pudo completar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
