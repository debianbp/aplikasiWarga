using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
namespace AplikasiWarga.GUI;

public partial class frmKegiatanRutin : Form
{
    private DatabaseManager dbManager;
    private int selectedKegiatanId = 0;
    private ComboBox cmbWarga;
    private TextBox txtNamaKegiatan, txtKeterangan;
    private DateTimePicker dtpTanggalKegiatan;
    private Button btnSimpan, btnReset, btnHapus, btnUbah;
    private DataGridView dgvKegiatan;
    public frmKegiatanRutin()
    {
        dbManager = new DatabaseManager();
        BuildUI();
        LoadComboBoxWarga();
        LoadDataToGrid();
    }

    private void BuildUI()
    {
        // Konfigurasi Form
        this.Text = "Pencatatan Kegiatan Rutin Warga";
        this.Size = new Size(800, 600);
        this.StartPosition = FormStartPosition.CenterScreen;
        // Membuat GroupBox
        GroupBox grpKegiatan = new GroupBox();
        grpKegiatan.Text = "Input Kegiatan";
        grpKegiatan.Location = new Point(10, 10);
        grpKegiatan.Size = new Size(760, 180);
        this.Controls.Add(grpKegiatan);
        // --- Kontrol Input ---
        int startY = 25;
        int lblX = 15;
        int txtX = 180;
        int spacingY = 30;
        // NIK/Nama Warga
        AddLabel(grpKegiatan, "NIK/Nama Warga:", new Point(lblX, startY));
        cmbWarga = AddComboBox(grpKegiatan, new Point(txtX, startY));
        // Nama Kegiatan
        startY += spacingY;
        AddLabel(grpKegiatan, "Nama Kegiatan:", new Point(lblX, startY));
        txtNamaKegiatan = AddTextBox(grpKegiatan, new Point(txtX, startY));
        // Tanggal Kegiatan
        startY += spacingY;
        AddLabel(grpKegiatan, "Tanggal Kegiatan:", new Point(lblX, startY));
        dtpTanggalKegiatan = new DateTimePicker();
        dtpTanggalKegiatan.Location = new Point(txtX, startY);
        grpKegiatan.Controls.Add(dtpTanggalKegiatan);
        // Keterangan
        startY += spacingY;
        AddLabel(grpKegiatan, "Keterangan:", new Point(lblX, startY));
        txtKeterangan = AddTextBox(grpKegiatan, new Point(txtX, startY), true);
        txtKeterangan.Size = new Size(200, 50);
        // --- Tombol Aksi ---
        btnSimpan = AddButton("Simpan", new Point(10, 200), btnSimpan_Click);
        btnReset = AddButton("Reset Form", new Point(120, 200), btnReset_Click);
        btnHapus = AddButton("Hapus", new Point(230, 200), btnHapus_Click);
        btnUbah = AddButton("Ubah", new Point(340, 200), btnUbah_Click);

        // Set initial state - disable hapus and ubah buttons
        btnHapus.Enabled = false;
        btnUbah.Enabled = false;
        // --- DataGridView ---
        dgvKegiatan = new DataGridView();
        dgvKegiatan.Location = new Point(10, 240);
        dgvKegiatan.Size = new Size(760, 300);
        dgvKegiatan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left |
        AnchorStyles.Right;
        dgvKegiatan.ReadOnly = true;
        dgvKegiatan.AllowUserToAddRows = false;
        dgvKegiatan.CellClick += dgvKegiatan_CellClick;
        this.Controls.Add(dgvKegiatan);
    }
    // --- Metode Pembantu untuk membuat kontrol ---
    private Label AddLabel(Control parent, string text, Point location)
    {
        Label lbl = new Label();
        lbl.Text = text;
        lbl.Location = location;
        lbl.AutoSize = true;
        parent.Controls.Add(lbl);
        return lbl;
    }
    private TextBox AddTextBox(Control parent, Point location, bool multiLine = false)
    {
        TextBox txt = new TextBox();
        txt.Location = location;
        txt.Width = 200;
        if (multiLine)
        {
            txt.Multiline = true;
        }
        parent.Controls.Add(txt);
        return txt;
    }
    private ComboBox AddComboBox(Control parent, Point location)
    {
        ComboBox cmb = new ComboBox();
        cmb.Location = location;
        cmb.Width = 200;
        cmb.DropDownStyle = ComboBoxStyle.DropDownList;
        parent.Controls.Add(cmb);
        return cmb;
    }
    private Button AddButton(string text, Point location, EventHandler clickHandler)
    {
        Button btn = new Button();
        btn.Text = text;
        btn.Location = location;
        btn.Size = new Size(100, 35);
        btn.Click += clickHandler;
        this.Controls.Add(btn);
        return btn;
    }
    // --- Metode dan Event Handler ---
    private void LoadComboBoxWarga()
    {
        cmbWarga.Items.Clear();
        var wargaList = dbManager.GetWargaForComboBox();
        foreach (var warga in wargaList)
        {
            cmbWarga.Items.Add($"{warga.Item1} - {warga.Item2}");
        }
    }

