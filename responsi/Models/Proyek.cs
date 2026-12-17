namespace responsi.Models
{
    // data proyek sudah fixed, jadi cuma bisa dibaca
    public class Proyek
    {
        private int _idProyek;
        private string _namaProyek;
        private int _budget;

        public Proyek(int idProyek, string namaProyek, int budget)
        {
            _idProyek = idProyek;
            _namaProyek = namaProyek;
            _budget = budget;
        }

        public int IdProyek
        {
            get { return _idProyek; }
        }

        public string NamaProyek
        {
            get { return _namaProyek; }
        }

        public int Budget
        {
            get { return _budget; }
        }
    }
}
