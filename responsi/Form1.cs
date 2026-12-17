using Npgsql;
using responsi.Models;
using System.Data;

namespace responsi
{
    public partial class Form1 : Form
    {
        // ganti password sesuai postgres masing-masing
        private string connstring = "Host=localhost;Port=5432;Username=postgres;Password=;Database=responsi-junpro";
        private NpgsqlConnection conn;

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
                string sql = "select id_proyek, nama_proyek from proyek order by id_proyek";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                NpgsqlDataReader reader = cmd.ExecuteReader();

                List<Proyek> daftarProyek = new List<Proyek>();
                while (reader.Read())
                {
                    daftarProyek.Add(new Proyek(reader.GetInt32(0), reader.GetString(1)));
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

        // READ
        private void LoadData()
        {
            try
            {
                conn.Open();
                NpgsqlCommand cmd = new NpgsqlCommand("select * from dev_select()", conn);
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvData.DataSource = dt;

                dgvData.Columns["id_dev"].Visible = false;
                dgvData.Columns["id_proyek"].Visible = false;
                dgvData.Columns["nama_dev"].HeaderText = "Nama Developer";
                dgvData.Columns["status_kontrak"].HeaderText = "Status Kontrak";
                dgvData.Columns["nama_proyek"].HeaderText = "Nama Proyek";
                dgvData.Columns["fitur_selesai"].HeaderText = "Fitur Selesai";
                dgvData.Columns["jumlah_bug"].HeaderText = "Jumlah Bug";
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

        // ambil inputan form, class-nya tergantung status kontrak
        private Developer AmbilInput()
        {
            if (cmbProyek.SelectedValue == null)
                throw new Exception("Proyek belum dipilih");

            Developer dev;
            if (cmbStatus.Text == "Fulltime")
                dev = new DevFulltime();
            else
                dev = new DevFreelance();

            dev.Nama = txtNama.Text;
            dev.IdProyek = (int)cmbProyek.SelectedValue;
            dev.FiturSelesai = (int)nudFitur.Value;
            dev.JumlahBug = (int)nudBug.Value;
            return dev;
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
                string sql = "select dev_insert(@id_proyek, @nama, @status, @fitur, @bug)";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                IsiParameter(cmd, dev);
                int hasil = Convert.ToInt32(cmd.ExecuteScalar());
                conn.Close();

                if (hasil == 1)
                {
                    TampilInfo("Data developer berhasil ditambahkan\nGaji: Rp " + dev.HitungGaji().ToString("N0"));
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
                string sql = "select dev_update(@id, @id_proyek, @nama, @status, @fitur, @bug)";
                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("id", idDipilih);
                IsiParameter(cmd, dev);
                int hasil = Convert.ToInt32(cmd.ExecuteScalar());
                conn.Close();

                if (hasil == 1)
                    TampilInfo("Data developer berhasil diupdate\nGaji: Rp " + dev.HitungGaji().ToString("N0"));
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
