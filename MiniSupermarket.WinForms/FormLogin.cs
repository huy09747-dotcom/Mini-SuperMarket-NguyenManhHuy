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
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        var layout = new TableLayoutPanel { AutoSize = true, Padding = new Padding(18), ColumnCount = 2, RowCount = 3 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210));
        layout.Controls.Add(new Label { Text = "Tài khoản", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        layout.Controls.Add(txtUser, 1, 0);
        layout.Controls.Add(new Label { Text = "Mật khẩu", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        layout.Controls.Add(txtPass, 1, 1);
        layout.Controls.Add(btnLogin, 1, 2);
        Controls.Add(layout);
        AcceptButton = btnLogin;
        btnLogin.Click += Login_Click;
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
                MessageBox.Show(this, "Sai tài khoản hoặc mật khẩu.");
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
