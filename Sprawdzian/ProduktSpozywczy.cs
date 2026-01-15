using System;

namespace Sprawdzian
{
    /********************
    Klasa: ProduktSpozywczy
    opis: Reprezentuje produkt wymagajacy kontroli daty waznosci.
    pola: DataWaznosci - ostatni dzien przydatnosci
    autor: 22
    ********************/
    internal class ProduktSpozywczy : Produkt
    {
        public DateTime DataWaznosci { get; }

        public ProduktSpozywczy(int id, string nazwa, string kategoria, decimal cena, DateTime dataWaznosci)
            : base(id, nazwa, kategoria, cena)
        {
            DataWaznosci = dataWaznosci;
        }

        public bool CzyPrzeterminowany()
        {
            return DateTime.Today > DataWaznosci.Date;
        }

        public override string Opis(string dodatkoweInformacje)
        {
            var opisBazowy = base.Opis(dodatkoweInformacje);
            var status = CzyPrzeterminowany() ? "PRZETERMINOWANY" : "W TRAKCIE WAZNOSCI";
            return string.Format("{0} | Ważny do: {1:yyyy-MM-dd} | {2}", opisBazowy, DataWaznosci, status);
        }
    }
}
