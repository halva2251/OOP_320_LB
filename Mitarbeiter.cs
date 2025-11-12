using System;

namespace Retrogames;

public class Mitarbeiter
{
    protected string _name;

    public Mitarbeiter(string name)
    {
        _name = name ?? throw new ArgumentNullException(nameof(name));
    }

    // Normale Mitarbeiter arbeiten "stunden"
    public virtual void ArbeiteAnProjekt(Projekt projekt, double stunden)
    {
        if (projekt is null) throw new ArgumentNullException(nameof(projekt));
        projekt.ArbeiteAnProjekt(stunden);
    }
}
