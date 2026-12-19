using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public partial class FormCategoryManagement : WorkspaceForm
{
    public FormCategoryManagement()
    {
        InitializeComponent();
        Ui.StyleGrid(dgvCategories);
        Ui.Style(btnLoad);
        Ui.Style(btnSearch);
        Ui.Style(btnAdd, Ui.Primary);
        Ui.Style(btnUpdate);
        Ui.Style(btnDelete, Ui.Red);
        btnDelete.Visible = btnDelete.Enabled = SessionManager.CurrentRole == "Admin";
    }

    private async void FormCategoryManagement_Load(object sender, EventArgs e) =>
        await RunAsync(() => ReloadAsync());

    private async void btnLoad_Click(object sender, EventArgs e) => await RunAsync(() => ReloadAsync());

    private async void btnSearch_Click(object sender, EventArgs e) =>
        await RunAsync(() => ReloadAsync(txtKeyword.Text.Trim()));

    private async Task ReloadAsync(string keyword = "")
    {
        var url = keyword == "" ? "categories" : $"categories/search?keyword={Uri.EscapeDataString(keyword)}";
        dgvCategories.DataSource = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>(url);
        dgvCategories.ClearSelection();
        txtKeyword.Text = keyword;
        txtId.Clear();
        txtCategoryName.Clear();
        txtDescription.Clear();
    }

    private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvCategories.Rows[e.RowIndex].DataBoundItem is not CategoryDto category) return;
        txtId.Text = category.CategoryId.ToString();
        txtCategoryName.Text = category.CategoryName;
        txtDescription.Text = category.Description;
    }

    private async void btnAdd_Click(object sender, EventArgs e) => await RunAsync(() => SaveAsync(false));
    private async void btnUpdate_Click(object sender, EventArgs e) => await RunAsync(() => SaveAsync(true));

    private async Task SaveAsync(bool update)
    {
        if (update && txtId.Text == "") throw new InvalidDataException("Chọn danh mục cần sửa.");
        var data = new { CategoryName = txtCategoryName.Text.Trim(), Description = txtDescription.Text.Trim() };
        using var response = update
            ? await ApiClientService.Client.PutAsJsonAsync($"categories/{txtId.Text}", data)
            : await ApiClientService.Client.PostAsJsonAsync("categories", data);
        await RecordEditor.CheckResponse(response);
        await ReloadAsync();
    }

    private async void btnDelete_Click(object sender, EventArgs e)
    {
        if (SessionManager.CurrentRole != "Admin") return;
        if (txtId.Text == "")
        {
            MessageBox.Show(this, "Chọn danh mục cần xóa.");
            return;
        }
        if (MessageBox.Show(this, $"Xóa danh mục {txtCategoryName.Text}?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        await RunAsync(async () =>
        {
            using var response = await ApiClientService.Client.DeleteAsync($"categories/{txtId.Text}");
            await RecordEditor.CheckResponse(response);
            await ReloadAsync();
        });
    }
}

public class CategoryDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
}
