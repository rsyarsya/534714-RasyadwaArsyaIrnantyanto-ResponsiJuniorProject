using Npgsql;
using System.Data;
using System.Net.Http;
using System.Text.Json;

namespace Responsi;

public partial class Form1 : Form
{
    string connStr = "Host=localhost;Port=5432;Database=db_responsi;Username=postgres;Password=GANTI;";
    int id = 0;
    static readonly HttpClient http = new HttpClient();

    public Form1()
    {
        InitializeComponent();
    }

    void LoadData()
    {
        using var conn = new NpgsqlConnection(connStr);
        string sql = @"SELECT d.*, p.nama_proyek
                       FROM developer d JOIN proyek p ON d.id_proyek = p.id_proyek
                       ORDER BY d.id_dev";
        using var da = new NpgsqlDataAdapter(sql, conn);
        var dt = new DataTable();
        da.Fill(dt);
        dgvData.DataSource = dt;
        dgvData.Columns["id_proyek"].Visible = false;
        dgvData.ClearSelection();
        id = 0;
        lblGaji.Text = "";
    }

    void LoadProyek()
    {
        using var conn = new NpgsqlConnection(connStr);
        using var da = new NpgsqlDataAdapter("SELECT id_proyek, nama_proyek FROM proyek", conn);
        var dt = new DataTable();
        da.Fill(dt);
        cbProyek.DisplayMember = "nama_proyek";
        cbProyek.ValueMember = "id_proyek";
        cbProyek.DataSource = dt;
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        try
        {
            LoadProyek();
            LoadData();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    Developer AmbilInput()
    {
        if (string.IsNullOrWhiteSpace(tbNama.Text) || cbProyek.SelectedValue == null
            || cbStatus.SelectedIndex < 0)
            throw new Exception("Lengkapi nama, proyek dan status.");

        Developer d = cbStatus.Text == "Fulltime" ? new Fulltime() : new Freelance();
        d.Nama = tbNama.Text;
        d.Fitur = (int)numFitur.Value;
        d.Bug = (int)numBug.Value;
        return d;
    }

    void IsiParameter(NpgsqlCommand cmd)
    {
        Developer d = AmbilInput();
        cmd.Parameters.AddWithValue("nama", d.Nama);
        cmd.Parameters.AddWithValue("proyek", (int)cbProyek.SelectedValue!);
        cmd.Parameters.AddWithValue("status", d.Status);
        cmd.Parameters.AddWithValue("fitur", d.Fitur);
        cmd.Parameters.AddWithValue("bug", d.Bug);
    }

    private void btnInsert_Click(object? sender, EventArgs e)
    {
        try
        {
            using var conn = new NpgsqlConnection(connStr);
            string sql = @"INSERT INTO developer (nama_dev,id_proyek,status,fitur,bug)
                           VALUES (@nama,@proyek,@status,@fitur,@bug)";
            using var cmd = new NpgsqlCommand(sql, conn);
            IsiParameter(cmd);
            conn.Open();
            cmd.ExecuteNonQuery();
            LoadData();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void dgvData_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var c = dgvData.Rows[e.RowIndex].Cells;
        id = (int)c["id_dev"].Value;
        tbNama.Text = (string)c["nama_dev"].Value;
        cbProyek.SelectedValue = c["id_proyek"].Value;
        cbStatus.SelectedItem = c["status"].Value;
        numFitur.Value = (int)c["fitur"].Value;
        numBug.Value = (int)c["bug"].Value;
    }

    private void btnEdit_Click(object? sender, EventArgs e)
    {
        if (id == 0) { MessageBox.Show("Klik baris dahulu."); return; }
        try
        {
            using var conn = new NpgsqlConnection(connStr);
            string sql = @"UPDATE developer SET nama_dev=@nama, id_proyek=@proyek,
                           status=@status, fitur=@fitur, bug=@bug WHERE id_dev=@id";
            using var cmd = new NpgsqlCommand(sql, conn);
            IsiParameter(cmd);
            cmd.Parameters.AddWithValue("id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
            LoadData();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (id == 0) { MessageBox.Show("Klik baris dahulu."); return; }
        if (MessageBox.Show($"Hapus ID {id}?", "Konfirmasi",
            MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try
        {
            using var conn = new NpgsqlConnection(connStr);
            string sql = "DELETE FROM developer WHERE id_dev=@id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
            LoadData();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private async void btnAPI_Click(object? sender, EventArgs e)
    {
        try
        {
            string json = await http.GetStringAsync("https://jsonplaceholder.typicode.com/users/1");
            using var doc = JsonDocument.Parse(json);
            var user = doc.RootElement;
            string nama = user.GetProperty("name").GetString() ?? "";
            string email = user.GetProperty("email").GetString() ?? "";
            tbNama.Text = nama;
            MessageBox.Show($"{nama}\n{email}");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void lblJudul_Click(object sender, EventArgs e)
    {

    }

    private void lblDaftar_Click(object sender, EventArgs e)
    {

    }

    private void lblNama_Click(object sender, EventArgs e)
    {

    }

    private void groupBox3_Enter(object sender, EventArgs e)
    {

    }

    private void groupBox1_Enter(object sender, EventArgs e)
    {

    }
}