using Npgsql;
using responsi.Models;
using System.Data;
using System.Globalization;

namespace responsi
{
    public partial class Form1 : Form
    {
        // ganti password sesuai postgres masing-masing
        private string connstring = "Host=localhost;Port=5432;Username=postgres;Password=;Database=responsi-junpro";
        private NpgsqlConnection conn;

        // format angka Indonesia, contoh: 5.000.000
        private CultureInfo indo = new CultureInfo("id-ID");

        // data yang lagi dipilih di tabel, 0 = belum ada yang dipilih
        private int idDipilih = 0;
        private string namaDipilih = "";

        public Form1()
        {
            InitializeComponent();
            conn = new NpgsqlConnection(connstring);
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            cmbStatus.Items.Add("Fulltime");
            cmbStatus.Items.Add("Freelance");

            LoadProyek();
            LoadData();
            Bersihkan();
        }

        // isi dropdown proyek dari database
        private void LoadProyek()
        {
            try
            {
                conn.Open();
                string sql = "select * from proyek_select()";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                NpgsqlDataReader reader = cmd.ExecuteReader();

                List<Proyek> daftarProyek = new List<Proyek>();
                while (reader.Read())
                {
                    daftarProyek.Add(new Proyek(reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2)));
                }

                cmbProyek.DisplayMember = "NamaProyek";
                cmbProyek.ValueMember = "IdProyek";
                cmbProyek.DataSource = daftarProyek;
            }
            catch (Exception ex)
            {
                TampilError("Gagal memuat proyek", ex);
            }
            finally
            {
                conn.Close();
            }
        }

        // ambil data dari database, skor dan total gaji dihitung di sini (tidak disimpan di database)
        // koneksinya harus sudah dibuka dulu
        private DataTable AmbilData()
        {
            NpgsqlCommand cmd = new NpgsqlCommand("select * from dev_select()", conn);
            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());

