namespace klasa
{
    internal class Program
    {
        protected class  Klasy
        {
            public int liczba { get; set; }
            public Klasy(int liczba)
            {
                this.liczba = liczba;
            }
        }
        protected class  Wycieczka
        {
            public int zespol { get; set; }
            public int ilosc1 { get; set; }
            public int ilosc2 { get; set; }
            public Wycieczka(Klasy k1 , Klasy k2)
            {
                ilosc1 = k1.liczba;
                ilosc2 = k2.liczba;
                zespol = NWD(k1, k2);
                    
            }
             public int NWD(Klasy a, Klasy b)
            {
                while (b.liczba != 0)
                {
                    int temp = b.liczba;
                    b.liczba = a.liczba % b.liczba;
                    a.liczba = temp;
                }
                return a.liczba;
            }
            public void WyswietlWycieczke()
            {
                Console.WriteLine("=== ORGANIZATOR WYCIECZKI === ");
                Console.WriteLine($"Liczba uczniów w klasie 1: {ilosc1}");
                Console.WriteLine($"Liczba uczniów w klasie 2: {ilosc2}");
                Console.WriteLine($"Największa wspólna liczba uczniów w grupach: {zespol}");
                Console.WriteLine($"Liczba grup w klasie 1: {ilosc1 / zespol}");
                Console.WriteLine($"Liczba grup w klasie 2: {ilosc2 / zespol}");
            }



            
        }
        static void Main(string[] args)
        {
            Klasy k1 = new Klasy(48);
            Klasy k2 = new Klasy(18);
              Wycieczka w = new Wycieczka(k1, k2);
           w.WyswietlWycieczke();
        }
    }
}
