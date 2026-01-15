using System;
using System.Globalization;

namespace Sprawdzian
{
    /********************
    Klasa: Produkt
    opis: Reprezentuje podstawowy produkt sklepu.
    pola: Id - identyfikator produktu
          Nazwa - nazwa towaru
          Kategoria - nazwa kategorii
          Cena - aktualna cena
    autor: 22
    ********************/
    internal class Produkt
    {
        public int Id { get; }
        public string Nazwa { get; }
        public string Kategoria { get; }
        public decimal Cena { get; }

        public Produkt(int id, string nazwa, string kategoria, decimal cena)
        {
            if (string.IsNullOrWhiteSpace(nazwa))
            {
                throw new ArgumentException("Nazwa produktu nie może być pusta.", nameof(nazwa));
            }

            if (string.IsNullOrWhiteSpace(kategoria))
            {
                throw new ArgumentException("Kategoria produktu nie może być pusta.", nameof(kategoria));
            }

            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "Identyfikator produktu musi być dodatni.");
            }

            Id = id;
            Nazwa = nazwa;
            Kategoria = kategoria;
            Cena = cena;
        }

        protected virtual string BudujOpis()
        {
            return string.Format(CultureInfo.CurrentCulture, "{0}. {1} | {2} | {3:C}", Id, Nazwa, Kategoria, Cena);
        }

        public virtual string Opis(string dodatkoweInformacje)
        {
            var opis = BudujOpis();

            if (!string.IsNullOrWhiteSpace(dodatkoweInformacje))
            {
                opis = string.Concat(dodatkoweInformacje.Trim(), " ", opis);
            }

            return opis;
        }
    }
}
