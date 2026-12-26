using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal sealed class FormStockOverview : WorkspaceForm
{
    private sealed record StockRow(string Barcode, string ProductName, int StockQuantity);
    private sealed record CategoryCount(string CategoryName, int Total);

    private readonly NumericUpDown threshold = new()
    {
        Name = "numStockLimit", Minimum = 0, Maximum = int.MaxValue, Value = 50,
        Width = 110, Anchor = AnchorStyles.Left, TextAlign = HorizontalAlignment.Right
    };
    private readonly DataGridView products = Ui.Grid();
    private readonly DataGridView categories = Ui.Grid();
    private readonly Label stockTitle = Ui.Label("Mặt hàng cần kiểm tra", 11, true);
    private readonly Label categoryTitle = Ui.Label("Số mặt hàng theo nhóm", 11, true);

    public FormStockOverview()
    {
        Padding = new Padding(14, 4, 14, 14);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48 };
        var reload = Ui.Button("Xem kết quả", Ui.Primary);
        reload.Name = "btnFilterStock";
        toolbar.Controls.AddRange([
            new Label { AutoSize = true, Anchor = AnchorStyles.Left, Text = "Tồn kho tối đa" },
            threshold, reload,
            new Label { AutoSize = true, Anchor = AnchorStyles.Left, ForeColor = Ui.Muted,
                Text = "Tồn kho tính cả lô hết hạn. Số mặt hàng theo nhóm luôn tính trên toàn kho." }
        ]);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        stockTitle.BackColor = Ui.Cream;
        categoryTitle.BackColor = Ui.Mint;
        stockTitle.Padding = categoryTitle.Padding = new Padding(8, 0, 0, 0);
        layout.Controls.Add(stockTitle, 0, 0);
        layout.Controls.Add(categoryTitle, 1, 0);
        layout.Controls.Add(products, 0, 1);
        layout.Controls.Add(categories, 1, 1);
        Controls.AddRange([layout, toolbar]);

        products.Name = "gridLowStock";
        categories.Name = "gridCategoryCounts";
        Ui.StyleGrid(products);
        Ui.StyleGrid(categories);
        AddColumn(products, nameof(StockRow.Barcode), "Mã vạch", 85);
        AddColumn(products, nameof(StockRow.ProductName), "Sản phẩm", 300);
        AddColumn(products, nameof(StockRow.StockQuantity), "Tồn kho", 90, true);
        AddColumn(categories, nameof(CategoryCount.CategoryName), "Nhóm hàng", 200);
        AddColumn(categories, nameof(CategoryCount.Total), "Số mặt hàng", 110, true);

        Shown += async (_, _) => await RunAsync(LoadOverviewAsync);
        reload.Click += async (_, _) => await RunAsync(LoadOverviewAsync);
        threshold.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await RunAsync(LoadOverviewAsync);
        };
    }

    private static void AddColumn(DataGridView grid, string property, string title, int weight, bool number = false)
    {
        var column = new DataGridViewTextBoxColumn
        {
            DataPropertyName = property, HeaderText = title, FillWeight = weight,
            MinimumWidth = Math.Min(weight, 130), SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (number)
        {
            column.DefaultCellStyle.Format = "N0";
            column.HeaderCell.Style.Alignment = column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        grid.Columns.Add(column);
    }

    private async Task LoadOverviewAsync()
    {
        int limit = (int)threshold.Value;
        var client = ApiClientService.Client;
        var stockTask = client.GetFromJsonAsync<List<StockRow>>($"ado-products/filter-stock?minStock={limit}");
        var countTask = client.GetFromJsonAsync<List<CategoryCount>>("ado-products/count-by-category");
        await Task.WhenAll(stockTask, countTask);
        var rows = await stockTask ?? throw new InvalidDataException("Không nhận được danh sách tồn kho.");
        var groups = await countTask ?? throw new InvalidDataException("Không nhận được số mặt hàng theo nhóm.");

        products.DataSource = rows;
        categories.DataSource = groups;
        products.ClearSelection();
        categories.ClearSelection();
        stockTitle.Text = $"Tồn kho ≤ {limit}   ·   {rows.Count} mặt hàng";
        categoryTitle.Text = $"Toàn kho   ·   {groups.Sum(g => g.Total)} mặt hàng";
    }
}
