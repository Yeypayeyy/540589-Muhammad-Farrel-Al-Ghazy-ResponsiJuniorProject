namespace responsi.Models
{
    public class DevFulltime : Developer
    {
        private const decimal GajiPokok = 5000000;

        public override string StatusKontrak
        {
            get { return "Fulltime"; }
        }

        // skor = 10 x fitur - 5 x bug
        public override double HitungSkor()
        {
            return 10 * FiturSelesai - 5 * JumlahBug;
        }

        // total gaji = gaji pokok + skor x 20.000
        public override decimal HitungGaji()
        {
            decimal gaji = GajiPokok + (decimal)HitungSkor() * 20000;

            // skor bisa minus kalau bug-nya banyak, gajinya jangan sampai ikut minus
            if (gaji < 0)
                gaji = 0;
            return gaji;
        }
    }
}
