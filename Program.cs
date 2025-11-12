using System;

namespace Retrogames;

public class Program
{
    public static void Main(string[] args)
    {
        var firma = new Firma();

        // Projekte
        firma.ProjektHinzufuegen(new Projekt("Weihnachtsparty planen", 60));
        firma.ProjektHinzufuegen(new Projekt("Tetris-Klon Programmieren", 280));
        firma.ProjektHinzufuegen(new Projekt("Webseite updaten", 125));

        // Mitarbeiter
        firma.MitarbeiterHinzufuegen(new SeniorMitarbeiter("Moss", 3));
        firma.MitarbeiterHinzufuegen(new Mitarbeiter("Roy"));
        firma.MitarbeiterHinzufuegen(new Lernende("Jen", 1));

        // 40h arbeiten und Status ausgeben
        firma.GanzefirmaArbeitet(40);
        firma.Status();
    }
}
