namespace responsi.Models
{
    // data proyek sudah fixed, jadi cuma bisa dibaca
    public class Proyek
    {
        private int _idProyek;
        private string _namaProyek;

        public Proyek(int idProyek, string namaProyek)
        {
            _idProyek = idProyek;
            _namaProyek = namaProyek;
        }

        public int IdProyek
        {
            get { return _idProyek; }
        }

        public string NamaProyek
        {
            get { return _namaProyek; }
        }
    }
}
