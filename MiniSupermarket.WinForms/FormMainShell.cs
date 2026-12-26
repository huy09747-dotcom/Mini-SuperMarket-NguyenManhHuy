namespace MiniSupermarket.WinForms;

internal sealed class FormMainShell : Form
{
    private enum Screen { POS, Catalog, Receipts, Categories, Products, Customers, Reports, Users, Brands, Batches, Stock, Orders }

    private readonly Panel panelSidebar = new() { Name = "panelSidebar", Dock = DockStyle.Left, Width = 230, BackColor = Ui.Sidebar };
    private readonly Panel panelMainContent = new() { Name = "panelMainContent", Dock = DockStyle.Fill };
    private readonly FlowLayoutPanel tabs = new() { Dock = DockStyle.Top, Height = 53, Padding = new Padding(14, 7, 0, 0) };
    private readonly Label lblTitle = Ui.Label("", 15, true);
    private readonly Dictionary<Screen, Button> buttons = [];
    private readonly SaleDraft sale = new();
    private bool signingOut;
    private bool signedOut;
    private WorkspaceForm? activeForm;
    private Screen? current;

    public FormMainShell()
    {
        Text = "Snack & Drink 24h  |  Quản lý bán lẻ";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1280, 720);
        MinimumSize = new Size(1180, 640);
        BackColor = Ui.Canvas;
        ForeColor = Ui.Ink;
        AutoScaleMode = AutoScaleMode.Dpi;
        var area = System.Windows.Forms.Screen.PrimaryScreen!.WorkingArea;
        if (area.Width < Width || area.Height < Height)
            WindowState = FormWindowState.Maximized;

        var header = new Panel { Name = "panelTopHeader", Dock = DockStyle.Top, Height = 68,
            BackColor = Color.White, Padding = new Padding(19, 0, 20, 0) };
        var user = Ui.Label($"{SessionManager.FullName}   ·   {SessionManager.CurrentUsername}   /   {SessionManager.CurrentRole}",
            10, true, Ui.Muted);
        user.Dock = DockStyle.Right;
        user.TextAlign = ContentAlignment.MiddleRight;
        user.Width = 430;
        header.Controls.AddRange([lblTitle, user]);
        Controls.AddRange([panelMainContent, tabs, header, panelSidebar]);

