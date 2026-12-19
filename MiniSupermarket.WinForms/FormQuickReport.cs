using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal sealed class FormQuickReport : WorkspaceForm
{
    private record Summary(int TotalOrders, decimal TotalRevenue, string? BestSeller, long Quantity, int WithDetails);
    private readonly DateTimePicker date = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy",
        Width = 145, Font = new Font("Segoe UI", 12) };
    private readonly Label orders = Ui.Label("—", 22, true, Ui.Teal);
    private readonly Label revenue = Ui.Label("—", 20, true, Ui.Teal);
    private readonly Label best = Ui.Label("—", 14, true);
    private readonly Label note = Ui.Label("", 10, false, Ui.Muted);

    public FormQuickReport()
    {
        Padding = new Padding(14, 4, 14, 12);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 55 };
        var run = Ui.Button("Xem báo cáo", Ui.Teal);
        toolbar.Controls.AddRange([date, run]);
        var cards = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 3, Height = 180, RowCount = 1 };
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43));
        cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        AddCard("SỐ HÓA ĐƠN", orders, Color.FromArgb(216, 242, 235));
        AddCard("DOANH THU SAU GIẢM GIÁ", revenue, Color.White);
        AddCard("SẢN PHẨM BÁN CHẠY", best, Color.FromArgb(255, 239, 207));

        void AddCard(string title, Label value, Color background)
        {
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(17), BackColor = background };
            var caption = Ui.Label(title, 10, true, Ui.Muted);
            caption.Dock = DockStyle.Top;
            caption.Height = 46;
            panel.Controls.AddRange([value, caption]);
            cards.Controls.Add(panel);
        }

        note.Dock = DockStyle.Top;
        note.Height = 90;
        Controls.AddRange([note, cards, toolbar]);
        date.ValueChanged += (_, _) =>
        {
            orders.Text = revenue.Text = best.Text = "—";
            note.Text = "Nhấn Xem báo cáo để tải dữ liệu của ngày đã chọn.";
        };
        run.Click += async (_, _) => await RunAsync(LoadReportAsync);
        Shown += async (_, _) => await RunAsync(LoadReportAsync);
    }

    private async Task LoadReportAsync()
    {
        if (SessionManager.CurrentRole != "Admin") throw new InvalidDataException("Chỉ Admin được xem báo cáo.");
        var report = await ApiClientService.Client.GetFromJsonAsync<Summary>($"reports/daily?date={date.Value:yyyy-MM-dd}")
            ?? throw new InvalidDataException("Không nhận được báo cáo.");
        orders.Text = report.TotalOrders.ToString();
        revenue.Text = Ui.Money(report.TotalRevenue);
        best.Text = report.BestSeller == null ? "Chưa có chi tiết bán hàng" :
            $"{report.BestSeller} · {report.Quantity} sản phẩm";
        note.Text = $"Ngày {date.Value:dd/MM/yyyy}  ·  Doanh thu tính trên tất cả hóa đơn đã thanh toán.\n" +
            $"Có {report.WithDetails}/{report.TotalOrders} hóa đơn có chi tiết POS để tính sản phẩm bán chạy theo số lượng.";
    }
}
