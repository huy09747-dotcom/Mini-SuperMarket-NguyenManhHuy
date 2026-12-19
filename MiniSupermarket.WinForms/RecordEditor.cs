using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

internal sealed class RecordEditor : UserControl
{
    private readonly FlowLayoutPanel fields = new() { Dock = DockStyle.Fill, AutoScroll = true,
        FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(12, 6, 0, 8) };
    private readonly Dictionary<string, Func<object?>> values = new();
    public Button Save { get; } = Ui.Button("Lưu", Ui.Primary);
    public Button Cancel { get; } = Ui.Button("Hủy");

    public RecordEditor(string title)
    {
        Width = 330;
        Dock = DockStyle.Right;
        BackColor = Color.White;
        var heading = Ui.Label(title, 12, true);
        heading.Dock = DockStyle.Top;
        heading.Height = 45;
        heading.Padding = new Padding(12, 0, 0, 0);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 53, Padding = new Padding(12, 5, 0, 0) };
        actions.Controls.AddRange([Save, Cancel]);
        Controls.AddRange([fields, heading, actions]);
    }

    private void Add(string key, string label, Control control, Func<object?> read)
    {
        control.Name = key;
        control.Width = 276;
        fields.Controls.Add(new Label { Text = label, AutoSize = true, ForeColor = Ui.Muted });
        fields.Controls.Add(control);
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

    public void Display(string key, string label, string text)
    {
        fields.Controls.Add(new Label { Text = label, AutoSize = true, ForeColor = Ui.Muted });
        fields.Controls.Add(new TextBox { Name = key, Width = 276, ReadOnly = true, TabStop = false, Text = text });
    }

    public void Hidden(string key, object value) => values.Add(key, () => value);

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

    public async Task SaveAsync(string endpoint, int? id)
    {
        var payload = values.ToDictionary(x => x.Key, x => x.Value());
        using var response = id.HasValue
            ? await ApiClientService.Client.PutAsJsonAsync($"{endpoint}/{id}", payload)
            : await ApiClientService.Client.PostAsJsonAsync(endpoint, payload);
        await CheckResponse(response);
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
