using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal sealed class FormUserManagement : WorkspaceForm
{
    private record Employee(string Username, string FullName, string Role, bool IsActive)
    {
        public string Status => IsActive ? "Hoạt động" : "Đã khóa";
    }

    private readonly DataGridView grid = Ui.Grid();
    private readonly TextBox username = new() { MaxLength = 32, PlaceholderText = "Tên đăng nhập" };
    private readonly TextBox fullName = new() { MaxLength = 100, PlaceholderText = "Họ tên nhân viên" };
    private readonly TextBox password = new() { UseSystemPasswordChar = true, MaxLength = 128, PlaceholderText = "Tối thiểu 6 ký tự" };
    private readonly ComboBox role = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button toggle = Ui.Button("Khóa tài khoản", Ui.Red);
    private readonly Button reset = Ui.Button("Đặt lại mật khẩu");
    private readonly Label selected = Ui.Label("Chưa chọn tài khoản", 10, true);
    private readonly Action signOut;
    private Employee? Current => grid.SelectedRows.Count == 1 ? grid.SelectedRows[0].DataBoundItem as Employee : null;

    public FormUserManagement(Action signOut)
    {
        this.signOut = signOut;
        Padding = new Padding(16);
        Ui.StyleGrid(grid);
        AddColumn(nameof(Employee.Username), "Tài khoản", 120);
        AddColumn(nameof(Employee.FullName), "Họ tên", 175);
        AddColumn(nameof(Employee.Role), "Vai trò", 110);
        AddColumn(nameof(Employee.Status), "Trạng thái", 105);
        void AddColumn(string property, string caption, int width) => grid.Columns.Add(
            new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = caption, MinimumWidth = width,
                FillWeight = width, SortMode = DataGridViewColumnSortMode.NotSortable });

        var reload = Ui.Button("Tải lại");
        var add = Ui.Button("Tạo tài khoản", Ui.Primary);
        role.Items.AddRange(["Cashier", "Warehouse", "Admin"]);
        role.SelectedIndex = 0;
        var fields = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 268, BackColor = Color.White, AutoScroll = true,
            FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(14, 0, 0, 0) };
        void Field(Control control, int height = 32)
        {
            control.Dock = DockStyle.None;
            control.AutoSize = false;
            control.Size = new Size(220, height);
            fields.Controls.Add(control);
        }
        Field(Ui.Label("Tạo tài khoản", 13, true));
        Field(Ui.Label("Tên đăng nhập", 9, false, Ui.Muted), 20);
        Field(username);
        Field(Ui.Label("Họ tên nhân viên", 9, false, Ui.Muted), 20);
        Field(fullName);
        Field(Ui.Label("Vai trò", 9, false, Ui.Muted), 20);
        Field(role);
        Field(Ui.Label("Mật khẩu mới", 10, true), 24);
        Field(password);
        Field(add, 36);
        Field(selected, 48);
        Field(reset, 36);
        Field(toggle, 36);
        Field(reload, 36);
        Controls.AddRange([grid, fields]);
        grid.SelectionChanged += (_, _) =>
        {
            var user = Current;
            selected.Text = user == null ? "Chọn dòng để quản lý" : $"Đang chọn   ·   {user.Username}";
            toggle.Enabled = user != null && user.Username != SessionManager.CurrentUsername;
            Ui.SetButtonColor(toggle, !toggle.Enabled ? Ui.Secondary : user?.IsActive == false ? Ui.Green : Ui.Red);
            toggle.Text = user?.IsActive == false ? "Mở khóa tài khoản" : "Khóa tài khoản";
            reset.Enabled = user != null;
        };
        Shown += async (_, _) => await RunAsync(ReloadAsync);
        reload.Click += async (_, _) => await RunAsync(ReloadAsync);
        add.Click += async (_, _) => await RunAsync(CreateAsync);
        toggle.Click += async (_, _) => await RunAsync(ToggleAsync);
        reset.Click += async (_, _) => await RunAsync(ResetAsync);
    }

    private async Task ReloadAsync()
    {
        grid.DataSource = await ApiClientService.Client.GetFromJsonAsync<List<Employee>>("users");
        grid.ClearSelection();
        password.Clear();
    }

    private void ValidatePassword()
    {
        if (password.Text.Length < 6 || string.IsNullOrWhiteSpace(password.Text))
            throw new InvalidDataException("Nhập mật khẩu mới dài ít nhất 6 ký tự.");
    }

    private async Task CreateAsync()
    {
        ValidatePassword();
        using var response = await ApiClientService.Client.PostAsJsonAsync("users", new
        {
            Username = username.Text.Trim(), FullName = fullName.Text.Trim(), Password = password.Text, Role = role.Text
        });
        await RecordEditor.CheckResponse(response);
        username.Clear();
        fullName.Clear();
        await ReloadAsync();
    }

    private async Task ToggleAsync()
    {
        if (Current is not { } user || user.Username == SessionManager.CurrentUsername) return;
        if (MessageBox.Show(this, $"{toggle.Text} {user.Username}?", "Xác nhận", MessageBoxButtons.YesNo)
            != DialogResult.Yes) return;
        using var response = await ApiClientService.Client.PutAsJsonAsync($"users/{user.Username}/status",
            new { IsActive = !user.IsActive });
        await RecordEditor.CheckResponse(response);
        await ReloadAsync();
    }

    private async Task ResetAsync()
    {
        if (Current is not { } user) return;
        ValidatePassword();
        var self = user.Username == SessionManager.CurrentUsername;
        var extra = self ? " Bạn sẽ cần đăng nhập lại." : "";
        if (MessageBox.Show(this, $"Đặt lại mật khẩu cho {user.Username}?{extra}", "Xác nhận",
            MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        using var response = await ApiClientService.Client.PutAsJsonAsync($"users/{user.Username}/password",
            new { Password = password.Text });
        await RecordEditor.CheckResponse(response);
        password.Clear();
        if (self) BeginInvoke(signOut);
        else MessageBox.Show(this, "Đã đặt lại mật khẩu.");
    }
}
