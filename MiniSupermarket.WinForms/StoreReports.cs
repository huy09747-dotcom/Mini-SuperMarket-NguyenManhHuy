using System.Globalization;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal static class StoreReports
{
    private record Brand(int BrandId, string BrandName, string? Description, int ProductCount);
    private record Batch(int BatchId, string BatchCode, string ProductName, DateOnly ManufactureDate,
        DateOnly ExpiryDate, int Quantity, decimal ImportPrice);
    private record Order(string OrderNumber, DateTime OrderDate, string CustomerName, decimal TotalAmount,
        decimal Discount, decimal FinalAmount, string PaymentMethod, string Status);

    public static Form Brands()
    {
        var form = new ReportForm<Brand>("Thương hiệu", "brands", "Tìm tên thương hiệu hoặc mô tả",
            b => $"{b.BrandName} {b.Description}");
        form.AddColumn(nameof(Brand.BrandId), "Mã", 60);
        form.AddColumn(nameof(Brand.BrandName), "Thương hiệu", 180);
        form.AddColumn(nameof(Brand.Description), "Mô tả", 300);
        form.AddColumn(nameof(Brand.ProductCount), "Số sản phẩm", 110);
        return form;
    }

    public static Form Batches()
    {
        var form = new ReportForm<Batch>("Lô hàng", "productbatches", "Tìm mã lô hoặc tên sản phẩm",
            b => $"{b.BatchCode} {b.ProductName}");
        form.AddColumn(nameof(Batch.BatchCode), "Mã lô", 150);
        form.AddColumn(nameof(Batch.ProductName), "Sản phẩm", 230);
        form.AddColumn(nameof(Batch.ManufactureDate), "Ngày sản xuất", 115, "dd/MM/yyyy");
        form.AddColumn(nameof(Batch.ExpiryDate), "Hạn sử dụng", 115, "dd/MM/yyyy");
        form.AddColumn(nameof(Batch.Quantity), "Số lượng", 85);
        form.AddColumn(nameof(Batch.ImportPrice), "Giá nhập (đ)", 115, "N0");
        return form;
    }

    public static Form Orders()
    {
        var form = new ReportForm<Order>("Hóa đơn", "orders", "Tìm mã hóa đơn hoặc khách hàng",
            o => $"{o.OrderNumber} {o.CustomerName}");
        form.AddColumn(nameof(Order.OrderNumber), "Mã hóa đơn", 135);
        form.AddColumn(nameof(Order.OrderDate), "Ngày lập", 150, "dd/MM/yyyy HH:mm");
        form.AddColumn(nameof(Order.CustomerName), "Khách hàng", 165);
        form.AddColumn(nameof(Order.TotalAmount), "Tổng (đ)", 90, "N0");
        form.AddColumn(nameof(Order.Discount), "Giảm (đ)", 85, "N0");
        form.AddColumn(nameof(Order.FinalAmount), "Thành tiền (đ)", 115, "N0");
        form.AddColumn(nameof(Order.PaymentMethod), "Thanh toán", 125);
        form.AddColumn(nameof(Order.Status), "Trạng thái", 130);
        return form;
    }
}

internal sealed class ReportForm<T> : Form
{
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false,
        AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
    };
    private readonly TextBox search = new() { Width = 320 };
    private readonly Button reload = new() { Text = "Tải lại", AutoSize = true };
    private readonly Label count = new() { AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly Func<T, string> searchText;
    private readonly string endpoint;
    private List<T> rows = [];

    public ReportForm(string title, string endpoint, string hint, Func<T, string> searchText)
    {
        this.endpoint = endpoint;
        this.searchText = searchText;
        Text = $"Snack & Drink 24h – {title} – {SessionManager.CurrentRole}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1130, 590);
        MinimumSize = new Size(620, 350);
        Padding = new Padding(14);
        search.PlaceholderText = hint;
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 0, 0, 10) };
        toolbar.Controls.AddRange([search, reload, count]);
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        Controls.Add(grid);
        Controls.Add(toolbar);
        search.TextChanged += (_, _) => Filter();
        reload.Click += async (_, _) => await LoadRowsAsync();
        Shown += async (_, _) => await LoadRowsAsync();
    }

    public void AddColumn(string property, string title, int width, string format = "")
    {
        var column = new DataGridViewTextBoxColumn
        {
            DataPropertyName = property, HeaderText = title, MinimumWidth = width, FillWeight = width,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        column.DefaultCellStyle.Format = format;
        column.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
        if (format == "N0")
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        grid.Columns.Add(column);
    }

    private async Task LoadRowsAsync()
    {
        reload.Enabled = false;
        try
        {
            rows = await ApiClientService.Client.GetFromJsonAsync<List<T>>(endpoint) ?? [];
            if (!IsDisposed)
                Filter();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            if (!IsDisposed)
                MessageBox.Show(this, $"Không tải được dữ liệu. {ex.Message}");
        }
        finally
        {
            if (!IsDisposed)
                reload.Enabled = true;
        }
    }

    private void Filter()
    {
        var keyword = search.Text.Trim();
        var visible = rows.Where(row => searchText(row).Contains(keyword, StringComparison.CurrentCultureIgnoreCase)).ToList();
        grid.DataSource = visible;
        count.Text = $"{visible.Count} / {rows.Count} dòng";
    }
}
