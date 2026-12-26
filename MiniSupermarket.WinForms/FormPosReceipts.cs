namespace MiniSupermarket.WinForms;

internal sealed record PosLine(string ProductName, int Quantity, decimal UnitPrice)
{
    public decimal Amount => Quantity * UnitPrice;
}

internal sealed record PosDetails(string Cashier, decimal CashReceived, List<PosLine> Items);

internal sealed record PosReceipt(string OrderNumber, DateTime OrderDate, decimal TotalAmount,
    decimal Discount, decimal FinalAmount, string PaymentMethod, string Status, PosDetails? Details)
{
    public string Seller => Details?.Cashier ?? "—";
}

internal sealed class FormPosReceipts : PosListForm<PosReceipt>
{
    private readonly DataGridView lines = Ui.Grid();
    private readonly Label summary = Ui.Label("", 10, true);
    private readonly Label payment = Ui.Label("", 10, false, Ui.Muted);

    public FormPosReceipts() : base("pos/receipts", "Tìm mã hóa đơn, ngày dd/MM/yyyy hoặc món")
    {
        var scope = new Label { AutoSize = true, Anchor = AnchorStyles.Left, ForeColor = Ui.Muted,
            Text = SessionManager.CurrentRole == "Admin" ? "Tất cả hóa đơn" : "Hóa đơn của tôi và hóa đơn mẫu" };
        Toolbar.Controls.Add(scope);
        Column(Grid, nameof(PosReceipt.OrderNumber), "Mã hóa đơn", 182);
        Column(Grid, nameof(PosReceipt.OrderDate), "Ngày lập", 152, "dd/MM/yyyy HH:mm");
        Column(Grid, nameof(PosReceipt.Seller), "Người lập", 105);
        Column(Grid, nameof(PosReceipt.FinalAmount), "Thực thu (đ)", 115, "N0");
        Column(Grid, nameof(PosReceipt.PaymentMethod), "Thanh toán", 122);
        Column(Grid, nameof(PosReceipt.Status), "Trạng thái", 132);

        lines.Name = "gridReceiptItems";
        Ui.StyleGrid(lines);
        Column(lines, nameof(PosLine.ProductName), "Sản phẩm", 275);
        Column(lines, nameof(PosLine.Quantity), "Số lượng", 95);
        Column(lines, nameof(PosLine.UnitPrice), "Đơn giá (đ)", 120, "N0");
        Column(lines, nameof(PosLine.Amount), "Thành tiền (đ)", 135, "N0");
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 56));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 44));
        layout.Controls.Add(Grid, 0, 0);
        layout.Controls.Add(summary, 0, 1);
        layout.Controls.Add(payment, 0, 2);
        layout.Controls.Add(lines, 0, 3);
        Controls.Add(layout);
        layout.BringToFront();
        Grid.CurrentCellChanged += (_, _) => ShowReceipt();
        Grid.DataBindingComplete += (_, _) => ShowReceipt();
    }

    protected override bool Matches(PosReceipt order, string keyword) =>
        order.OrderNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
        order.OrderDate.ToString("dd/MM/yyyy", Ui.Vi).Contains(keyword) ||
        order.Seller.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
        order.Details?.Items.Any(i => MatchesName(i.ProductName, keyword)) == true;

    private void ShowReceipt()
    {
        var order = Selected;
        var details = order?.Details;
        lines.DataSource = details?.Items;
        lines.Visible = details != null;
        if (order == null)
        {
            summary.Text = "Chưa chọn hóa đơn";
            payment.Text = "";
            return;
        }
        summary.Text = $"{order.OrderNumber}    ·    Tổng {Ui.Money(order.TotalAmount)}    ·    " +
            $"Giảm {Ui.Money(order.Discount)}    ·    Thực thu {Ui.Money(order.FinalAmount)}";
        payment.Text = details == null ? "Hóa đơn này chỉ lưu tổng tiền, chưa có chi tiết từng món." :
            $"Khách đưa {Ui.Money(details.CashReceived)}    ·    Tiền thừa {Ui.Money(details.CashReceived - order.FinalAmount)}";
    }
}
