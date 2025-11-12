using System;

namespace Retrogames;

public class SeniorMitarbeiter : Mitarbeiter
{
    private int _anzahlZertifikate;

    public SeniorMitarbeiter(string name, int anzZert) : base(name)
    {
        _anzahlZertifikate = anzZert;
    }

    public void FuehreMeeting()
    {
        // muss nicht ausfüllen, ist optional
    }

    // Senior arbeitet 1.5x
    public override void ArbeiteAnProjekt(Projekt projekt, double stunden)
    {
        base.ArbeiteAnProjekt(projekt, stunden * 1.5);
    }
}