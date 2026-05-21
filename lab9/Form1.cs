using System.Data;
using Microsoft.Data.Sqlite;

namespace lab9
{
    public partial class Form1 : Form
    {
        private const string DbFile = "formularz.db";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            EnsureDatabase();
            LoadEntriesToList();
        }

        private void EnsureDatabase()
        {
            using var conn = new SqliteConnection($"Data Source={DbFile}");
            conn.Open();
            using var cmd = conn.CreateCommand();
            // Ensure table exists (initial creation or existing)
            cmd.CommandText = @"CREATE TABLE IF NOT EXISTS entries (
                                id INTEGER PRIMARY KEY AUTOINCREMENT,
                                form_name TEXT,
                                f1 TEXT, f2 TEXT, f3 TEXT, f4 TEXT, f5 TEXT,
                                f6 TEXT, f7 TEXT, f8 TEXT, f9 TEXT, f10 TEXT,
                                f11 TEXT, f12 TEXT, f13 TEXT, f14 TEXT, f15 TEXT,
                                created_at TEXT
                                );";
            cmd.ExecuteNonQuery();

            // Migration: if the existing table was created without form_name column, add it
            using var check = conn.CreateCommand();
            check.CommandText = "PRAGMA table_info(entries);";
            using var reader = check.ExecuteReader();
            bool hasFormName = false;
            while (reader.Read())
            {
                // PRAGMA table_info returns: cid, name, type, notnull, dflt_value, pk
                var colName = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                if (string.Equals(colName, "form_name", StringComparison.OrdinalIgnoreCase))
                {
                    hasFormName = true;
                    break;
                }
            }
            reader.Close();
            if (!hasFormName)
            {
                using var alter = conn.CreateCommand();
                alter.CommandText = "ALTER TABLE entries ADD COLUMN form_name TEXT;";
                alter.ExecuteNonQuery();
            }
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            var values = new string[15];
            for (int i = 0; i < 15; i++)
                values[i] = fieldTextBoxes[i].Text;

            using var conn = new SqliteConnection($"Data Source={DbFile}");
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO entries (form_name,f1,f2,f3,f4,f5,f6,f7,f8,f9,f10,f11,f12,f13,f14,f15,created_at)
                                VALUES ($formName,$v1,$v2,$v3,$v4,$v5,$v6,$v7,$v8,$v9,$v10,$v11,$v12,$v13,$v14,$v15,$now);";
            cmd.Parameters.AddWithValue("$formName", txtFormName.Text ?? string.Empty);
            for (int i = 0; i < 15; i++)
                cmd.Parameters.AddWithValue("$v" + (i + 1), values[i] ?? string.Empty);
            cmd.Parameters.AddWithValue("$now", DateTime.Now.ToString("s"));
            cmd.ExecuteNonQuery();

            LoadEntriesToList();
            MessageBox.Show("Wpis zapisany.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadEntriesToList()
        {
            lstEntries.Items.Clear();
            using var conn = new SqliteConnection($"Data Source={DbFile}");
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id, created_at, form_name, f1 FROM entries ORDER BY id DESC";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var id = reader.GetInt64(0);
                var created = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                var formName = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
                var f1 = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                lstEntries.Items.Add(new ListItem { Id = id, Display = $"{id}: {created} - {formName} - {f1}" });
            }
        }

        private void btnLoad_Click(object? sender, EventArgs e)
        {
            LoadEntriesToList();
        }

        private void lstEntries_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstEntries.SelectedItem is not ListItem item)
                return;

            using var conn = new SqliteConnection($"Data Source={DbFile}");
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT form_name,f1,f2,f3,f4,f5,f6,f7,f8,f9,f10,f11,f12,f13,f14,f15 FROM entries WHERE id = $id";
            cmd.Parameters.AddWithValue("$id", item.Id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                txtFormName.Text = reader.IsDBNull(0) ? string.Empty : reader.GetString(0);
                for (int i = 0; i < 15; i++)
                {
                    // reader index offset by 1 because form_name is at index 0
                    fieldTextBoxes[i].Text = reader.IsDBNull(i + 1) ? string.Empty : reader.GetString(i + 1);
                }
            }
        }

        private class ListItem
        {
            public long Id { get; set; }
            public string Display { get; set; } = string.Empty;
            public override string ToString() => Display;
        }
    }
}
