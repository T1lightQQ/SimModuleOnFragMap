using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public sealed class ScoutModule : AbstractModule
{
    public ScoutModule(Coord pos, int fuel) : base(pos, fuel)
    {
    }

    public override void Act()
    {
        if (GetFuel() <= 0) return;

        SetPos(GetPos() + new Coord(1, 0));
        ConsumeFuel(1);
    }
}