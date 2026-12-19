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
    public static readonly Color Navy = Color.FromArgb(23, 34, 56);
    public static readonly Color Teal = Color.FromArgb(0, 112, 104);
    public static readonly Color Red = Color.FromArgb(173, 48, 48);
    public static readonly Color Canvas = Color.FromArgb(242, 246, 250);
    public static readonly Color Muted = Color.FromArgb(78, 96, 119);
    public static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

    public static string Money(decimal amount) => amount.ToString("N0", Vi) + " đ";

    public static Label Label(string text, float size = 10, bool bold = false, Color? color = null) => new()
    {
        Text = text, UseMnemonic = false, ForeColor = color ?? Navy, Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
        TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true, Margin = new Padding(4)
    };

    public static Button Button(string text, Color? background = null) =>
        Style(new Button { Text = text, AutoSize = true }, background);

    public static Button Style(Button button, Color? background = null)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = background ?? Color.FromArgb(223, 233, 241);
        button.ForeColor = background == null ? Navy : Color.White;
        button.Cursor = Cursors.Hand;
        button.UseVisualStyleBackColor = false;
        button.MinimumSize = new Size(78, 32);
        button.Padding = new Padding(6, 0, 6, 0);
        return button;
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(226, 233, 241);
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Navy;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Navy;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 7, 4, 7);
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.DefaultCellStyle.Padding = new Padding(4, 5, 4, 5);
        grid.DefaultCellStyle.ForeColor = Navy;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(196, 237, 230);
        grid.DefaultCellStyle.SelectionForeColor = Navy;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 251);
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
