namespace MiniSupermarket.WinForms;

public class FormLogin : Form
{
    private readonly TextBox txtUser = new() { Dock = DockStyle.Fill };
    private readonly TextBox txtPass = new() { Dock = DockStyle.Fill, UseSystemPasswordChar = true };
    private readonly Button btnLogin = new() { Text = "Đăng nhập hệ thống", AutoSize = true };

    public FormLogin()
    {
        Text = "Snack & Drink 24h – Đăng nhập";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Ui.Canvas;
        ForeColor = Ui.Ink;
        ClientSize = new Size(420, 424);
        var logo = Ui.Label("Snack & Drink 24h", 19, true, Ui.Gold);
        logo.BackColor = Ui.Sidebar;
        logo.Dock = DockStyle.Top;
        logo.Height = 86;
        logo.Padding = new Padding(32, 0, 0, 0);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(30, 16, 30, 22) };
        void Add(Control control, int height)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
            layout.Controls.Add(control, 0, layout.RowCount++);
        }
        txtPass.MaxLength = 128;
        txtUser.MaxLength = 32;
        txtUser.Font = txtPass.Font = new Font("Segoe UI", 12);
        txtUser.PlaceholderText = "Tên đăng nhập";
        txtPass.PlaceholderText = "Mật khẩu";
        Ui.Style(btnLogin, Ui.Primary);
        btnLogin.Dock = DockStyle.Fill;
        btnLogin.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        Add(Ui.Label("Đăng nhập ca làm việc", 14, true), 50);
        Add(Ui.Label("Tài khoản"), 34);
        Add(txtUser, 44);
        Add(Ui.Label("Mật khẩu"), 34);
        Add(txtPass, 57);
        Add(btnLogin, 52);
        Controls.AddRange([layout, logo]);
        AcceptButton = btnLogin;
        btnLogin.Click += Login_Click;
        FormClosing += (_, e) => e.Cancel = !btnLogin.Enabled && DialogResult != DialogResult.OK;
    }

    private async void Login_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUser.Text) || txtPass.Text.Length == 0)
        {
            MessageBox.Show(this, "Nhập đầy đủ tài khoản và mật khẩu.");
            return;
        }

        btnLogin.Enabled = false;
        try
        {
            if (await ApiClientService.LoginAsync(txtUser.Text.Trim(), txtPass.Text))
                DialogResult = DialogResult.OK;
            else
                MessageBox.Show(this, "Sai thông tin đăng nhập hoặc tài khoản đã bị khóa.");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidDataException or System.Text.Json.JsonException)
        {
            MessageBox.Show(this, $"Đăng nhập thất bại. {ex.Message}");
        }
        finally
        {
            btnLogin.Enabled = true;
        }
    }
}
