using System.Data;
using Microsoft.Data.SqlClient;
namespace TechServiceDb;
public sealed class MainForm : Form
{
    private readonly int userId; private readonly string login, role;
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
    private readonly TextBox search = new() { Width = 180 };
    public MainForm(int id, string loginName, string display, string appRole)
    {
        userId = id; login = loginName; role = appRole;
        Text = $"TechService — {display} ({role})"; Width = 1150; Height = 620; StartPosition = FormStartPosition.CenterScreen;
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 43, Padding = new Padding(5) };
        bar.Controls.Add(new Label { Text = "Поиск:", AutoSize = true, Padding = new Padding(0, 7, 0, 0) }); bar.Controls.Add(search);
        AddButton(bar, "Найти", (_, _) => LoadRows()); AddButton(bar, "Обновить", (_, _) => LoadRows());
        AddButton(bar, "Добавить", (_, _) => Add()); AddButton(bar, "Изменить", (_, _) => Edit());
        AddButton(bar, "Статус", (_, _) => Status()); AddButton(bar, "Удалить", (_, _) => Delete());
        AddButton(bar, "История", (_, _) => History()); AddButton(bar, "Сменить пароль", (_, _) => ChangePassword());
        foreach (Control c in bar.Controls)
            if (c is Button b && role == "viewer" && b.Text is "Добавить" or "Изменить" or "Статус" or "Удалить") b.Enabled = false;
            else if (c is Button b2 && role == "operator" && b2.Text == "Удалить") b2.Enabled = false;
        Controls.Add(grid); Controls.Add(bar); LoadRows();
    }
    private static void AddButton(FlowLayoutPanel p, string text, EventHandler h) { var b = new Button { Text = text, AutoSize = true, Height = 27 }; b.Click += h; p.Controls.Add(b); }
    private int? SelectedId() => grid.CurrentRow?.Cells["RequestId"].Value is object v ? Convert.ToInt32(v) : null;
    private void LoadRows()
    {
        try { using var cn = Db.Open(); using var cmd = new SqlCommand(@"SELECT RequestId,CreatedAt,CustomerName,ContactInfo,Equipment,Category,Description,Status,Priority,AssignedTo,UpdatedAt FROM dbo.ServiceRequests WHERE (@s=N'' OR CustomerName LIKE N'%'+@s+N'%' OR Equipment LIKE N'%'+@s+N'%' OR Description LIKE N'%'+@s+N'%') ORDER BY CreatedAt DESC", cn);
            cmd.Parameters.Add("@s", SqlDbType.NVarChar, 120).Value = search.Text.Trim(); var dt = new DataTable(); using var da = new SqlDataAdapter(cmd); da.Fill(dt); grid.DataSource = dt;
        } catch (Exception ex) { Error(ex); }
    }
    private void Add()
    {
        using var f = new RequestEditForm(); if (f.ShowDialog() != DialogResult.OK) return;
        try { using var cn = Db.Open(); using var cmd = new SqlCommand("dbo.usp_Request_Create", cn) { CommandType = CommandType.StoredProcedure }; Params(cmd, f);
            cmd.Parameters.Add("@Actor", SqlDbType.NVarChar, 100).Value = login; int id = Convert.ToInt32(cmd.ExecuteScalar()); MessageBox.Show($"Создана заявка №{id}."); LoadRows();
        } catch (Exception ex) { Error(ex); }
    }
    private void Edit()
    {
        int? id = SelectedId(); if (id is null) { MessageBox.Show("Выберите заявку."); return; }
        using var f = new RequestEditForm(grid.CurrentRow); if (f.ShowDialog() != DialogResult.OK) return;
        try { using var cn = Db.Open(); using var cmd = new SqlCommand("dbo.usp_Request_Update", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@RequestId", SqlDbType.Int).Value = id.Value; Params(cmd, f); cmd.Parameters.Add("@Actor", SqlDbType.NVarChar, 100).Value = login; cmd.ExecuteNonQuery(); LoadRows();
        } catch (Exception ex) { Error(ex); }
    }
    private static object DbVal(string s) => string.IsNullOrWhiteSpace(s) ? DBNull.Value : s;
    private static void Params(SqlCommand c, RequestEditForm f)
    {
        c.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 120).Value = f.Customer;
        c.Parameters.Add("@ContactInfo", SqlDbType.NVarChar, 120).Value = DbVal(f.Contact);
        c.Parameters.Add("@Equipment", SqlDbType.NVarChar, 120).Value = f.Equipment;
        c.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = f.Category;
        c.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = f.Description;
        c.Parameters.Add("@Priority", SqlDbType.NVarChar, 20).Value = f.Priority;
        c.Parameters.Add("@AssignedTo", SqlDbType.NVarChar, 100).Value = DbVal(f.Assigned);
    }
    private void Status()
    {
        int? id = SelectedId(); if (id is null) { MessageBox.Show("Выберите заявку."); return; }
        string? status = Prompt.Choose("Новый статус", new[] { "Новая", "В работе", "Ожидает", "Выполнена", "Отменена" }); if (status is null) return;
        try { using var cn = Db.Open(); using var c = new SqlCommand("dbo.usp_Request_ChangeStatus", cn) { CommandType = CommandType.StoredProcedure };
            c.Parameters.Add("@RequestId", SqlDbType.Int).Value = id.Value; c.Parameters.Add("@NewStatus", SqlDbType.NVarChar, 30).Value = status; c.Parameters.Add("@Actor", SqlDbType.NVarChar, 100).Value = login; c.ExecuteNonQuery(); LoadRows();
        } catch (Exception ex) { Error(ex); }
    }
    private void Delete()
    {
        if (role != "admin") return; int? id = SelectedId(); if (id is null) { MessageBox.Show("Выберите заявку."); return; }
        if (MessageBox.Show($"Удалить заявку №{id}?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try { using var cn = Db.Open(); using var c = new SqlCommand("dbo.usp_Request_Delete", cn) { CommandType = CommandType.StoredProcedure };
            c.Parameters.Add("@RequestId", SqlDbType.Int).Value = id.Value; c.Parameters.Add("@Actor", SqlDbType.NVarChar, 100).Value = login; c.ExecuteNonQuery(); LoadRows();
        } catch (Exception ex) { Error(ex); }
    }
    private void History()
    {
        int? id = SelectedId(); if (id is null) { MessageBox.Show("Выберите заявку."); return; }
        try { using var cn = Db.Open(); using var c = new SqlCommand("SELECT ChangedAt,ChangedBy,ActionName,OldStatus,NewStatus,Details FROM dbo.RequestHistory WHERE RequestId=@id ORDER BY ChangedAt DESC", cn);
            c.Parameters.Add("@id", SqlDbType.Int).Value = id.Value; var dt = new DataTable(); using var da = new SqlDataAdapter(c); da.Fill(dt);
            using var f = new Form { Text = $"История заявки №{id}", Width = 800, Height = 400, StartPosition = FormStartPosition.CenterParent };
            f.Controls.Add(new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, DataSource = dt }); f.ShowDialog();
        } catch (Exception ex) { Error(ex); }
    }
    private void ChangePassword()
    {
        string? p = Prompt.Password(); if (string.IsNullOrWhiteSpace(p)) return; if (p.Length < 8) { MessageBox.Show("Пароль слишком короткий."); return; }
        var (salt, hash) = PasswordHasher.Create(p);
        try { using var cn = Db.Open(); using var c = new SqlCommand("dbo.usp_User_ChangePassword", cn) { CommandType = CommandType.StoredProcedure };
            c.Parameters.Add("@UserId", SqlDbType.Int).Value = userId; c.Parameters.Add("@PasswordSalt", SqlDbType.VarBinary, 32).Value = salt;
            c.Parameters.Add("@PasswordHash", SqlDbType.VarBinary, 32).Value = hash; c.Parameters.Add("@Iterations", SqlDbType.Int).Value = PasswordHasher.Iterations;
            c.ExecuteNonQuery(); MessageBox.Show("Пароль изменён.");
        } catch (Exception ex) { Error(ex); }
    }
    private static void Error(Exception ex) => MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