        var menu = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, AutoScroll = true, Padding = new Padding(10, 0, 0, 0) };
        var logo = Ui.Label("Snack & Drink 24h", 12, true, Ui.Gold);
        logo.Dock = DockStyle.Top;
        logo.Height = 83;
        logo.Padding = new Padding(18, 0, 0, 0);
        var logout = Ui.Button("Đăng xuất", Ui.SidebarHover);
        logout.Name = "btnLogout";
        logout.Dock = DockStyle.Bottom;
        logout.Height = 54;
        logout.AutoSize = false;
        logout.Click += (_, _) =>
        {
            if (activeForm?.Busy == true) return;
            var prompt = sale.Items.Count == 0 ? "Đăng xuất để đổi tài khoản?" : "Giỏ hàng sẽ bị xóa. Bạn muốn đăng xuất?";
            if (MessageBox.Show(this, prompt, "Đăng xuất", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes) DialogResult = DialogResult.Retry;
        };
        panelSidebar.Controls.AddRange([menu, logo, logout]);

        AddMenu(Screen.POS, "Bán hàng POS", "\uE7BF");
        AddMenu(Screen.Categories, "Danh mục", "\uE8FD");
        AddMenu(Screen.Products, "Sản phẩm", "\uE7B8");
        AddMenu(Screen.Customers, "Khách hàng", "\uE716");
        AddMenu(Screen.Reports, "Báo cáo", "\uE9D2");
        AddMenu(Screen.Users, "Tài khoản", "\uE77B");

        void AddMenu(Screen screen, string title, string glyph)
        {
            var button = Ui.Button(title, Ui.Sidebar);
            button.Name = "btn" + screen;
            button.Size = new Size(202, 48);
            button.AutoSize = false;
            button.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            button.Padding = new Padding(44, 0, 0, 0);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Visible = Allowed(screen);
            button.Paint += (_, args) =>
            {
                using var icons = new Font("Segoe MDL2 Assets", 12);
                TextRenderer.DrawText(args.Graphics, glyph, icons, new Rectangle(10, 0, 34, button.Height),
                    button.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            button.Click += (_, _) => OpenChildForm(screen);
            buttons.Add(screen, button);
            menu.Controls.Add(button);
        }

        Shown += (_, _) =>
        {
            switch (SessionManager.CurrentRole)
            {
                case "Admin": OpenChildForm(Screen.Categories); break;
                case "Cashier": OpenChildForm(Screen.POS); break;
                case "Warehouse": OpenChildForm(Screen.Products); break;
                default: DialogResult = DialogResult.Retry; break;
            }
        };
        FormClosing += (_, e) =>
        {
            if (signedOut) return;
            e.Cancel = true;
            if (signingOut || activeForm?.Busy == true) return;
            var result = DialogResult == DialogResult.Retry ? DialogResult.Retry : DialogResult.Cancel;
            if (result != DialogResult.Retry && sale.Items.Count > 0 &&
                MessageBox.Show(this, "Thoát và hủy giỏ hàng hiện tại?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            signingOut = true;
            Enabled = false;
            // Đợi sự kiện đóng hiện tại hoàn tất rồi mới trả kết quả cho vòng đăng nhập.
            BeginInvoke(async () =>
            {
                if (!await ApiClientService.LogoutAsync())
                    MessageBox.Show(this, "Đã xóa phiên trên máy. Không thể xác nhận thu hồi phiên tại máy chủ.",
                        "Đăng xuất", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                signedOut = true;
                DialogResult = result;
                if (!Modal) Close();
            });
        };
    }

    private static bool Allowed(Screen screen) => SessionManager.CurrentRole switch
    {
        "Admin" => true,
        "Cashier" => screen is Screen.POS or Screen.Catalog or Screen.Receipts or Screen.Customers,
        "Warehouse" => screen is Screen.Categories or Screen.Products or Screen.Brands or Screen.Batches or Screen.Stock,
        _ => false
    };

    private void OpenChildForm(Screen screen, string? barcode = null)
    {
        // Kiểm tra lại ở cấp hành động, kể cả khi nút đã bị ẩn.
        if (!Allowed(screen))
        {
            MessageBox.Show(this, "Tài khoản không có quyền mở chức năng này.", "Từ chối truy cập");
            return;
        }
        if (activeForm?.Busy == true || current == screen) return;
        var group = screen switch
        {
            Screen.Catalog or Screen.Receipts => Screen.POS,
            Screen.Brands or Screen.Batches or Screen.Stock => Screen.Products,
            Screen.Orders => Screen.Reports,
            _ => screen
        };
        activeForm?.Close();
        activeForm?.Dispose();
        current = screen;
        foreach (var pair in buttons)
            Ui.SetButtonColor(pair.Value, pair.Key == group ? Ui.Gold : Ui.Sidebar);
        lblTitle.Text = screen switch
        {
            Screen.Catalog => "Tra mã sản phẩm",
            Screen.Receipts => "Xem lại hóa đơn",
            Screen.Brands => "Thương hiệu",
            Screen.Batches => "Lô hàng",
            Screen.Stock => "Kiểm tra tồn kho",
            Screen.Orders => "Hóa đơn",
            Screen.Reports => "Báo cáo doanh thu",
            _ => buttons[screen].Text
        };
        while (tabs.Controls.Count > 0) tabs.Controls[0].Dispose();
        tabs.Visible = group is Screen.POS or Screen.Products or Screen.Reports;
        if (group == Screen.POS)
        {
            AddTab(Screen.POS, "Giỏ hàng");
            AddTab(Screen.Catalog, "Tra mã sản phẩm");
            AddTab(Screen.Receipts, "Xem lại hóa đơn");
        }
        else if (group == Screen.Products)
        {
            AddTab(Screen.Products, "Sản phẩm");
            AddTab(Screen.Brands, "Thương hiệu");
            AddTab(Screen.Batches, "Lô hàng");
            AddTab(Screen.Stock, "Kiểm tra tồn kho");
        }
        else if (group == Screen.Reports)
        {
            AddTab(Screen.Reports, "Tổng quan");
            AddTab(Screen.Orders, "Hóa đơn");
        }

        void AddTab(Screen target, string text)
        {
            var tab = Ui.Button(text, screen == target ? Ui.Primary : null);
            tab.Name = "tab" + target;
            tab.Click += (_, _) => OpenChildForm(target);
            tabs.Controls.Add(tab);
        }

        activeForm = screen switch
        {
            Screen.POS => new FormPOS(sale, barcode),
            Screen.Catalog => new FormPosCatalog(code => OpenChildForm(Screen.POS, code)),
            Screen.Receipts => new FormPosReceipts(),
            Screen.Categories => new FormCategoryManagement(),
            Screen.Products => new FormProductManagement(),
            Screen.Customers => new FormCustomerManagement(),
            Screen.Reports => new FormQuickReport(),
            Screen.Users => new FormUserManagement(() => DialogResult = DialogResult.Retry),
            Screen.Brands => StoreReports.Brands(),
            Screen.Batches => StoreReports.Batches(),
            Screen.Stock => new FormStockOverview(),
            Screen.Orders => StoreReports.Orders(),
            _ => throw new ArgumentOutOfRangeException(nameof(screen))
        };
        activeForm.TopLevel = false;
        activeForm.FormBorderStyle = FormBorderStyle.None;
        activeForm.MinimumSize = Size.Empty;
        activeForm.Dock = DockStyle.Fill;
        activeForm.BackColor = Ui.Canvas;
        activeForm.ForeColor = Ui.Ink;
        panelMainContent.Controls.Add(activeForm);
        activeForm.Show();
    }
}
