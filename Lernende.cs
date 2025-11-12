using System;

namespace Retrogames;

public class Lernende : Mitarbeiter
{
    private int _ausbildungsJahr;

    public Lernende(string name, int jahr) : base(name)
    {
        _ausbildungsJahr = jahr;
    }

    public void NeuenInhaltLernen()
    {
        // muss auch nicht ausfüllen, ist optional
    }

    // Lernende arbeiten 0.6x
    public override void ArbeiteAnProjekt(Projekt projekt, double stunden)
    {
        base.ArbeiteAnProjekt(projekt, stunden * 0.6);
    }
}