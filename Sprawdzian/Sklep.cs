using System;
using System.Collections.Generic;
using System.Linq;

namespace Sprawdzian
{
    /********************
    Klasa: Sklep
    opis: Odpowiada za zarzadzanie kolekcja produktow i operacjami wyswietlania.
    pola: _produkty - lista produktow dostepnych w sklepie
    autor: 22
    ********************/
    internal class Sklep
    {
        private static readonly Random Losowy = new Random();
        private readonly List<Produkt> _produkty;

        public Sklep(IEnumerable<Produkt> produkty = null)
        {
            _produkty = produkty?.ToList() ?? new List<Produkt>();
        }

        public void DodajProdukt(Produkt produkt)
        {
            if (produkt == null)
            {
                throw new ArgumentNullException(nameof(produkt));
            }

            _produkty.Add(produkt);
        }

        public void WyswietlProdukty()
        {
            if (!_produkty.Any())
            {
                Console.WriteLine("Brak produktów do wyswietlenia.");
                return;
            }

            foreach (var produkt in _produkty)
            {
                Console.WriteLine(produkt.Opis(string.Empty));
            }
        }

        public void WyswietlPrzeterminowaneProdukty()
        {
            var przeterminowane = _produkty
                .OfType<ProduktSpozywczy>()
                .Where(p => p.CzyPrzeterminowany())
                .ToList();

            if (!przeterminowane.Any())
            {
                Console.WriteLine("Brak przeterminowanych produktów.");
                return;
            }

            foreach (var produkt in przeterminowane)
            {
                Console.WriteLine(produkt.Opis(string.Empty));
            }
        }

        public void SprawdzLosowyProdukt()
        {
            if (!_produkty.Any())
            {
                Console.WriteLine("Lista produktów jest pusta.");
                return;
            }

            var indeks = Losowy.Next(_produkty.Count);
            var produkt = _produkty[indeks];

            Console.WriteLine("Wylosowany produkt:");
            Console.WriteLine(produkt.Opis(string.Empty));
        }
    }
}
