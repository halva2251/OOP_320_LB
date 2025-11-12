using System;

namespace Retrogames;

public class Projekt
{
    private double _arbeitUebrig;
    private string _name;

    public double ArbeitUebrig
    {
        get { return _arbeitUebrig; }
    }

    public string Name
    {
        get { return _name; }
    }

    public bool ProjektZuEnde
    {
        get { return _arbeitUebrig <= 0; }
    }

    public Projekt(string name, double arbeit)
    {
        _name = name ?? throw new ArgumentNullException(nameof(name));
        _arbeitUebrig = arbeit;
    }

    public void ArbeiteAnProjekt(double stunden)
    {
        _arbeitUebrig -= stunden;
    }

    public string ProjektStatus()
    {
        return $"Projekt {_name} hat noch {_arbeitUebrig} Arbeit übrig";
    }
}
