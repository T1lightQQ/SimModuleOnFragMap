using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public abstract class AbstractModule
{
    protected Coord Position;
    protected int Fuel;

    public AbstractModule(Coord pos, int fuel)
    {
        Position = pos;
        Fuel = fuel;
    }

    public abstract void Act();

    public virtual void ConsumeFuel(int amount)
    {
        Fuel -= amount;
        if (Fuel < 0) Fuel = 0;
    }

    public int GetFuel()
    {
        return Fuel;
    }

    public void AddFuel(int val)
    {
        Fuel += val;
    }

    public Coord GetPos()
    {
        return Position;
    }

    public void SetPos(Coord c)
    {
        Position = c;
    }
}