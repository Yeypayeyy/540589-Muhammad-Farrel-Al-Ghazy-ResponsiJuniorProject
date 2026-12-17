namespace responsi.Models
{
    // class induk untuk DevFulltime dan DevFreelance
    // abstract, jadi tidak bisa langsung di-new
    public abstract class Developer
    {
        // enkapsulasi: field private, diakses lewat property
        private string _nama = "";
        private int _fiturSelesai;
        private int _jumlahBug;

        public int IdProyek { get; set; }

        public string Nama
        {
            get { return _nama; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Nama developer belum diisi");
                _nama = value.Trim();
            }
        }

        public int FiturSelesai
        {
            get { return _fiturSelesai; }
            set
            {
                if (value < 0)
                    throw new Exception("Fitur selesai tidak boleh minus");
                _fiturSelesai = value;
            }
        }

        public int JumlahBug
        {
            get { return _jumlahBug; }
            set
            {
                if (value < 0)
                    throw new Exception("Jumlah bug tidak boleh minus");
                _jumlahBug = value;
            }
        }

        // abstraction: ini isinya beda tiap status kontrak, jadi diisi di class anak
        public abstract string StatusKontrak { get; }
        public abstract double HitungSkor();
        public abstract decimal HitungGaji();
    }
}
