namespace ZamowieniaZadanie
{
    enum statusy { 
        PRZYJETE, 
        W_TRAKCIE_PRZYGOTOWANIA, 
        GOTOWE_DO_ODBIORU
    }
    class Zamowienia
    {
        private string nazwaDania;
        private double cena;
        private statusy status;

        public Zamowienia(string nazwaDania, double cena, statusy status)
        {
            this.nazwaDania = nazwaDania;
            this.cena = cena;
            this.status = status;
        }

        public void zmienStatus(statusy nowyStatus)
        {
            if(this.status != nowyStatus)
            {
                this.status = nowyStatus;
                Console.WriteLine("Ustawiono nowy status");
            }
            else
            {
                Console.WriteLine("Podano taki sam status");
            }
        }

        public void wyswietlZamowienie()
        {
            Console.WriteLine($"Nazwa dania: {this.nazwaDania}");
            Console.WriteLine($"Cena: {this.cena}zł");
            Console.WriteLine($"Status: {this.status}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Zamowienia zamowienie1 = new Zamowienia("Smalec z olejem", 67, statusy.PRZYJETE);
            zamowienie1.zmienStatus(statusy.PRZYJETE);
            zamowienie1.zmienStatus(statusy.GOTOWE_DO_ODBIORU);

            zamowienie1.wyswietlZamowienie();
        }
    }
}
