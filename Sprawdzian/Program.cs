using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Sprawdzian
{
    /********************
    Klasa: Program
    opis: Punkt wejsciowy aplikacji konsolowej sklepu.
    pola: brak - zawiera jedynie metody statyczne
    autor: 22
    ********************/
    internal class Program
    {
        static void Main(string[] args)
        {
            var produkty = WczytajProdukty("produkty.txt");
            var sklep = new Sklep(produkty);

            UruchomMenu(sklep);
        }

        private static IEnumerable<Produkt> WczytajProdukty(string nazwaPliku)
        {
            var sciezka = ZnajdzPlik(nazwaPliku);
            var produkty = new List<Produkt>();

            if (!File.Exists(sciezka))
            {
                Console.WriteLine(string.Concat("Nie znaleziono pliku z produktami: ", sciezka));
                return produkty;
            }

            var nrLinii = 0;

            foreach (var linia in File.ReadLines(sciezka))
            {
                nrLinii++;
                var tekst = linia.Trim();

                if (string.IsNullOrWhiteSpace(tekst) || tekst.StartsWith("#"))
                {
                    continue;
                }

                var fragmenty = tekst.Split(',');

                if (fragmenty.Length < 5)
                {
                    Console.WriteLine(string.Format("Linia {0} ma niepoprawny format.", nrLinii));
                    continue;
                }

                if (!int.TryParse(fragmenty[0].Trim(), out var id))
                {
                    Console.WriteLine(string.Format("Niepoprawne ID w linii {0}.", nrLinii));
                    continue;
                }

                var nazwa = fragmenty[1].Trim();
                var kategoria = fragmenty[2].Trim();

                if (!decimal.TryParse(fragmenty[3].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var cena))
                {
                    Console.WriteLine(string.Format("Niepoprawna cena w linii {0}.", nrLinii));
                    continue;
                }

                if (!DateTime.TryParseExact(fragmenty[4].Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var dataWaznosci))
                {
                    Console.WriteLine(string.Format("Niepoprawna data w linii {0}.", nrLinii));
                    continue;
                }

                try
                {
                    var produkt = new ProduktSpozywczy(id, nazwa, kategoria, cena, dataWaznosci);
                    produkty.Add(produkt);
                }
                catch (Exception wyjatek)
                {
                    Console.WriteLine(string.Format("Nie udalo sie dodac produktu z linii {0}: {1}", nrLinii, wyjatek.Message));
                }
            }

            return produkty;
        }

        private static string ZnajdzPlik(string nazwaPliku)
        {
            var katalog = AppDomain.CurrentDomain.BaseDirectory;

            for (var i = 0; i < 5 && katalog != null; i++)
            {
                var sciezka = Path.Combine(katalog, nazwaPliku);

                if (File.Exists(sciezka))
                {
                    return sciezka;
                }

                katalog = Directory.GetParent(katalog)?.FullName;
            }

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, nazwaPliku);
        }

        private static void UruchomMenu(Sklep sklep)
        {
            var dziala = true;

            while (dziala)
            {
                WyswietlMenu();
                Console.Write("Wybor: ");
                var wybor = Console.ReadLine();

                switch (wybor)
                {
                    case "1":
                        sklep.WyswietlProdukty();
                        break;
                    case "2":
                        sklep.WyswietlPrzeterminowaneProdukty();
                        break;
                    case "3":
                        sklep.SprawdzLosowyProdukt();
                        break;
                    case "4":
                        dziala = false;
                        break;
                    default:
                        Console.WriteLine("Nieznana opcja, wybierz ponownie.");
                        break;
                }

                if (dziala)
                {
                    Console.WriteLine();
                    Console.WriteLine("Nacisnij Enter aby kontynuowac...");
                    Console.ReadLine();
                }
            }
        }

        private static void WyswietlMenu()
        {
            Console.Clear();
            Console.WriteLine("=== Menu Sklepu ===");
            Console.WriteLine("1. Wyswietl wszystkie produkty");
            Console.WriteLine("2. Wyswietl produkty przeterminowane");
            Console.WriteLine("3. Sprawdz losowy produkt");
            Console.WriteLine("4. Zakoncz");
        }
    }
}
