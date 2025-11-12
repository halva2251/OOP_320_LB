using System;

namespace Retrogames;

/// <summary>
/// Repräsentiert ein Projekt und dessen verbleibenden Arbeitsaufwand.
/// </summary>
/// <remarks>
/// Der verbleibende Aufwand wird in Stunden geführt und kann negativ werden,
/// wenn mehr gearbeitet wurde als ursprünglich geplant. Dieses Verhalten ist beabsichtigt
/// und bildet Überziehungen ab.
/// </remarks>
public class Projekt
{
    private double _arbeitUebrig;
    private string _name;

    /// <summary>
    /// Verbleibender Arbeitsaufwand in Stunden.
    /// </summary>
    /// <value>
    /// Kann negativ sein, wenn mehr Stunden geleistet wurden als geplant.
    /// </value>
    public double ArbeitUebrig
    {
        get { return _arbeitUebrig; }
    }

    public string Name
    {
        get { return _name; }
    }

    /// <summary>
    /// Gibt an, ob das Projekt abgeschlossen ist.
    /// </summary>
    /// <remarks>
    /// Liefert <see langword="true"/>, wenn <see cref="ArbeitUebrig"/> kleiner oder gleich 0 ist.
    /// </remarks>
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
