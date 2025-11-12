using System;
using System.Collections.Generic;
using System.Linq;

namespace Retrogames;

public class Firma
{
    private List<Mitarbeiter> _mitarbeiterListe = new();
    private List<Projekt> _projekte = new();

    public void ProjektHinzufuegen(Projekt p)
    {
        if (p is null) throw new ArgumentNullException(nameof(p));
        _projekte.Add(p);
    }

    public void MitarbeiterHinzufuegen(Mitarbeiter m)
    {
        if (m is null) throw new ArgumentNullException(nameof(m));
        _mitarbeiterListe.Add(m);
    }

    // Jeder Mitarbeiter nimmt das erste nicht beendete Projekt und arbeitet daran.
    public void GanzefirmaArbeitet(double stunden)
    {
        foreach (var mitarbeiter in _mitarbeiterListe)
        {
            var projekt = _projekte.FirstOrDefault(p => !p.ProjektZuEnde);
            if (projekt is null)
                break; // keine offenen Projekte mehr

            mitarbeiter.ArbeiteAnProjekt(projekt, stunden);
        }
    }

    public void Status()
    {
        foreach (var projekt in _projekte)
        {
            Console.WriteLine(projekt.ProjektStatus());
        }
    }
}