            dt.Columns.Add("skor", typeof(double));
            dt.Columns.Add("total_gaji", typeof(decimal));
            foreach (DataRow row in dt.Rows)
            {
                // polymorphism: rumus yang dipakai ngikut class aslinya
                Developer dev = BuatDeveloper(row["status_kontrak"].ToString());
                dev.FiturSelesai = (int)row["fitur_selesai"];
                dev.JumlahBug = (int)row["jumlah_bug"];
                row["skor"] = dev.HitungSkor();
                row["total_gaji"] = dev.HitungGaji();
            }
            return dt;
        }

        // READ
        private void LoadData()
        {
            try
            {
                conn.Open();
                dgvData.DataSource = AmbilData();

                dgvData.Columns["id_dev"].Visible = false;
                dgvData.Columns["id_proyek"].Visible = false;
                dgvData.Columns["nama_dev"].HeaderText = "Nama Developer";
                dgvData.Columns["status_kontrak"].HeaderText = "Status Kontrak";
                dgvData.Columns["nama_proyek"].HeaderText = "Nama Proyek";
                dgvData.Columns["fitur_selesai"].HeaderText = "Fitur Selesai";
                dgvData.Columns["jumlah_bug"].HeaderText = "Jumlah Bug";
                dgvData.Columns["skor"].HeaderText = "Skor";
                dgvData.Columns["total_gaji"].HeaderText = "Total Gaji (Rp)";
                dgvData.Columns["skor"].DefaultCellStyle.Format = "0.##";
                dgvData.Columns["skor"].DefaultCellStyle.FormatProvider = indo;
                dgvData.Columns["total_gaji"].DefaultCellStyle.Format = "N0";
                dgvData.Columns["total_gaji"].DefaultCellStyle.FormatProvider = indo;
                dgvData.Columns["nama_proyek"].FillWeight = 160; // biar nama proyek tidak kepotong
            }
            catch (Exception ex)
            {
                TampilError("Gagal memuat data", ex);
            }
            finally
            {
                conn.Close();
            }
        }

        private Developer BuatDeveloper(string? status)
        {
            if (status == "Fulltime")
                return new DevFulltime();
            else
                return new DevFreelance();
        }

        // ambil inputan form, class-nya tergantung status kontrak
        private Developer AmbilInput()
        {
            if (cmbProyek.SelectedValue == null)
                throw new Exception("Proyek belum dipilih");

            Developer dev = BuatDeveloper(cmbStatus.Text);
            dev.Nama = txtNama.Text;
            dev.IdProyek = (int)cmbProyek.SelectedValue;
            dev.FiturSelesai = (int)nudFitur.Value;
            dev.JumlahBug = (int)nudBug.Value;
            return dev;
        }

        // total gaji semua developer di satu proyek tidak boleh lebih dari budget-nya
        // idDev diisi waktu update supaya gaji lamanya tidak ikut dihitung, kalau insert isi 0
        private void CekBudget(Developer dev, int idDev)
        {
            Proyek proyek = (Proyek)cmbProyek.SelectedItem!;

            decimal terpakai = 0;
            foreach (DataRow row in AmbilData().Rows)
            {
                if ((int)row["id_proyek"] == proyek.IdProyek && (int)row["id_dev"] != idDev)
                    terpakai += (decimal)row["total_gaji"];
            }

            if (terpakai + dev.HitungGaji() > proyek.Budget)
            {
                throw new Exception("Budget proyek " + proyek.NamaProyek + " tidak cukup"
                    + "\nBudget: Rp " + proyek.Budget.ToString("N0", indo)
                    + "\nSudah terpakai: Rp " + terpakai.ToString("N0", indo)
                    + "\nGaji developer ini: Rp " + dev.HitungGaji().ToString("N0", indo));
            }
        }

        // parameter yang sama-sama dipakai insert dan update
        private void IsiParameter(NpgsqlCommand cmd, Developer dev)
        {
            cmd.Parameters.AddWithValue("id_proyek", dev.IdProyek);
            cmd.Parameters.AddWithValue("nama", dev.Nama);
            cmd.Parameters.AddWithValue("status", dev.StatusKontrak);
            cmd.Parameters.AddWithValue("fitur", dev.FiturSelesai);
            cmd.Parameters.AddWithValue("bug", dev.JumlahBug);
        }

        private void Bersihkan()
        {
            idDipilih = 0;
            namaDipilih = "";
            txtNama.Text = "";
            nudFitur.Value = 0;
            nudBug.Value = 0;
            cmbStatus.SelectedIndex = 0;
            if (cmbProyek.Items.Count > 0)
                cmbProyek.SelectedIndex = 0;
            dgvData.ClearSelection();
        }

        private void TampilError(string judul, Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message, judul, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void TampilInfo(string pesan)
        {
            MessageBox.Show(pesan, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // CREATE
        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                Developer dev = AmbilInput();

                conn.Open();
                CekBudget(dev, 0);
                string sql = "select dev_insert(@id_proyek, @nama, @status, @fitur, @bug)";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                IsiParameter(cmd, dev);
                int hasil = Convert.ToInt32(cmd.ExecuteScalar());
                conn.Close();

                if (hasil == 1)
                {
                    TampilInfo("Data developer berhasil ditambahkan\nTotal gaji: Rp " + dev.HitungGaji().ToString("N0", indo));
                    LoadData();
                    Bersihkan();
                }
            }
            catch (Exception ex)
            {
                TampilError("Insert gagal", ex);
            }
            finally
            {
                conn.Close();
            }
        }

        // UPDATE
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (idDipilih == 0)
            {
                TampilInfo("Pilih dulu baris data yang mau diupdate");
                return;
            }

            try
            {
                Developer dev = AmbilInput();

                conn.Open();
                CekBudget(dev, idDipilih);
                string sql = "select dev_update(@id, @id_proyek, @nama, @status, @fitur, @bug)";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("id", idDipilih);
                IsiParameter(cmd, dev);
                int hasil = Convert.ToInt32(cmd.ExecuteScalar());
                conn.Close();

                if (hasil == 1)
                    TampilInfo("Data developer berhasil diupdate\nTotal gaji: Rp " + dev.HitungGaji().ToString("N0", indo));
                else
                    TampilInfo("Datanya sudah tidak ada di database");
                LoadData();
                Bersihkan();
            }
            catch (Exception ex)
            {
                TampilError("Update gagal", ex);
            }
            finally
            {
                conn.Close();
            }
        }

        // DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (idDipilih == 0)
            {
                TampilInfo("Pilih dulu baris data yang mau dihapus");
                return;
            }

            DialogResult jawaban = MessageBox.Show("Yakin mau hapus data " + namaDipilih + "?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (jawaban != DialogResult.Yes)
                return;

            try
            {
                conn.Open();
                NpgsqlCommand cmd = new NpgsqlCommand("select dev_delete(@id)", conn);
                cmd.Parameters.AddWithValue("id", idDipilih);
                int hasil = Convert.ToInt32(cmd.ExecuteScalar());
                conn.Close();

                if (hasil == 1)
                    TampilInfo("Data developer berhasil dihapus");
                else
                    TampilInfo("Datanya sudah tidak ada di database");
                LoadData();
                Bersihkan();
            }
            catch (Exception ex)
            {
                TampilError("Delete gagal", ex);
            }
            finally
            {
                conn.Close();
            }
        }

        // klik baris tabel -> datanya masuk ke form
        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // yang diklik header

            DataGridViewRow baris = dgvData.Rows[e.RowIndex];
            idDipilih = (int)baris.Cells["id_dev"].Value;
            namaDipilih = baris.Cells["nama_dev"].Value.ToString() ?? "";

            txtNama.Text = namaDipilih;
            cmbProyek.SelectedValue = baris.Cells["id_proyek"].Value;
            cmbStatus.Text = baris.Cells["status_kontrak"].Value.ToString();
            nudFitur.Value = (int)baris.Cells["fitur_selesai"].Value;
            nudBug.Value = (int)baris.Cells["jumlah_bug"].Value;
        }
    }
}
