using System.Globalization;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal sealed record PosProduct(int ProductId, string Barcode, string ProductName, decimal Price, int StockQuantity)
{
    public bool Available => Price > 0 && StockQuantity > 0;
    public string Status => Price <= 0 ? "Chờ giá" : StockQuantity == 0 ? "Hết hàng còn hạn" : "Có thể bán";
}

internal sealed class FormPosCatalog : PosListForm<PosProduct>
{
    private sealed record ProductSnapshot(List<PosProduct> Data);

    private static async Task<List<PosProduct>?> LoadCatalogAsync()
    {
        var snapshot = await ApiClientService.Client.GetFromJsonAsync<ProductSnapshot>(
            "ado-products/disconnected-cache?forPos=true");
        return snapshot?.Data;
    }

    public FormPosCatalog(Action<string> select) : base(LoadCatalogAsync, "Tìm tên sản phẩm hoặc mã vạch")
    {
        Column(Grid, nameof(PosProduct.Barcode), "Mã vạch", 90);
        Column(Grid, nameof(PosProduct.ProductName), "Sản phẩm", 300);
        Column(Grid, nameof(PosProduct.Price), "Giá bán (đ)", 110, "N0");
        Column(Grid, nameof(PosProduct.StockQuantity), "Có thể bán (SL)", 130);
        Column(Grid, nameof(PosProduct.Status), "Trạng thái", 145);
        Grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || Grid.Rows[e.RowIndex].DataBoundItem is not PosProduct { Available: false }) return;
            e.CellStyle!.ForeColor = Ui.Red;
            e.CellStyle.SelectionForeColor = Ui.Red;
        };

        var add = Ui.Button("Thêm vào giỏ", Ui.Primary);
        add.Name = "btnAddToCart";
        add.Enabled = false;
        Toolbar.Controls.Add(add);
        Grid.CurrentCellChanged += (_, _) => add.Enabled = Selected is { Available: true };
        Grid.DataBindingComplete += (_, _) => add.Enabled = Selected is { Available: true };
        add.Click += (_, _) => Choose();
        Grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Choose(); };
        Grid.KeyDown += HandleEnter;
        Search.KeyDown += HandleEnter;
        void HandleEnter(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            Choose();
        }
        void Choose()
        {
            if (!Busy && Selected is { Available: true } row) select(row.Barcode);
        }
    }

    protected override bool Matches(PosProduct item, string keyword) =>
        MatchesName(item.ProductName, keyword) || item.Barcode.Contains(keyword);
}

// Các tab tra cứu của POS chỉ đọc dữ liệu. Quyền quản lý kho và hóa đơn vẫn tách riêng.
internal abstract class PosListForm<T> : WorkspaceForm where T : class
{
    protected readonly DataGridView Grid = Ui.Grid();
    protected readonly TextBox Search = new() { Name = "txtPosSearch", Width = 330 };
    protected readonly FlowLayoutPanel Toolbar = new() { Dock = DockStyle.Top, Height = 50 };
    private readonly Label count = new() { AutoSize = true, Anchor = AnchorStyles.Left, ForeColor = Ui.Muted };
    private List<T> rows = [];
    protected T? Selected => Grid.CurrentRow?.DataBoundItem as T;

    protected PosListForm(string path, string hint)
        : this(() => ApiClientService.Client.GetFromJsonAsync<List<T>>(path), hint) { }

    protected PosListForm(Func<Task<List<T>?>> fetch, string hint)
    {
        Padding = new Padding(17, 4, 17, 16);
        Grid.Name = "gridLookup";
        Ui.StyleGrid(Grid);
        Search.PlaceholderText = hint;
        var reload = Ui.Button("Tải lại");
        Toolbar.Controls.AddRange([new Label { Text = "Tìm kiếm", AutoSize = true, Anchor = AnchorStyles.Left },
            Search, reload, count]);
        Controls.AddRange([Grid, Toolbar]);
        Shown += async (_, _) => { await RunAsync(LoadData); Search.Focus(); };
        reload.Click += async (_, _) => await RunAsync(LoadData);
        Search.TextChanged += (_, _) => Filter();

        async Task LoadData()
        {
            rows = await fetch() ?? [];
            Filter();
        }
    }

    protected abstract bool Matches(T item, string keyword);

    protected static bool MatchesName(string name, string keyword) =>
        CultureInfo.InvariantCulture.CompareInfo.IndexOf(name, keyword,
            CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

    private void Filter()
    {
        var keyword = Search.Text.Trim();
        var visible = rows.Where(row => Matches(row, keyword)).ToList();
        Grid.DataSource = visible;
        count.Text = visible.Count == 0 ? "Không có kết quả" : $"{visible.Count} / {rows.Count} dòng";
    }

    protected static void Column(DataGridView grid, string field, string title, int width, string format = "")
    {
        var column = new DataGridViewTextBoxColumn
        {
            DataPropertyName = field, HeaderText = title, FillWeight = width, MinimumWidth = width,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        column.DefaultCellStyle.Format = format;
        if (format == "N0")
        {
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            column.DefaultCellStyle.Padding = new Padding(4, 5, 12, 5);
        }
        if (field is nameof(PosProduct.StockQuantity) or nameof(PosLine.Quantity))
        {
            column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        grid.Columns.Add(column);
    }
}
