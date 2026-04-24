using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Forgalom
{
    class Jeladas
    {
        public string Rendszam { get; set; }
        public int Ora { get; set; }
        public int Perc { get; set; }
        public int Sebesseg { get; set; }
        public int OsszPerc => Ora * 60 + Perc;

        public Jeladas(string sor)
        {
            string[] p = sor.Split('\t');
            Rendszam = p[0];
            Ora = int.Parse(p[1]);
            Perc = int.Parse(p[2]);
            Sebesseg = int.Parse(p[3]);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            List<Jeladas> adatok = new List<Jeladas>();

            if (!File.Exists("jeladas.txt")) return;

            foreach (string sor in File.ReadAllLines("jeladas.txt"))
            {
                if (!string.IsNullOrWhiteSpace(sor))
                    adatok.Add(new Jeladas(sor));
            }

            Console.WriteLine("2. feladat:");
            var utolso = adatok.Last();
            Console.WriteLine($"Az utolsó jeladás időpontja {utolso.Ora}:{utolso.Perc}, a jármű rendszáma {utolso.Rendszam}");

            Console.WriteLine("3. feladat:");
            string elsoRendszam = adatok[0].Rendszam;
            Console.WriteLine($"Az első jármű: {elsoRendszam}");
            var elsoJarmuIdopontok = adatok.Where(x => x.Rendszam == elsoRendszam).Select(x => $"{x.Ora}:{x.Perc}");
            Console.WriteLine($"Jeladásainak időpontjai: {string.Join(" ", elsoJarmuIdopontok)}");

            Console.WriteLine("4. feladat:");
            Console.Write("Kérem, adja meg az órát: ");
            int beOra = int.Parse(Console.ReadLine());
            Console.Write("Kérem, adja meg a percet: ");
            int bePerc = int.Parse(Console.ReadLine());
            int db = adatok.Count(x => x.Ora == beOra && x.Perc == bePerc);
            Console.WriteLine($"A jeladások száma: {db}");

            Console.WriteLine("5. feladat:");
            int maxSeb = adatok.Max(x => x.Sebesseg);
            var maxJarmuvek = adatok.Where(x => x.Sebesseg == maxSeb).Select(x => x.Rendszam).Distinct();
            Console.WriteLine($"A legnagyobb sebesség km/h: {maxSeb}");
            Console.WriteLine($"A járművek: {string.Join(" ", maxJarmuvek)}");

            Console.WriteLine("6. feladat:");
            Console.Write("Kérem, adja meg a rendszámot: ");
            string keresettRendszam = Console.ReadLine().ToUpper();
            var jarmuAdatok = adatok.Where(x => x.Rendszam == keresettRendszam).ToList();

            if (jarmuAdatok.Count == 0)
            {
                Console.WriteLine("Nem szerepel a bekért rendszámmal jármű.");
            }
            else
            {
                double tavolsag = 0.0;
                Console.WriteLine($"{jarmuAdatok[0].Ora}:{jarmuAdatok[0].Perc} {tavolsag:F1} km");

                for (int i = 1; i < jarmuAdatok.Count; i++)
                {
                    int idokulonbseg = jarmuAdatok[i].OsszPerc - jarmuAdatok[i - 1].OsszPerc;
                    tavolsag += (double)idokulonbseg / 60 * jarmuAdatok[i - 1].Sebesseg;
                    Console.WriteLine($"{jarmuAdatok[i].Ora}:{jarmuAdatok[i].Perc} {tavolsag:F1} km");
                }
            }

            using (StreamWriter sw = new StreamWriter("ido.txt"))
            {
                var rendszamok = adatok.Select(x => x.Rendszam).Distinct();
                foreach (var r in rendszamok)
                {
                    var jarmu = adatok.Where(x => x.Rendszam == r).ToList();
                    var elso = jarmu.First();
                    var utol = jarmu.Last();
                    sw.WriteLine($"{r} {elso.Ora} {elso.Perc} {utol.Ora} {utol.Perc}");
                }
            }

            Console.ReadKey();
        }
    }
}