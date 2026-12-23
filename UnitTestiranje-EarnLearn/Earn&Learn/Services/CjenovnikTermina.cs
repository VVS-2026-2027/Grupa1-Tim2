using Earn_Learn.Enums;
using Earn_Learn.Models;

namespace Earn_Learn.Services
{
    public static class CjenovnikTermina
    {
        private const double VikendKoeficijent = 1.20;
        private const double OnlineKoeficijent = 0.90;
        private const double LastMinuteKoeficijent = 0.85;
        private const int LastMinuteSati = 24;

        public static Dictionary<int, double> IzracunajCijene(IEnumerable<Termin> termini)
        {
            var granicaLastMinute = DateTime.Now.AddHours(LastMinuteSati);
            return termini.ToDictionary(t => t.id, t => IzracunajCijenu(t, granicaLastMinute));
        }

        private static double IzracunajCijenu(Termin termin, DateTime granicaLastMinute)
        {
            double cijena = termin.cijena;

            if (JeVikend(termin.datumIVrijeme))
                cijena *= VikendKoeficijent;

            if (termin.tipInstrukcija == TipInstrukcija.Online)
                cijena *= OnlineKoeficijent;

            if (termin.datumIVrijeme <= granicaLastMinute)
                cijena *= LastMinuteKoeficijent;

            return Math.Round(cijena, 2);
        }

        private static bool JeVikend(DateTime datum) =>
            datum.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
    }
}
