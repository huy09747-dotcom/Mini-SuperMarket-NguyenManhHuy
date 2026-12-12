using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

internal sealed class RecordEditor : Form
{
    private readonly TableLayoutPanel fields = new() { AutoSize = true, ColumnCount = 2, Padding = new Padding(16) };
    private readonly Dictionary<string, Func<object?>> values = new();
    private readonly Button save = new() { Text = "Lưu", AutoSize = true };
    private bool saving;

    public RecordEditor()
    {
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        Controls.Add(fields);
        FormClosing += (_, e) => e.Cancel = saving;
    }

    private void Add(string key, string label, Control control, Func<object?> read)
    {
        control.Name = key;
        control.Width = 310;
        var row = fields.RowCount++;
        fields.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
        fields.Controls.Add(control, 1, row);
        values.Add(key, read);
    }

    public void Input(string key, string label, string? value, int length, bool required = true)
    {
        var box = new TextBox { Text = value ?? "", MaxLength = length };
        Add(key, label, box, () =>
        {
            if (required && string.IsNullOrWhiteSpace(box.Text))
                throw new InvalidDataException($"Vui lòng nhập {label.ToLower()}.");
            return box.Text.Trim();
        });
    }

    public void Number(string key, string label, decimal value, bool integer = false)
    {
        var box = new NumericUpDown
        {
            Maximum = integer ? int.MaxValue : 9999999999999999.99m,
            DecimalPlaces = integer ? 0 : 2, ThousandsSeparator = true, Value = value
        };
        Add(key, label, box, () => box.Value);
    }

    public void Date(string key, string label, DateTime date, bool time = false)
    {
        var box = new DateTimePicker { Format = DateTimePickerFormat.Custom,
            CustomFormat = time ? "dd/MM/yyyy HH:mm" : "dd/MM/yyyy", Value = date };
        Add(key, label, box, () => time ? box.Value : DateOnly.FromDateTime(box.Value));
    }

    public void Choice(string key, string label, string value, params string[] choices)
    {
        var box = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        box.Items.AddRange(choices.Append(value).Distinct().ToArray());
        box.SelectedItem = value;
        Add(key, label, box, () => box.Text);
    }

    public async Task Lookup(string key, string label, string endpoint, int? current, string? empty = null)
    {
        var rows = await ApiClientService.Client.GetFromJsonAsync<JsonElement[]>(endpoint) ?? [];
        var options = new List<KeyValuePair<int, string>>();
        if (empty != null) options.Add(new(0, empty));
        foreach (var row in rows)
        {
            int id = row.GetProperty(key + "Id").GetInt32();
            options.Add(new(id, $"{id} – {row.GetProperty(key + "Name").GetString()}"));
        }
        var box = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        box.Items.AddRange(options.Select(x => x.Value).ToArray());
        box.SelectedIndex = options.FindIndex(x => x.Key == (current ?? 0));
        Add(key + "Id", label, box, () =>
        {
            if (box.SelectedIndex < 0) throw new InvalidDataException($"Vui lòng chọn {label.ToLower()}.");
            var id = options[box.SelectedIndex].Key;
            return id == 0 ? null : id;
        });
    }

    public bool Edit(IWin32Window owner, string title, string endpoint, int? id)
    {
        Text = (id.HasValue ? "Sửa – " : "Thêm – ") + title;
        var cancel = new Button { Text = "Hủy", DialogResult = DialogResult.Cancel, AutoSize = true };
        var buttons = new FlowLayoutPanel { AutoSize = true };
        buttons.Controls.AddRange([save, cancel]);
        fields.Controls.Add(buttons, 1, fields.RowCount++);
        CancelButton = cancel;
        AcceptButton = save;
        save.Click += async (_, _) =>
        {
            try
            {
                var payload = values.ToDictionary(x => x.Key, x => x.Value());
                saving = true;
                fields.Enabled = false;
                using var response = id.HasValue
                    ? await ApiClientService.Client.PutAsJsonAsync($"{endpoint}/{id}", payload)
                    : await ApiClientService.Client.PostAsJsonAsync(endpoint, payload);
                await CheckResponse(response);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) when (ex is InvalidDataException or HttpRequestException or TaskCanceledException)
            {
                MessageBox.Show(this, ex.Message, "Chưa lưu được dữ liệu");
            }
            finally
            {
                saving = false;
                fields.Enabled = true;
            }
        };
        return ShowDialog(owner) == DialogResult.OK;
    }

    public static async Task CheckResponse(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        var body = await response.Content.ReadAsStringAsync();
        if (body.StartsWith('{'))
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("message", out var message))
                throw new InvalidDataException(message.GetString());
            if (doc.RootElement.TryGetProperty("errors", out var errors))
                throw new InvalidDataException(errors.EnumerateObject().First().Value[0].GetString());
        }
        response.EnsureSuccessStatusCode();
    }
}
