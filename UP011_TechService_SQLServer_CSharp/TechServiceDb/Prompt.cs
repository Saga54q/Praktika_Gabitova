namespace TechServiceDb;
internal static class Prompt
{
    public static string? Choose(string caption, string[] items)
    {
        using var f = new Form { Text = caption, Width = 330, Height = 145, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog };
        var c = new ComboBox { Left = 12, Top = 12, Width = 290, DropDownStyle = ComboBoxStyle.DropDownList };
        c.Items.AddRange(items); c.SelectedIndex = 0;
        var ok = new Button { Text = "ОК", Left = 140, Top = 55, DialogResult = DialogResult.OK };
        var no = new Button { Text = "Отмена", Left = 220, Top = 55, DialogResult = DialogResult.Cancel };
        f.Controls.AddRange(new Control[] { c, ok, no }); f.AcceptButton = ok; f.CancelButton = no;
        return f.ShowDialog() == DialogResult.OK ? Convert.ToString(c.SelectedItem) : null;
    }
    public static string? Password()
    {
        using var f = new Form { Text = "Смена пароля", Width = 370, Height = 150, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog };
        f.Controls.Add(new Label { Text = "Новый пароль (минимум 8 символов):", Left = 12, Top = 12, AutoSize = true });
        var p = new TextBox { Left = 12, Top = 38, Width = 325, UseSystemPasswordChar = true };
        var ok = new Button { Text = "Сохранить", Left = 165, Top = 75, DialogResult = DialogResult.OK };
        var no = new Button { Text = "Отмена", Left = 255, Top = 75, DialogResult = DialogResult.Cancel };
        f.Controls.AddRange(new Control[] { p, ok, no }); f.AcceptButton = ok; f.CancelButton = no;
        return f.ShowDialog() == DialogResult.OK ? p.Text : null;
    }
}
