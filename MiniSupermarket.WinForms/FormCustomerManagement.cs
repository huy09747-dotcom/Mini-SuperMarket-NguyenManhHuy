using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public partial class FormCustomerManagement : WorkspaceForm
{
    private bool CanManageMembership => SessionManager.CurrentRole == "Admin";
    private CustomerDto? selectedCustomer;

    public FormCustomerManagement()
    {
        InitializeComponent();
        cboMembershipRank.SelectedIndex = 0;
        Ui.Style(btnAdd, Ui.Primary);
        Ui.Style(btnDelete, Ui.Red);
        Ui.Style(btnLoad);
        Ui.Style(btnSearch);
        Ui.Style(btnUpdate);
        Ui.StyleGrid(dgvCustomers);
    }

    private async void FormCustomerManagement_Load(object? sender, EventArgs e)
    {
        Text = $"Snack & Drink 24h – Quản lý khách hàng – Quyền hiện tại: {SessionManager.CurrentRole}";
        txtRewardPoints.ReadOnly = !CanManageMembership;
        cboMembershipRank.Enabled = CanManageMembership;
        btnDelete.Enabled = CanManageMembership;
        btnDelete.Visible = btnDelete.Enabled;
        await RunAsync(() => LoadCustomersAsync());
    }

    private async void btnLoad_Click(object? sender, EventArgs e)
    {
        await RunAsync(async () =>
        {
            txtKeyword.Clear();
            await LoadCustomersAsync();
        });
    }

    private async void btnSearch_Click(object? sender, EventArgs e)
    {
        await RunAsync(() => LoadCustomersAsync(txtKeyword.Text.Trim()));
    }

    private async Task LoadCustomersAsync(string keyword = "")
    {
        string url = string.IsNullOrEmpty(keyword)
            ? "customers"
            : $"customers/search?keyword={Uri.EscapeDataString(keyword)}";
        dgvCustomers.DataSource = await ApiClientService.Client.GetFromJsonAsync<List<CustomerDto>>(url);
        dgvCustomers.ClearSelection();
        selectedCustomer = null;
        txtCustomerId.Clear();
        txtCustomerName.Clear();
        txtPhoneNumber.Clear();
        txtAddress.Clear();
        txtRewardPoints.Text = "0";
        cboMembershipRank.SelectedIndex = 0;
    }

    private void dgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvCustomers.Rows[e.RowIndex].DataBoundItem is not CustomerDto customer)
        {
            return;
        }

        selectedCustomer = customer;
        txtCustomerId.Text = customer.CustomerId.ToString();
        txtCustomerName.Text = customer.CustomerName;
        txtPhoneNumber.Text = customer.PhoneNumber;
        txtAddress.Text = customer.Address ?? string.Empty;
        txtRewardPoints.Text = customer.RewardPoints.ToString();
        cboMembershipRank.SelectedItem = customer.MembershipRank;
        if (cboMembershipRank.SelectedIndex < 0)
        {
            cboMembershipRank.SelectedIndex = 0;
        }
    }

    private async void btnAdd_Click(object? sender, EventArgs e)
    {
        await RunAsync(() => SaveCustomerAsync());
    }

    private async void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtCustomerId.Text, out int id))
        {
            MessageBox.Show(this, "Chọn khách hàng cần sửa.");
            return;
        }

        await RunAsync(() => SaveCustomerAsync(id));
    }

    private async Task SaveCustomerAsync(int? id = null)
    {
        if (string.IsNullOrWhiteSpace(txtCustomerName.Text) || string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
        {
            MessageBox.Show(this, "Nhập họ tên và số điện thoại.");
            return;
        }

        int points = 0;
        if (!string.IsNullOrWhiteSpace(txtRewardPoints.Text)
            && (!int.TryParse(txtRewardPoints.Text, out points) || points < 0))
        {
            MessageBox.Show(this, "Điểm tích lũy phải là số nguyên không âm.");
            return;
        }

        var customer = new
        {
            CustomerName = txtCustomerName.Text.Trim(),
            PhoneNumber = txtPhoneNumber.Text.Trim(),
            Address = txtAddress.Text.Trim(),
            RewardPoints = CanManageMembership && (!id.HasValue || selectedCustomer?.RewardPoints != points)
                ? (int?)points : null,
            MembershipRank = CanManageMembership && (!id.HasValue || selectedCustomer?.MembershipRank != cboMembershipRank.Text)
                ? cboMembershipRank.Text : null
        };
        using var response = id.HasValue
            ? await ApiClientService.Client.PutAsJsonAsync($"customers/{id}", customer)
            : await ApiClientService.Client.PostAsJsonAsync("customers", customer);
        await FinishMutationAsync(response, id.HasValue ? "Đã cập nhật khách hàng." : "Đã thêm khách hàng.");
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (SessionManager.CurrentRole != "Admin")
            return;

        if (!int.TryParse(txtCustomerId.Text, out int id))
        {
            MessageBox.Show(this, "Chọn khách hàng cần xóa.");
            return;
        }

        await RunAsync(async () =>
        {
            if (MessageBox.Show(this, $"Xóa khách hàng mã {id}?", "Xác nhận", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            using var response = await ApiClientService.Client.DeleteAsync($"customers/{id}");
            await FinishMutationAsync(response, "Đã xóa khách hàng.");
        });
    }

    private async Task FinishMutationAsync(HttpResponseMessage response, string successMessage)
    {
        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            MessageBox.Show(this, "Số điện thoại này đã tồn tại trong hệ thống.", "Trùng số điện thoại");
            return;
        }

        await RecordEditor.CheckResponse(response);
        txtKeyword.Clear();
        MessageBox.Show(this, successMessage);
        await LoadCustomersAsync();
    }

}

public class CustomerDto
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Address { get; set; }
    public int RewardPoints { get; set; }
    public string MembershipRank { get; set; } = "Chuẩn";
}
