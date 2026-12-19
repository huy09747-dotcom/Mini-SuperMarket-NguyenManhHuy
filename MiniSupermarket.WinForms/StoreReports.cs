using System.Globalization;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal static class StoreReports
{
    private record Brand(int BrandId, string BrandName, string? Description, int ProductCount);
    private record Batch(int BatchId, int ProductId, string BatchCode, string ProductName, DateOnly ManufactureDate,
        DateOnly ExpiryDate, int Quantity, decimal ImportPrice, string RowVersion)
    {
        public string Status => ExpiryDate < DateOnly.FromDateTime(DateTime.Today) ? "Hết hạn"
            : ManufactureDate > DateOnly.FromDateTime(DateTime.Today) ? "Chưa sản xuất"
            : Quantity == 0 ? "Hết hàng" : "Còn hạn";
    }
    private record Order(int OrderId, int? CustomerId, string OrderNumber, DateTime OrderDate, string CustomerName, decimal TotalAmount,
        decimal Discount, decimal FinalAmount, string PaymentMethod, string Status);

    public static WorkspaceForm Brands()
    {
        var form = new ReportForm<Brand>("Thương hiệu", "brands", "Tìm tên thương hiệu hoặc mô tả",
            b => $"{b.BrandName} {b.Description}", b => b.BrandId, (editor, b) =>
            {
                editor.Input("brandName", "Thương hiệu", b?.BrandName, 100);
                editor.Input("description", "Mô tả", b?.Description, 255, false);
                return Task.CompletedTask;
            });
        form.AddColumn(nameof(Brand.BrandId), "Mã", 60);
        form.AddColumn(nameof(Brand.BrandName), "Thương hiệu", 180);
        form.AddColumn(nameof(Brand.Description), "Mô tả", 300);
        form.AddColumn(nameof(Brand.ProductCount), "Số sản phẩm", 110);
        return form;
    }

    public static WorkspaceForm Batches()
    {
        var form = new ReportForm<Batch>("Lô hàng", "productbatches", "Tìm mã lô hoặc tên sản phẩm",
            b => $"{b.BatchCode} {b.ProductName}", b => b.BatchId, async (editor, b) =>
            {
                if (b != null) editor.Hidden("rowVersion", b.RowVersion);
                editor.Input("batchCode", "Mã lô", b?.BatchCode, 40);
                await editor.Lookup("product", "Sản phẩm", "products", b?.ProductId);
                editor.Date("manufactureDate", "Ngày sản xuất", b?.ManufactureDate.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today);
                editor.Date("expiryDate", "Hạn sử dụng", b?.ExpiryDate.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today.AddMonths(1));
                editor.Number("quantity", "Số lượng", b?.Quantity ?? 0, true);
                editor.Number("importPrice", "Giá nhập (đ)", b?.ImportPrice ?? 0);
            });
        form.AddColumn(nameof(Batch.BatchCode), "Mã lô", 150);
        form.AddColumn(nameof(Batch.ProductName), "Sản phẩm", 230);
        form.AddColumn(nameof(Batch.ManufactureDate), "Ngày sản xuất", 115, "dd/MM/yyyy");
        form.AddColumn(nameof(Batch.ExpiryDate), "Hạn sử dụng", 115, "dd/MM/yyyy");
        form.AddColumn(nameof(Batch.Status), "Trạng thái", 100);
        form.Grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || form.Grid.Rows[e.RowIndex].DataBoundItem is not Batch batch ||
                batch.ExpiryDate >= DateOnly.FromDateTime(DateTime.Today)) return;
            e.CellStyle!.ForeColor = Ui.Red;
            e.CellStyle.BackColor = Color.FromArgb(255, 232, 232);
            e.CellStyle.SelectionBackColor = Ui.Red;
            e.CellStyle.SelectionForeColor = Color.White;
        };
        form.AddColumn(nameof(Batch.Quantity), "Số lượng", 85);
        form.AddColumn(nameof(Batch.ImportPrice), "Giá nhập (đ)", 115, "N0");
        return form;
    }

    public static WorkspaceForm Orders()
    {
        var form = new ReportForm<Order>("Hóa đơn", "orders", "Tìm mã hóa đơn hoặc khách hàng",
            o => $"{o.OrderId} {o.OrderNumber} {o.CustomerName} {o.PaymentMethod} {o.Status}", o => o.OrderId, async (editor, o) =>
            {
                editor.Input("orderNumber", "Mã hóa đơn", o?.OrderNumber, 40);
                await editor.Lookup("customer", "Khách hàng", "customers", o?.CustomerId, "Khách lẻ");
                editor.Date("orderDate", "Ngày lập", o?.OrderDate ?? DateTime.Now, true);
                editor.Number("totalAmount", "Tổng tiền (đ)", o?.TotalAmount ?? 0);
                editor.Number("discount", "Giảm giá (đ)", o?.Discount ?? 0);
                editor.Choice("paymentMethod", "Thanh toán", o?.PaymentMethod ?? "Tiền mặt", "Tiền mặt", "Chuyển khoản", "Ví điện tử");
                editor.Choice("status", "Trạng thái", o?.Status ?? "Đã thanh toán", "Đã thanh toán", "Đã hủy");
            });
        form.AddColumn(nameof(Order.OrderNumber), "Mã hóa đơn", 180);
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

internal class ReportForm<T> : WorkspaceForm where T : class
{
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false,
        AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        MultiSelect = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
    };
    internal DataGridView Grid => grid;
    private readonly TextBox search = new() { Width = 320 };
    private readonly Button reload = new() { Text = "Tải lại", AutoSize = true };
    private readonly Label count = new() { AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly Func<T, string> searchText;
    private readonly string endpoint;
    private List<T> rows = [];
    private readonly FlowLayoutPanel toolbar = new() { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 0, 0, 10) };
    private readonly Button add = new() { Text = "Thêm", AutoSize = true };
    private readonly Button update = new() { Text = "Sửa", AutoSize = true };
    private readonly Button delete = new() { Text = "Xóa", AutoSize = true };
    private readonly Func<T, int> key;
    private readonly Func<RecordEditor, T?, Task> configure;
    private readonly string title;

    public ReportForm(string title, string endpoint, string hint, Func<T, string> searchText,
        Func<T, int> key, Func<RecordEditor, T?, Task> configure)
    {
        this.key = key;
        this.configure = configure;
        this.title = title;
        this.endpoint = endpoint;
        this.searchText = searchText;
        Text = $"Snack & Drink 24h – {title} – {SessionManager.CurrentRole}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1130, 590);
        MinimumSize = new Size(620, 350);
        Padding = new Padding(14);
        search.PlaceholderText = hint;
        toolbar.Controls.AddRange([search, reload, add, update, delete, count]);
        Ui.StyleGrid(grid);
        Ui.Style(reload);
        Ui.Style(add, Ui.Teal);
        Ui.Style(update);
        Ui.Style(delete, Ui.Red);
        update.Enabled = add.Enabled = CanEdit;
        delete.Visible = delete.Enabled = SessionManager.CurrentRole == "Admin";
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        Controls.Add(grid);
        Controls.Add(toolbar);
        search.TextChanged += (_, _) => Filter();
        reload.Click += async (_, _) => await RunAsync(LoadRowsAsync);
        Shown += async (_, _) => await RunAsync(LoadRowsAsync);
        add.Click += async (_, _) => await RunAsync(() => EditAsync(null));
        update.Click += async (_, _) => await WithSelection(EditAsync);
        delete.Click += async (_, _) => await WithSelection(DeleteAsync);
        grid.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0) await WithSelection(EditAsync);
        };
    }

    private bool CanEdit => SessionManager.CurrentRole == "Admin" ||
        (SessionManager.CurrentRole == "Warehouse" && endpoint is "brands" or "products" or "productbatches");

    private async Task WithSelection(Func<T, Task> action)
    {
        if (!CanEdit) return;
        if (grid.SelectedRows.Count == 1 && grid.SelectedRows[0].DataBoundItem is T row)
            await RunAsync(() => action(row));
        else
            MessageBox.Show(this, "Hãy chọn một dòng trước.");
    }

    private async Task EditAsync(T? row)
    {
        var editor = new RecordEditor((row == null ? "Thêm · " : "Sửa · ") + title);
        try
        {
            await configure(editor, row);
        }
        catch
        {
            editor.Dispose();
            throw;
        }
        toolbar.Enabled = grid.Enabled = false;
        Controls.Add(editor);
        Controls.SetChildIndex(editor, 1);
        void CloseEditor()
        {
            editor.Dispose();
            toolbar.Enabled = grid.Enabled = true;
        }
        editor.Cancel.Click += (_, _) => CloseEditor();
        editor.Save.Click += async (_, _) => await RunAsync(async () =>
        {
            await editor.SaveAsync(endpoint, row == null ? null : key(row));
            CloseEditor();
            await LoadRowsAsync();
        });
    }

    private async Task DeleteAsync(T row)
    {
        if (SessionManager.CurrentRole != "Admin") return;
        var warning = endpoint == "products" ? " Các lô hàng của sản phẩm cũng sẽ bị xóa." : "";
        if (MessageBox.Show(this, $"Xóa {searchText(row)}?{warning}", title, MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        using var response = await ApiClientService.Client.DeleteAsync($"{endpoint}/{key(row)}");
        await RecordEditor.CheckResponse(response);
        await LoadRowsAsync();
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
        rows = await ApiClientService.Client.GetFromJsonAsync<List<T>>(endpoint) ?? [];
        search.Clear();
        OnReload(rows);
        Filter();
    }

    protected virtual void OnReload(List<T> data) { }
    protected virtual bool Matches(T row) => true;
    protected void AddFilter(Control control)
    {
        toolbar.Controls.Add(control);
        toolbar.Controls.SetChildIndex(control, 0);
    }

    protected void Filter()
    {
        var keyword = search.Text.Trim();
        var visible = rows.Where(row => Matches(row) && searchText(row).Contains(keyword, StringComparison.CurrentCultureIgnoreCase)).ToList();
        grid.DataSource = visible;
        grid.ClearSelection();
        count.Text = $"{visible.Count} / {rows.Count} dòng";
    }
}
