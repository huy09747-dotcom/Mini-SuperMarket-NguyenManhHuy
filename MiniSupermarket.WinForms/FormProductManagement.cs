namespace MiniSupermarket.WinForms;

internal record ProductRow(int ProductId, string Barcode, string ProductName, decimal Price,
    int StockQuantity, int CategoryId, string CategoryName, int? BrandId, string? BrandName);

internal sealed class FormProductManagement : ReportForm<ProductRow>
{
    private readonly ComboBox groups = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 210 };

    public FormProductManagement() : base("Sản phẩm", "products", "Tìm tên, mã vạch hoặc thương hiệu",
        p => $"{p.ProductName} {p.Barcode} {p.BrandName}", p => p.ProductId, ConfigureEditor)
    {
        AddFilter(groups);
        groups.DisplayMember = nameof(CategoryDto.CategoryName);
        groups.SelectedIndexChanged += (_, _) => Filter();
        AddColumn(nameof(ProductRow.ProductId), "Mã SP", 65);
        AddColumn(nameof(ProductRow.Barcode), "Mã vạch", 88);
        AddColumn(nameof(ProductRow.ProductName), "Tên sản phẩm", 210);
        AddColumn(nameof(ProductRow.CategoryId), "Mã nhóm", 75);
        AddColumn(nameof(ProductRow.CategoryName), "Nhóm hàng", 165);
        AddColumn(nameof(ProductRow.BrandName), "Thương hiệu", 135);
        AddColumn(nameof(ProductRow.Price), "Giá bán (đ)", 105, "N0");
        Grid.CellFormatting += (_, e) =>
        {
            if (Grid.Columns[e.ColumnIndex].DataPropertyName != nameof(ProductRow.Price) || e.Value is not decimal price || price != 0) return;
            e.Value = "Chờ giá";
            e.CellStyle!.ForeColor = Ui.Red;
            e.FormattingApplied = true;
        };
        AddColumn(nameof(ProductRow.StockQuantity), "Tồn kho", 80);
    }

    private static async Task ConfigureEditor(RecordEditor editor, ProductRow? p)
    {
        editor.Input("barcode", "Mã vạch (3 chữ số, ví dụ 016)", p?.Barcode, 50);
        editor.Input("productName", "Tên sản phẩm", p?.ProductName, 150);
        await editor.Lookup("category", "Nhóm hàng", "categories", p?.CategoryId);
        await editor.Lookup("brand", "Thương hiệu", "brands", p?.BrandId, "Chưa có thương hiệu");
        if (SessionManager.CurrentRole == "Admin")
            editor.Number("price", "Giá bán (đ)", p?.Price ?? 0);
        else
            editor.Display("price", "Giá bán do Admin đặt", p is { Price: > 0 } ? Ui.Money(p.Price) : "Chờ Admin đặt giá");
        editor.Display("stockQuantity", "Tồn kho · Nhập hàng ở mục Lô hàng", (p?.StockQuantity ?? 0).ToString());
    }

    protected override void OnReload(List<ProductRow> data)
    {
        var options = data.DistinctBy(p => p.CategoryId)
            .Select(p => new CategoryDto { CategoryId = p.CategoryId, CategoryName = p.CategoryName }).ToList();
        options.Insert(0, new CategoryDto { CategoryName = "Tất cả nhóm hàng" });
        groups.DataSource = options;
        groups.SelectedIndex = 0;
    }

    protected override bool Matches(ProductRow row) =>
        groups.SelectedItem is not CategoryDto { CategoryId: > 0 } group || row.CategoryId == group.CategoryId;
}
