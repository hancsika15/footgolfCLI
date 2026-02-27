using footgolf;

internal class Program
{
    private static void Main(string[] args)
    {
        string path = "C:..\\..\\..\\src\\fob2016.txt";

        List<bajnoksagok> bajnoksag = new();
        
        using StreamReader sr = new StreamReader(path);
        while (!sr.EndOfStream)
        {
            string[] strings = sr.ReadLine().Split(';');
            bajnoksag.Add(new(
                nev: strings[0],
                nem: strings[1],
                egyesulet: strings[2],
                pontszamok: strings.Skip(3).Select(int.Parse).ToArray()
            ));
        }

        sr.Close();

        Console.WriteLine($"3. feladat: Versenyzők száma: {bajnoksag.Count()}");

        //4.feladat
        //Console.Write($"4.feladat: Nők száma: {bajnoksag.Where(n => n.nem == "Noi").Count()}");

        var f4 = (bajnoksag.Where(n => n.nem == "Noi").Count()*100.0/bajnoksag.Count);
        Console.WriteLine($"4.feladat: A női versenyzők aránya: {f4:F2}%");

        List<int> pontszamok = new();
        //5.feladat
        for (int i = 0; i < bajnoksag.Count; i++) {
        
            int eredmeny = OsszPontszam(bajnoksag[i].pontszamok);
            pontszamok.Add(eredmeny);

            //Console.WriteLine(eredmeny);
        }


        //6.feladat
        var f6 = bajnoksag.Select((b, index) => new { b.nev, b.egyesulet, Pontszam = pontszamok[index] })
                        .OrderByDescending(x => x.Pontszam)
                        .FirstOrDefault();
        Console.WriteLine($"6.feladat: A bajnok női versenyző\n\tNév: {f6.nev}\n\tEgyesület: {f6.egyesulet}\n\tÖsszpont: {f6.Pontszam}");

        //7.feladat
        using StreamWriter sw = new StreamWriter("C:..\\..\\..\\src\\osszpontFF.txt");
        var f7 = bajnoksag.Select((b, index) => new { b.nev, Pontszam = pontszamok[index] });
        foreach (var item in f7)
        {
            sw.WriteLine($"{item.nev};{item.Pontszam}");
        }

        //8.feladat
        Console.WriteLine("8.feladat: Egyesület statisztika:");
        var f8 = bajnoksag.Where(e => e.egyesulet != "n.a.")
                .GroupBy(e => e.egyesulet)
                .Where(csoport => csoport.Count() > 2)
                .Select(csoport => new
                {
                    Egyesulet = csoport.Key,
                    Letszam = csoport.Count()
                });
        foreach (var elem in f8)
        {
            Console.WriteLine($"{elem.Egyesulet} - {elem.Letszam} fő");
        }


    }

    static int OsszPontszam(int[] pontok)
    {
        // rendezés növekvő sorrendbe
        int[] rendezett = pontok.OrderBy(x => x).ToArray();

        // két legrosszabb
        int kieso1 = rendezett[0];
        int kieso2 = rendezett[1];

        // maradék 6 összegzése
        int osszeg = 0;
        for (int i = 2; i < 8; i++)
        {
            osszeg += rendezett[i];
        }

        // bónusz számítás
        if (kieso1 != 0) osszeg += 10;
        if (kieso2 != 0) osszeg += 10;

        return osszeg;
    }
}