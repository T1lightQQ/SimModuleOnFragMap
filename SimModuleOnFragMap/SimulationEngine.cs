using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class SimulationEngine
{
    public bool TryStep(
        AbstractModule[][] map,
        in int turnNumber,
        out int processedCount,
        ref int totalFuelConsumed)
    {
        processedCount = 0;

        if (map == null) return false;

        for (int i = 0; i < map.Length; i++)
        {
            if (map[i] == null) continue;

            for (int j = 0; j < map[i].Length; j++)
            {
                AbstractModule m = map[i][j];

                if (m == null) continue;

                int before = GetFuelSafe(m);

                m.Act();

                int after = GetFuelSafe(m);

                int used = before - after;
                if (used > 0)
                {
                    totalFuelConsumed += used;
                }

                processedCount++;
            }
        }

        int t = turnNumber;

        return true;
    }

    public static void ShiftMapCoords(AbstractModule[][] map, in Coord offset)
    {
        if (map == null) return;

        for (int i = 0; i < map.Length; i++)
        {
            if (map[i] == null) continue;

            for (int j = 0; j < map[i].Length; j++)
            {
                AbstractModule m = map[i][j];
                if (m == null) continue;

                Coord newPos = m.GetPos() + offset;
                m.SetPos(newPos);
            }
        }
    }

    private int GetFuelSafe(AbstractModule m)
    {
        return m.GetFuel();
    }
}