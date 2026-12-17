namespace responsi.Models
{
    public class DevFreelance : Developer
    {
        public override string StatusKontrak
        {
            get { return "Freelance"; }
        }

        // freelance tidak punya gaji pokok, dibayar per fitur
        public override int HitungGaji()
        {
            int gaji = (FiturSelesai * 30000) - (JumlahBug * 10000);

            // kalau bug-nya kebanyakan, gajinya mentok di 0
            if (gaji < 0)
                gaji = 0;
            return gaji;
        }
    }
}
