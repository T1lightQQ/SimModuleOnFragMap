namespace SimModuleOnFragMap
{
    public class Program
    {
        public static void Main(string[] args)
        {
            AbstractModule[][] map = new AbstractModule[2][];

            map[0] = new AbstractModule[3];
            map[1] = new AbstractModule[2];

            map[0][0] = new ScoutModule(new Coord(0, 0), 5);
            map[0][1] = new CargoModule(new Coord(1, 0), 6);
            map[0][2] = new ScoutModule(new Coord(2, 0), 3);

            map[1][0] = new CargoModule(new Coord(0, 1), 4);
            map[1][1] = new ScoutModule(new Coord(1, 1), 2);

            SimulationEngine engine = new SimulationEngine();

            int totalFuel = 0;
            int step = 1;

            bool ok = engine.TryStep(map, step, out int count, ref totalFuel);

            Console.WriteLine("Результат шага: " + ok);
            Console.WriteLine("Обработано модулей: " + count);
            Console.WriteLine("Потрачено топлива: " + totalFuel);

            SimulationEngine.ShiftMapCoords(map, new Coord(1, 1));

            Console.WriteLine("После смещения карты:");
            Print(map);
        }

        private static void Print(AbstractModule[][] map)
        {
            Console.WriteLine("Состояние карты:");

            for (int i = 0; i < map.Length; i++)
            {
                for (int j = 0; j < map[i].Length; j++)
                {
                    AbstractModule m = map[i][j];

                    if (m == null)
                    {
                        Console.Write("[пусто] ");
                    }
                    else
                    {
                        Console.Write("[модуль] ");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
