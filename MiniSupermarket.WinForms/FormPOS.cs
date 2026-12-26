using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal sealed record CartItem(int ProductId, string Barcode, string ProductName, decimal UnitPrice, int Stock, int Quantity)
{
    public decimal TotalPrice => UnitPrice * Quantity;
}

// Chỉ tồn tại trong một phiên đăng nhập, kể cả khi chuyển qua màn hình Khách hàng.
internal sealed class SaleDraft
{
    public List<CartItem> Items { get; } = [];
    public string Phone { get; set; } = "";
    public string Cash { get; set; } = "";
}

internal sealed class FormPOS : WorkspaceForm
{
    private record Payment(string OrderNumber, decimal FinalAmount, decimal Change, int Points);

    private readonly List<CartItem> cart;
    private readonly DataGridView grid = Ui.Grid();
    private readonly TextBox barcode = new() { Name = "txtBarcode", PlaceholderText = "Ví dụ 001 hoặc 1",
        Dock = DockStyle.Fill, Font = new Font("Segoe UI", 12), MaxLength = 50 };
    private readonly TextBox phone = new() { Name = "txtCustomerPhone", PlaceholderText = "Bỏ trống nếu là khách lẻ",
        MaxLength = 10, Dock = DockStyle.Fill };
    private readonly Label member = Ui.Label("Khách lẻ", 10, true, Ui.Green);
    private readonly Label total = Ui.Label("0 đ", 23, true, Ui.Green);
    private readonly TextBox cash = new() { Name = "txtCashReceived", Font = new Font("Segoe UI", 13),
        MaxLength = 16, Dock = DockStyle.Fill, PlaceholderText = "Nhập số tiền bằng đồng" };
    private readonly Label change = Ui.Label("0 đ", 16, true);
    private decimal Amount => cart.Sum(i => i.TotalPrice);

