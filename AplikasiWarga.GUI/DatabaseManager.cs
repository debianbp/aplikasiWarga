using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace AplikasiWarga.GUI;

public class DatabaseManager
{
    private readonly string dbPath;

    public DatabaseManager()
    {
        string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
        string dataFolder = Path.Combine(appDirectory, "Data");

        if (!Directory.Exists(dataFolder))
        {
            Directory.CreateDirectory(dataFolder);
        }

        dbPath = Path.Combine(dataFolder, "warga.db");
        InitializeDatabase();
    }

    public SQLiteConnection GetConnection()
    {
        return new SQLiteConnection($"Data Source={dbPath};Version=3;");
    }

    private void InitializeDatabase()
    {
        if (!File.Exists(dbPath))
        {
            SQLiteConnection.CreateFile(dbPath);
        }

        using var conn = GetConnection();
        try
        {
            conn.Open();
            string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS Warga (
                        NIK TEXT PRIMARY KEY UNIQUE NOT NULL,
                        NamaLengkap TEXT NOT NULL,
                        TanggalLahir TEXT,
                        JenisKelamin TEXT NOT NULL,
                        Alamat TEXT,
                        Pekerjaan TEXT,
                        StatusPerkawinan TEXT
                    );";

            using var cmd = new SQLiteCommand(createTableQuery, conn);
            cmd.ExecuteNonQuery();

            string createTableIuranQuery = @"
                    CREATE TABLE IF NOT EXISTS IuranRutin (
                        IdIuran INTEGER PRIMARY KEY AUTOINCREMENT,
                        NIK_Warga TEXT NOT NULL,
                        TanggalIuran TEXT NOT NULL,
                        Jumlah INTEGER NOT NULL,
                        Keterangan TEXT,
                        FOREIGN KEY(NIK_Warga) REFERENCES Warga(NIK) ON DELETE CASCADE
                    );";
            using (SQLiteCommand cmdIuran = new SQLiteCommand(createTableIuranQuery, conn))
                cmdIuran.ExecuteNonQuery();

            string createTableKegiatanQuery = @"
                    CREATE TABLE IF NOT EXISTS KegiatanRutin (
                        IdKegiatan INTEGER PRIMARY KEY AUTOINCREMENT,
                        NIK_Warga TEXT NOT NULL,
                        NamaKegiatan TEXT NOT NULL,
                        TanggalKegiatan TEXT NOT NULL,
                        Keterangan TEXT,
                        FOREIGN KEY(NIK_Warga) REFERENCES Warga(NIK) ON DELETE CASCADE
                    );";
            using (SQLiteCommand cmdKegiatan = new SQLiteCommand(createTableKegiatanQuery, conn))
                cmdKegiatan.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Error saat inisialisasi database: {ex.Message}",
                "Error Database",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
    public bool SaveWarga(string nik, string namaLengkap, DateTime tanggalLahir,
    string jenisKelamin, string alamat, string pekerjaan, string statusPerkawinan)
    {
        using var conn = GetConnection();
        try
        {
            conn.Open();
            string insertQuery = @"
                INSERT OR REPLACE INTO Warga (NIK, NamaLengkap, TanggalLahir, JenisKelamin, 
                    Alamat, Pekerjaan, StatusPerkawinan)
                VALUES (@NIK, @NamaLengkap, @TanggalLahir, @JenisKelamin, 
                    @Alamat, @Pekerjaan, @StatusPerkawinan)";

            using var cmd = new SQLiteCommand(insertQuery, conn);
            cmd.Parameters.AddWithValue("@NIK", nik);
            cmd.Parameters.AddWithValue("@NamaLengkap", namaLengkap);
            cmd.Parameters.AddWithValue("@TanggalLahir", tanggalLahir.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@JenisKelamin", jenisKelamin);
            cmd.Parameters.AddWithValue("@Alamat", alamat);
            cmd.Parameters.AddWithValue("@Pekerjaan", pekerjaan);
            cmd.Parameters.AddWithValue("@StatusPerkawinan", statusPerkawinan);

            return cmd.ExecuteNonQuery() > 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saat menyimpan data: {ex.Message}",
                "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    public bool UpdateWarga(string nik, string namaLengkap, DateTime tanggalLahir,
        string jenisKelamin, string alamat, string pekerjaan, string statusPerkawinan)
    {
        using var conn = GetConnection();
        try
        {
            conn.Open();
            string updateQuery = @"
                UPDATE Warga 
                SET NamaLengkap = @NamaLengkap,
                    TanggalLahir = @TanggalLahir,
                    JenisKelamin = @JenisKelamin,
                    Alamat = @Alamat,
                    Pekerjaan = @Pekerjaan,
                    StatusPerkawinan = @StatusPerkawinan
                WHERE NIK = @NIK";

            using var cmd = new SQLiteCommand(updateQuery, conn);
            cmd.Parameters.AddWithValue("@NIK", nik);
            cmd.Parameters.AddWithValue("@NamaLengkap", namaLengkap);
            cmd.Parameters.AddWithValue("@TanggalLahir", tanggalLahir.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@JenisKelamin", jenisKelamin);
            cmd.Parameters.AddWithValue("@Alamat", alamat);
            cmd.Parameters.AddWithValue("@Pekerjaan", pekerjaan);
            cmd.Parameters.AddWithValue("@StatusPerkawinan", statusPerkawinan);

            return cmd.ExecuteNonQuery() > 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saat mengupdate data: {ex.Message}",
                "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    public bool DeleteWarga(string nik)
    {
        using var conn = GetConnection();
        try
        {
            conn.Open();
            string deleteQuery = "DELETE FROM Warga WHERE NIK = @NIK";

            using var cmd = new SQLiteCommand(deleteQuery, conn);
            cmd.Parameters.AddWithValue("@NIK", nik);

            return cmd.ExecuteNonQuery() > 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saat menghapus data: {ex.Message}",
                "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    public DataRow GetWargaByNIK(string nik)
    {
        using var conn = GetConnection();
        try
        {
            conn.Open();
            string selectQuery = "SELECT * FROM Warga WHERE NIK = @NIK";

            using var cmd = new SQLiteCommand(selectQuery, conn);
            cmd.Parameters.AddWithValue("@NIK", nik);

            using var adapter = new SQLiteDataAdapter(cmd);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);

            return dataTable.Rows.Count > 0 ? dataTable.Rows[0] : null;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saat mengambil data: {ex.Message}",
                "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return null;
        }
    }

    public DataTable GetAllWarga()
    {
        var dataTable = new DataTable();
        using var conn = GetConnection();
        try
        {
            conn.Open();
            string selectQuery = "SELECT * FROM Warga ORDER BY NamaLengkap";

            using var cmd = new SQLiteCommand(selectQuery, conn);
            using var adapter = new SQLiteDataAdapter(cmd);
            adapter.Fill(dataTable);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saat mengambil data: {ex.Message}",
                "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return dataTable;
    }

    public bool IsNIKExists(string nik)
    {
        using var conn = GetConnection();
        try
        {
            conn.Open();
            string checkQuery = "SELECT COUNT(1) FROM Warga WHERE NIK = @NIK";

            using var cmd = new SQLiteCommand(checkQuery, conn);
            cmd.Parameters.AddWithValue("@NIK", nik);

            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saat memeriksa NIK: {ex.Message}",
                "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    public bool SaveIuran(int idIuran, string nikWarga, DateTime tanggalIuran, int jumlah, string keterangan)
    {
        using (SQLiteConnection conn = GetConnection())
        {
            try
            {
                conn.Open();
                string query;
                if (idIuran == 0) // Jika idIuran 0, berarti ini data baru (INSERT)
                {
                    query = @"
INSERT INTO IuranRutin (NIK_Warga, TanggalIuran, Jumlah, Keterangan)
VALUES (@nikWarga, @tanggalIuran, @jumlah, @keterangan);";
                }
                else // Jika idIuran > 0, berarti ini data lama (UPDATE)
                {
                    query = @"
UPDATE IuranRutin SET NIK_Warga = @nikWarga, TanggalIuran = @tanggalIuran, Jumlah =
@jumlah, Keterangan = @keterangan
WHERE IdIuran = @idIuran;";
                }
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    if (idIuran != 0)
                    {
                        cmd.Parameters.AddWithValue("@idIuran", idIuran);
                    }
                    cmd.Parameters.AddWithValue("@nikWarga", nikWarga);
                    cmd.Parameters.AddWithValue("@tanggalIuran", tanggalIuran.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@jumlah", jumlah);
                    cmd.Parameters.AddWithValue("@keterangan", keterangan);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error saat menyimpan iuran: {ex.Message}", "Error Database", System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }
    }
    // READ: Mengambil semua data iuran
    public DataTable GetAllIuran()
    {
        DataTable dt = new DataTable();
        using (SQLiteConnection conn = GetConnection())
        {
            try
            {
                conn.Open();
                string query = @"
SELECT i.IdIuran, i.NIK_Warga, w.NamaLengkap, i.TanggalIuran, i.Jumlah, i.Keterangan
FROM IuranRutin i
JOIN Warga w ON i.NIK_Warga = w.NIK
ORDER BY i.TanggalIuran DESC;";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error saat mengambil data iuran: {ex.Message}",
                "Error Database", System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Error);
            }
        }
        return dt;
    }
    // DELETE: Menghapus data iuran
    public bool DeleteIuran(int idIuran)
    {
        using (SQLiteConnection conn = GetConnection())
        {
            try
            {
                conn.Open();
                string query = "DELETE FROM IuranRutin WHERE IdIuran = @idIuran;";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@idIuran", idIuran);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error saat menghapus iuran: {ex.Message}", "Error Database", System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }
    }

    public bool SaveKegiatan(int idKegiatan, string nikWarga, string namaKegiatan, DateTime tanggalKegiatan, string keterangan)
    {
        using (SQLiteConnection conn = GetConnection())
        {
            try
            {
                conn.Open();
                string query;
                if (idKegiatan == 0) // Jika idKegiatan 0, berarti ini data baru (INSERT)
                {
                    query = @"
INSERT INTO KegiatanRutin (NIK_Warga, NamaKegiatan, TanggalKegiatan, Keterangan)
VALUES (@nikWarga, @namaKegiatan, @tanggalKegiatan, @keterangan);";
                }
                else // Jika idKegiatan > 0, berarti ini data lama (UPDATE)
                {
                    query = @"
UPDATE KegiatanRutin SET NIK_Warga = @nikWarga, NamaKegiatan = @namaKegiatan, TanggalKegiatan = @tanggalKegiatan, Keterangan = @keterangan
WHERE IdKegiatan = @idKegiatan;";
                }
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    if (idKegiatan != 0)
                    {
                        cmd.Parameters.AddWithValue("@idKegiatan", idKegiatan);
                    }
                    cmd.Parameters.AddWithValue("@nikWarga", nikWarga);
                    cmd.Parameters.AddWithValue("@namaKegiatan", namaKegiatan);
                    cmd.Parameters.AddWithValue("@tanggalKegiatan", tanggalKegiatan.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@keterangan", keterangan);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error saat menyimpan kegiatan: {ex.Message}", "Error Database", System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }
    }

    // READ: Mengambil semua data kegiatan
    public DataTable GetAllKegiatan()
    {
        DataTable dt = new DataTable();
        using (SQLiteConnection conn = GetConnection())
        {
            try
            {
                conn.Open();
                string query = @"
SELECT k.IdKegiatan, k.NIK_Warga, w.NamaLengkap, k.NamaKegiatan, k.TanggalKegiatan, k.Keterangan
FROM KegiatanRutin k
JOIN Warga w ON k.NIK_Warga = w.NIK
ORDER BY k.TanggalKegiatan DESC;";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error saat mengambil data kegiatan: {ex.Message}",
                "Error Database", System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Error);
            }
        }
        return dt;
    }

    // DELETE: Menghapus data kegiatan
    public bool DeleteKegiatan(int idKegiatan)
    {
        using (SQLiteConnection conn = GetConnection())
        {
            try
            {
                conn.Open();
                string query = "DELETE FROM KegiatanRutin WHERE IdKegiatan = @idKegiatan;";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@idKegiatan", idKegiatan);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error saat menghapus kegiatan: {ex.Message}", "Error Database", System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }
    }

    internal List<Tuple<string, string>> GetWargaForComboBox()
    {
        var wargaList = new List<Tuple<string, string>>();
        using var conn = GetConnection();
        try
        {
            conn.Open();
            string selectQuery = "SELECT NIK, NamaLengkap FROM Warga ORDER BY NamaLengkap";

            using var cmd = new SQLiteCommand(selectQuery, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                string nik = reader["NIK"].ToString();
                string namaLengkap = reader["NamaLengkap"].ToString();
                wargaList.Add(new Tuple<string, string>(nik, namaLengkap));
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saat mengambil data warga: {ex.Message}",
                "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return wargaList;
    }
}