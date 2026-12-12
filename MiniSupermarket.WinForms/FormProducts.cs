using System.Globalization;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public class FormProducts : Form
{
    private record ProductRow(int ProductId, string Barcode, string ProductName,
        decimal Price, int StockQuantity, int CategoryId, string CategoryName);

    private readonly ComboBox groups = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 250 };
    private readonly Label count = new() { AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AutoGenerateColumns = false,
        RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
    };
    private List<ProductRow> products = [];

    public FormProducts()
    {
        Text = $"Snack & Drink 24h – Sản phẩm – {SessionManager.CurrentRole}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1120, 600);
        MinimumSize = new Size(770, 400);
        Padding = new Padding(14);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 0, 0, 10) };
        var reload = new Button { Text = "Tải lại", AutoSize = true };
        toolbar.Controls.AddRange([groups, reload, count]);
        Controls.Add(grid);
        Controls.Add(toolbar);

        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        AddColumn(nameof(ProductRow.ProductId), "Mã SP", 65);
        AddColumn(nameof(ProductRow.Barcode), "Mã vạch", 130);
        AddColumn(nameof(ProductRow.ProductName), "Tên sản phẩm", 250);
        AddColumn(nameof(ProductRow.CategoryId), "Mã nhóm", 80);
        AddColumn(nameof(ProductRow.CategoryName), "Nhóm hàng", 200);
        var price = AddColumn(nameof(ProductRow.Price), "Giá bán (đ)", 110);
        price.DefaultCellStyle.Format = "N0";
        price.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
        price.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        AddColumn(nameof(ProductRow.StockQuantity), "Tồn kho", 80);
        groups.SelectedIndexChanged += (_, _) => FilterProducts();
        Shown += (_, _) => reload.PerformClick();
        reload.Click += async (_, _) =>
        {
            reload.Enabled = false;
            try
            {
                products = await ApiClientService.Client.GetFromJsonAsync<List<ProductRow>>("products") ?? [];
                var options = products.DistinctBy(p => p.CategoryId)
                    .Select(p => new CategoryDto { CategoryId = p.CategoryId, CategoryName = p.CategoryName }).ToList();
                options.Insert(0, new CategoryDto { CategoryName = "Tất cả nhóm hàng" });
                groups.DisplayMember = nameof(CategoryDto.CategoryName);
                groups.DataSource = options;
                groups.SelectedIndex = 0;
                FilterProducts();
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
            {
                MessageBox.Show(this, $"Không tải được sản phẩm. {ex.Message}");
            }
            finally
            {
                reload.Enabled = true;
            }
        };
    }

    private DataGridViewTextBoxColumn AddColumn(string property, string title, int width)
    {
        var column = new DataGridViewTextBoxColumn
        {
            DataPropertyName = property, HeaderText = title, MinimumWidth = width, FillWeight = width
        };
        grid.Columns.Add(column);
        return column;
    }

    private void FilterProducts()
    {
        var rows = groups.SelectedItem is CategoryDto { CategoryId: > 0 } group
            ? products.Where(p => p.CategoryId == group.CategoryId).ToList()
            : products;
        grid.DataSource = rows;
        count.Text = $"{rows.Count} / {products.Count} sản phẩm";
    }
}