    public FormPOS(SaleDraft sale, string? selectedBarcode = null)
    {
        cart = sale.Items;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 1 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var left = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };
        var right = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(15), AutoScroll = true };
        layout.Controls.Add(left, 0, 0);
        layout.Controls.Add(right, 1, 0);
        Controls.Add(layout);

        Ui.StyleGrid(grid);
        AddColumn(nameof(CartItem.Barcode), "Mã vạch", 82);
        AddColumn(nameof(CartItem.ProductName), "Sản phẩm", 165);
        AddColumn(nameof(CartItem.UnitPrice), "Đơn giá", 90, true);
        AddColumn(nameof(CartItem.Quantity), "SL", 48);
        AddColumn(nameof(CartItem.TotalPrice), "Thành tiền", 104, true);
        var scan = new Panel { Dock = DockStyle.Top, Height = 49 };
        var add = Ui.Button("Thêm", Ui.Primary);
        add.AutoSize = false;
        add.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        add.Location = new Point(scan.Width - add.Width, 0);
        barcode.Dock = DockStyle.None;
        barcode.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
        barcode.Width = add.Left - 10;
        scan.Controls.AddRange([barcode, add]);
        var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Bottom, Padding = new Padding(0, 8, 0, 0) };
        var subtract = Ui.Button("− 1");
        var plus = Ui.Button("+ 1");
        var remove = Ui.Button("Bỏ dòng");
        var clear = Ui.Button("Hủy giỏ hàng", Ui.Red);
        actions.Controls.AddRange([subtract, plus, remove, clear]);
        var scanLabel = Ui.Label("Mã vạch 3 chữ số   ·   Nhấn Enter để thêm", 10, true);
        scanLabel.Dock = DockStyle.Top;
        scanLabel.Height = 35;
        left.Controls.AddRange([grid, scan, scanLabel, actions]);

        var lookup = Ui.Button("Tra cứu");
        var phoneRow = new TableLayoutPanel { ColumnCount = 2 };
        phoneRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        phoneRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        phoneRow.Controls.Add(phone, 0, 0);
        phoneRow.Controls.Add(lookup, 1, 0);
        var pay = Ui.Button("THANH TOÁN   ·   F9", Ui.Green);
        pay.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        pay.AutoSize = false;
        total.BackColor = Ui.Mint;
        AddRow(pay, 52);
        AddRow(change, 52);
        AddRow(Ui.Label("Tiền thừa trả khách", 10, false, Ui.Muted), 32);
        AddRow(cash, 38);
        AddRow(Ui.Label("Tiền khách đưa", 10, false, Ui.Muted), 36);
        AddRow(total, 55);
        AddRow(Ui.Label("TỔNG THANH TOÁN", 10, true, Ui.Muted), 35);
        AddRow(member, 38);
        AddRow(phoneRow, 44);
        AddRow(Ui.Label("Số điện thoại thành viên", 10, true), 35);

        void AddRow(Control control, int height)
        {
            control.Dock = DockStyle.Top;
            control.Height = height;
            right.Controls.Add(control);
        }

        barcode.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await ScanAsync();
        };
        add.Click += async (_, _) => await ScanAsync();
        plus.Click += (_, _) => Adjust(1);
        subtract.Click += (_, _) => Adjust(-1);
        remove.Click += (_, _) => Adjust(0);
        clear.Click += (_, _) =>
        {
            if (cart.Count == 0 || MessageBox.Show(this, "Xóa toàn bộ giỏ hàng?", "Hủy giỏ hàng",
                MessageBoxButtons.YesNo) == DialogResult.Yes) ClearCart();
            barcode.Focus();
        };
        phone.TextChanged += (_, _) =>
        {
            sale.Phone = phone.Text;
            member.Text = phone.Text == "" ? "Khách lẻ" : "Chưa tra cứu";
        };
        phone.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await RunAsync(LookupAsync);
        };
        lookup.Click += async (_, _) => await RunAsync(LookupAsync);
        cash.TextChanged += (_, _) =>
        {
            sale.Cash = cash.Text;
            CalculateChange();
        };
        phone.Text = sale.Phone;
        cash.Text = sale.Cash;
        pay.Click += async (_, _) => await PayAsync();
        Shown += async (_, _) =>
        {
            if (selectedBarcode != null)
            {
                barcode.Text = selectedBarcode;
                await ScanAsync();
            }
            if (phone.Text.Length == 10) await RunAsync(LookupAsync);
            barcode.Focus();
        };
        RefreshCart();
    }

    private void AddColumn(string property, string caption, int width, bool money = false)
    {
        var column = new DataGridViewTextBoxColumn { HeaderText = caption, DataPropertyName = property,
            MinimumWidth = width, FillWeight = width, SortMode = DataGridViewColumnSortMode.NotSortable };
        if (property == nameof(CartItem.Quantity))
        {
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        if (money)
        {
            column.DefaultCellStyle.Format = "N0";
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        grid.Columns.Add(column);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData != Keys.F9) return base.ProcessCmdKey(ref msg, keyData);
        if (!Busy) _ = PayAsync();
        return true;
    }

    private async Task ScanAsync()
    {
        var code = barcode.Text.Trim();
        if (code == "") return;
        await RunAsync(async () =>
        {
            if (code.Length > 3 || !code.All(char.IsAsciiDigit))
                throw new InvalidDataException("Nhập từ 1 đến 3 chữ số, ví dụ 001.");
            using var response = await ApiClientService.Client.GetAsync($"ado-products/barcode/{Uri.EscapeDataString(code)}?forPos=true");
            await RecordEditor.CheckResponse(response);
            var product = await response.Content.ReadFromJsonAsync<PosProduct>()
                ?? throw new InvalidDataException("Không tìm thấy sản phẩm.");
            int index = cart.FindIndex(i => i.ProductId == product.ProductId);
            int quantity = index < 0 ? 1 : cart[index].Quantity + 1;
            if (quantity > product.StockQuantity) throw new InvalidDataException("Không đủ hàng còn hạn.");
            var item = new CartItem(product.ProductId, product.Barcode, product.ProductName, product.Price, product.StockQuantity, quantity);
            if (index < 0) cart.Add(item);
            else cart[index] = item;
            barcode.Clear();
            RefreshCart(index < 0 ? cart.Count - 1 : index);
        });
        barcode.SelectAll();
        barcode.Focus();
    }

    private void Adjust(int delta)
    {
        if (grid.CurrentRow?.DataBoundItem is not CartItem item) return;
        var index = cart.IndexOf(item);
        var qty = item.Quantity + delta;
        if (delta == 0 || qty == 0) cart.RemoveAt(index);
        else if (qty > item.Stock) MessageBox.Show(this, "Không đủ hàng còn hạn.");
        else cart[index] = item with { Quantity = qty };
        RefreshCart(index);
    }

    private void RefreshCart(int index = 0)
    {
        grid.DataSource = cart.ToList();
        if (cart.Count > 0) grid.CurrentCell = grid.Rows[Math.Min(index, cart.Count - 1)].Cells[0];
        total.Text = Ui.Money(Amount);
        CalculateChange();
    }

    private bool ReadCash(out decimal amount) =>
        decimal.TryParse(cash.Text, System.Globalization.NumberStyles.None, Ui.Vi, out amount);

    private void CalculateChange()
    {
        bool enough = ReadCash(out var received) && received >= Amount;
        change.ForeColor = enough ? Ui.Green : cash.Text == "" ? Ui.Muted : Ui.Red;
        change.Text = enough ? Ui.Money(received - Amount) : cash.Text == "" ? "—" : "Chưa đủ tiền";
    }

    private async Task LookupAsync()
    {
        var number = phone.Text.Trim();
        if (number == "") return;
        var results = await ApiClientService.Client.GetFromJsonAsync<CustomerDto[]>(
            $"customers/search?keyword={Uri.EscapeDataString(number)}");
        var customer = results?.FirstOrDefault(c => c.PhoneNumber == number);
        member.Text = customer == null ? "Không tìm thấy thành viên" :
            $"{customer.CustomerName} · {customer.MembershipRank} · {customer.RewardPoints} điểm";
    }

    private async Task PayAsync()
    {
        await RunAsync(async () =>
        {
            if (cart.Count == 0) throw new InvalidDataException("Giỏ hàng đang trống.");
            if (!ReadCash(out var received) || received < Amount)
                throw new InvalidDataException("Vui lòng nhập đủ tiền khách đưa bằng chữ số.");
            var request = new
            {
                CustomerPhone = phone.Text.Trim(), CashReceived = received,
                Items = cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
            };
            using var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", request);
            await RecordEditor.CheckResponse(response);
            var payment = await response.Content.ReadFromJsonAsync<Payment>()
                ?? throw new InvalidDataException("Kiểm tra hóa đơn trước khi thử lại.");
            ClearCart();
            MessageBox.Show(this, $"Hóa đơn {payment.OrderNumber} · {Ui.Money(payment.FinalAmount)}\n" +
                $"Trả khách {Ui.Money(payment.Change)}\nĐiểm cộng thêm {payment.Points}", "Thanh toán thành công");
        });
        barcode.Focus();
    }

    private void ClearCart()
    {
        cart.Clear();
        phone.Clear();
        cash.Clear();
        barcode.Clear();
        RefreshCart();
    }
}
