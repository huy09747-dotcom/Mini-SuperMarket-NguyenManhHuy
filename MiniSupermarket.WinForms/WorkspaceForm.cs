using System.Globalization;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

public class WorkspaceForm : Form
{
    public bool Busy { get; private set; }

    protected async Task RunAsync(Func<Task> action)
    {
        if (Busy) return;
        Busy = true;
        UseWaitCursor = true;
        Enabled = false;
        try
        {
            await action();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or InvalidDataException)
        {
            var message = ex is HttpRequestException { StatusCode: System.Net.HttpStatusCode.Unauthorized }
                ? "Phiên đăng nhập đã hết hiệu lực. Hãy đăng xuất rồi đăng nhập lại." : ex.Message;
            MessageBox.Show(this, message, "Snack & Drink 24h", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            Enabled = true;
            UseWaitCursor = false;
            Busy = false;
        }
    }
}

internal static class Ui
{
    public static readonly Color Ink = Color.FromArgb(38, 35, 65);
    public static readonly Color Muted = Color.FromArgb(89, 86, 115);
    public static readonly Color Canvas = Color.FromArgb(246, 245, 252);
    public static readonly Color Sidebar = Color.FromArgb(36, 31, 68);
    public static readonly Color SidebarHover = Color.FromArgb(63, 54, 105);
    public static readonly Color Gold = Color.FromArgb(255, 209, 117);
    public static readonly Color Primary = Color.FromArgb(92, 67, 190);
    public static readonly Color Secondary = Color.FromArgb(232, 228, 250);
    public static readonly Color Green = Color.FromArgb(0, 114, 86);
    public static readonly Color Red = Color.FromArgb(182, 42, 68);
    public static readonly Color Rose = Color.FromArgb(255, 232, 237);
    public static readonly Color Mint = Color.FromArgb(220, 247, 235);
    public static readonly Color Cream = Color.FromArgb(255, 241, 212);
    private static readonly Color GridHeader = Color.FromArgb(66, 56, 113);
    private static readonly Color Selection = Color.FromArgb(216, 209, 255);

    public static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

    public static string Money(decimal amount) => amount.ToString("N0", Vi) + " đ";

    public static Label Label(string text, float size = 10, bool bold = false, Color? color = null) => new()
    {
        Text = text, UseMnemonic = false, ForeColor = color ?? Ink, Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
        TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true, Margin = new Padding(4)
    };

    public static Button Button(string text, Color? background = null) =>
        Style(new Button { Text = text, AutoSize = true }, background);

    public static Button Style(Button button, Color? background = null)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        SetButtonColor(button, background ?? Secondary);
        button.Cursor = Cursors.Hand;
        button.UseVisualStyleBackColor = false;
        button.MinimumSize = new Size(78, 32);
        button.Padding = new Padding(6, 0, 6, 0);
        return button;
    }

    public static void SetButtonColor(Button button, Color background)
    {
        button.BackColor = background;
        button.ForeColor = background == Secondary || background == Gold ? Ink : Color.White;
        button.FlatAppearance.MouseOverBackColor = background == Sidebar ? SidebarHover :
            background == Secondary ? Selection :
            background == Gold ? Color.FromArgb(255, 223, 153) : ControlPaint.Dark(background, 0.1f);
        button.FlatAppearance.MouseDownBackColor = background == Secondary ? Color.FromArgb(202, 193, 250) :
            background == Gold ? Color.FromArgb(255, 192, 80) : ControlPaint.Dark(background, 0.2f);
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(231, 228, 245);
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeader;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 7, 4, 7);
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.DefaultCellStyle.Padding = new Padding(4, 5, 4, 5);
        grid.DefaultCellStyle.ForeColor = Ink;
        grid.RowsDefaultCellStyle.SelectionBackColor = Selection;
        grid.RowsDefaultCellStyle.SelectionForeColor = Ink;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 248, 255);
        grid.RowTemplate.MinimumHeight = 35;
    }

    public static DataGridView Grid() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false, RowHeadersVisible = false,
        AllowUserToAddRows = false, AllowUserToDeleteRows = false, MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
        DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True, FormatProvider = Vi }
    };
}
