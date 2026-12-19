namespace TechServiceDb;
public sealed class RequestEditForm : Form
{
    private readonly TextBox customer = new() { Width = 300 };
    private readonly TextBox contact = new() { Width = 300 };
    private readonly TextBox equipment = new() { Width = 300 };
    private readonly ComboBox category = new() { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox description = new() { Width = 300, Multiline = true, Height = 70, ScrollBars = ScrollBars.Vertical };
    private readonly ComboBox priority = new() { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox assigned = new() { Width = 300 };
    public string Customer => customer.Text.Trim();
    public string Contact => contact.Text.Trim();
    public string Equipment => equipment.Text.Trim();
    public string Category => Convert.ToString(category.SelectedItem) ?? "Оборудование";
    public string Description => description.Text.Trim();
    public string Priority => Convert.ToString(priority.SelectedItem) ?? "Обычный";
    public string Assigned => assigned.Text.Trim();

    public RequestEditForm(DataGridViewRow? row = null)
    {
        Text = row is null ? "Новая заявка" : "Изменение заявки";
        Width = 460; Height = 410; StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false;
        category.Items.AddRange(new object[] { "Оборудование", "Программное обеспечение", "Периферия", "Сеть", "Другое" });
        priority.Items.AddRange(new object[] { "Низкий", "Обычный", "Высокий", "Критический" });
        category.SelectedIndex = 0; priority.SelectedIndex = 1;
        var t = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 8, AutoScroll = true };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115)); t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Add(t, 0, "Заявитель:", customer); Add(t, 1, "Контакт:", contact); Add(t, 2, "Оборудование:", equipment);
        Add(t, 3, "Категория:", category); Add(t, 4, "Описание:", description); Add(t, 5, "Приоритет:", priority); Add(t, 6, "Исполнитель:", assigned);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var ok = new Button { Text = "Сохранить", DialogResult = DialogResult.OK };
        ok.Click += (_, _) => { if (string.IsNullOrWhiteSpace(Customer) || string.IsNullOrWhiteSpace(Equipment) || string.IsNullOrWhiteSpace(Description)) { MessageBox.Show("Заполните заявителя, оборудование и описание."); DialogResult = DialogResult.None; } };
        var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel };
        panel.Controls.Add(ok); panel.Controls.Add(cancel); t.Controls.Add(panel, 1, 7);
        Controls.Add(t); AcceptButton = ok; CancelButton = cancel;
        if (row is not null)
        {
            customer.Text = Val(row, "CustomerName"); contact.Text = Val(row, "ContactInfo");
            equipment.Text = Val(row, "Equipment"); category.SelectedItem = Val(row, "Category");
            description.Text = Val(row, "Description"); priority.SelectedItem = Val(row, "Priority");
            assigned.Text = Val(row, "AssignedTo");
        }
    }
    private static string Val(DataGridViewRow r, string col) => Convert.ToString(r.Cells[col].Value) ?? "";
    private static void Add(TableLayoutPanel t, int row, string label, Control c)
    {
        t.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 5, 0, 0) }, 0, row);
        c.Anchor = AnchorStyles.Left | AnchorStyles.Right; t.Controls.Add(c, 1, row);
    }
}
