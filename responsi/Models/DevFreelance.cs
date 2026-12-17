namespace responsi.Models
{
    // freelance tidak punya gaji pokok, dibayar per fitur sesuai skornya
    public class DevFreelance : Developer
    {
        public override string StatusKontrak
        {
            get { return "Freelance"; }
        }

        // skor = 100 x (1 - (2 x bug) / (3 x fitur))
        public override double HitungSkor()
        {
            // belum ada fitur yang selesai, biar tidak dibagi 0
            if (FiturSelesai == 0)
                return 0;

            return 100 - (200.0 * JumlahBug) / (3 * FiturSelesai);
        }

        public override decimal HitungGaji()
        {
            double skor = HitungSkor();

            if (skor >= 80)
                return 500000 * FiturSelesai;
            else if (skor >= 50)
                return 400000 * FiturSelesai;
            else
                return 250000 * FiturSelesai;
        }
    }
}
