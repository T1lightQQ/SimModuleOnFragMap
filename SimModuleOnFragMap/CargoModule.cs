using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public sealed class CargoModule : AbstractModule
{
    public CargoModule(Coord pos, int fuel) : base(pos, fuel)
    {
    }

    public override void Act()
    {
        if (GetFuel() <= 0) return;

        // move (-1,0)
        SetPos(GetPos() + new Coord(-1, 0));
        ConsumeFuel(2);
    }
}