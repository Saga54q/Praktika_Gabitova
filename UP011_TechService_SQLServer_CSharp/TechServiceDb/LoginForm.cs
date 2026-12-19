using System.Data;
using Microsoft.Data.SqlClient;
namespace TechServiceDb;
public sealed class LoginForm : Form
{
    private readonly TextBox user = new() { Text = "admin", Width = 220 };
    private readonly TextBox pass = new() { Width = 220, UseSystemPasswordChar = true };
    public LoginForm()
    {
        Text = "TechService — вход"; Width = 360; Height = 190;
        StartPosition = FormStartPosition.CenterScreen;
        var p = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(15), ColumnCount = 2, RowCount = 3 };
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        p.Controls.Add(new Label { Text = "Логин:", AutoSize = true }, 0, 0); p.Controls.Add(user, 1, 0);
        p.Controls.Add(new Label { Text = "Пароль:", AutoSize = true }, 0, 1); p.Controls.Add(pass, 1, 1);
        var b = new Button { Text = "Войти", Width = 100 }; b.Click += (_, _) => SignIn();
        p.Controls.Add(b, 1, 2); AcceptButton = b; Controls.Add(p);
    }
    private void SignIn()
    {
        try
        {
            using var cn = Db.Open();
            using var cmd = new SqlCommand("dbo.usp_User_GetForLogin", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@UserName", SqlDbType.NVarChar, 50).Value = user.Text.Trim();
            using var r = cmd.ExecuteReader();
            if (!r.Read() || !Convert.ToBoolean(r["IsActive"]))
            { MessageBox.Show("Неверный логин или пароль."); return; }
            int id = Convert.ToInt32(r["UserId"]);
            string login = Convert.ToString(r["UserName"])!;
            string name = Convert.ToString(r["DisplayName"])!;
            string role = Convert.ToString(r["AppRole"])!;
            byte[] salt = (byte[])r["PasswordSalt"], hash = (byte[])r["PasswordHash"];
            int iterations = Convert.ToInt32(r["PasswordIterations"]);
            if (!PasswordHasher.Verify(pass.Text, salt, hash, iterations))
            { MessageBox.Show("Неверный логин или пароль."); return; }
            Hide();
            using var main = new MainForm(id, login, name, role);
            main.ShowDialog();
            Close();
        }
        catch (Exception ex) { MessageBox.Show("Ошибка подключения к SQL Server:\n" + ex.Message); }
    }
}