    private void LoadDataToGrid()
    {
        DataTable dt = dbManager.GetAllKegiatan();
        dgvKegiatan.DataSource = dt;

        if (dgvKegiatan.Columns.Count > 0)
        {
            dgvKegiatan.Columns["IdKegiatan"].HeaderText = "ID";
            dgvKegiatan.Columns["NIK_Warga"].HeaderText = "NIK";
            dgvKegiatan.Columns["NamaLengkap"].HeaderText = "Nama Warga";
            dgvKegiatan.Columns["NamaKegiatan"].HeaderText = "Nama Kegiatan";
            dgvKegiatan.Columns["TanggalKegiatan"].HeaderText = "Tanggal";
            dgvKegiatan.Columns["Keterangan"].HeaderText = "Keterangan";

            dgvKegiatan.Columns["IdKegiatan"].Width = 50;
            dgvKegiatan.Columns["NIK_Warga"].Width = 100;
            dgvKegiatan.Columns["NamaLengkap"].Width = 150;
            dgvKegiatan.Columns["NamaKegiatan"].Width = 150;
            dgvKegiatan.Columns["TanggalKegiatan"].Width = 100;
            dgvKegiatan.Columns["Keterangan"].Width = 200;
        }
    }

    private void ResetForm()
    {
        selectedKegiatanId = 0;
        cmbWarga.SelectedIndex = -1;
        txtNamaKegiatan.Clear();
        txtKeterangan.Clear();
        dtpTanggalKegiatan.Value = DateTime.Now;
        btnSimpan.Text = "Simpan";
        btnUbah.Enabled = false;
        btnHapus.Enabled = false;
    }

    private void btnSimpan_Click(object sender, EventArgs e)
    {
        if (cmbWarga.SelectedIndex == -1)
        {
            MessageBox.Show("Pilih warga terlebih dahulu!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtNamaKegiatan.Text))
        {
            MessageBox.Show("Nama kegiatan harus diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string selectedWarga = cmbWarga.SelectedItem.ToString();
        string nikWarga = selectedWarga.Split(' ')[0];

        bool success = dbManager.SaveKegiatan(
            selectedKegiatanId,
            nikWarga,
            txtNamaKegiatan.Text,
            dtpTanggalKegiatan.Value,
            txtKeterangan.Text
        );

        if (success)
        {
            MessageBox.Show("Data kegiatan berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDataToGrid();
            ResetForm();
        }
    }

    private void btnReset_Click(object sender, EventArgs e)
    {
        ResetForm();
    }

    private void dgvKegiatan_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            DataGridViewRow row = dgvKegiatan.Rows[e.RowIndex];

            selectedKegiatanId = Convert.ToInt32(row.Cells["IdKegiatan"].Value);

            // Set combo box
            string nikWarga = row.Cells["NIK_Warga"].Value.ToString();
            string namaWarga = row.Cells["NamaLengkap"].Value.ToString();
            string comboText = $"{nikWarga} - {namaWarga}";

            for (int i = 0; i < cmbWarga.Items.Count; i++)
            {
                if (cmbWarga.Items[i].ToString() == comboText)
                {
                    cmbWarga.SelectedIndex = i;
                    break;
                }
            }

            txtNamaKegiatan.Text = row.Cells["NamaKegiatan"].Value.ToString();
            dtpTanggalKegiatan.Value = DateTime.Parse(row.Cells["TanggalKegiatan"].Value.ToString());
            txtKeterangan.Text = row.Cells["Keterangan"].Value?.ToString() ?? "";

            btnSimpan.Text = "Update";
            btnUbah.Enabled = true;
            btnHapus.Enabled = true;
        }
    }

    private void btnHapus_Click(object sender, EventArgs e)
    {
        if (selectedKegiatanId == 0)
        {
            MessageBox.Show("Pilih data kegiatan yang akan dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult result = MessageBox.Show("Apakah Anda yakin ingin menghapus data kegiatan ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            bool success = dbManager.DeleteKegiatan(selectedKegiatanId);
            if (success)
            {
                MessageBox.Show("Data kegiatan berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataToGrid();
                ResetForm();
            }
        }
    }

    private void btnUbah_Click(object sender, EventArgs e)
    {
        btnSimpan_Click(sender, e);
    }
}