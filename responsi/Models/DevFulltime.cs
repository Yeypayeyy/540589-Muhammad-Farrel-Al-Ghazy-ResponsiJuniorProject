namespace responsi.Models
{
    public class DevFulltime : Developer
    {
        public override string StatusKontrak
        {
            get { return "Fulltime"; }
        }

        // gaji pokok + bonus fitur - potongan bug
        public override int HitungGaji()
        {
            return 8000000 + (FiturSelesai * 20000) - (JumlahBug * 5000);
        }
    }
}
