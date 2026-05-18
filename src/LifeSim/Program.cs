using System;
using System.Linq;
using System.Threading;

namespace LifeSim;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.CursorVisible = false;

        var world = InitializeWorld(50, 22);
        RunSimulationLoop(world, 120);
    }
    private static World InitializeWorld(int width, int height)
    {
        var world = new World(width, height);
        world.Seed((int)(width * height * 0.22), (w, p) => new Plant(w, p));
        world.Seed(28, (w, p) => new Herbivore(w, p));
        world.Seed(10, (w, p) => new Predator(w, p));
        return world;
    }

    private static void RunSimulationLoop(World world, int delayMs)
    {
        var paused = false;
        while (true)
        {
            if (ProcessInput(ref paused)) return;

            if (!paused)
            {
                world.Step();
                RenderWorld(world);
            }

            Thread.Sleep(delayMs);
        }
    }

    private static bool ProcessInput(ref bool paused)
    {
        while (!Console.IsInputRedirected && Console.KeyAvailable)
        {
            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.Q || key == ConsoleKey.Escape)
            {
                Console.ResetColor();
                Console.CursorVisible = true;
                return true;
            }

            if (key == ConsoleKey.Spacebar || key == ConsoleKey.P)
            {
                paused = !paused;
            }
        }
        return false;
    }


    private static (char Glyph, ConsoleColor Color) GetVisuals(Organism org) => org switch
    {
        Plant => ('P', ConsoleColor.Green),
        Herbivore => ('h', ConsoleColor.Yellow),
        Predator => ('W', ConsoleColor.Red),
        _ => ('?', ConsoleColor.White)
    };



    private static void RenderWorld(World world)
    {
        Console.SetCursorPosition(0, 0);

        var plants = world.All.OfType<Plant>().Count();
        var herbs = world.All.OfType<Herbivore>().Count();
        var preds = world.All.OfType<Predator>().Count();

        Console.ResetColor();
        Console.WriteLine($"Tick: {world.Tick,-8}  Plants: {plants,-5}  Herbivores: {herbs,-5}  Predators: {preds,-5}   [Space/P] pause, [Q/Esc] quit");

        var snapshot = world.GridSnapshot();
        for (var y = 0; y < world.Height; y++)
        {
            for (var x = 0; x < world.Width; x++)
            {
                if (snapshot.TryGetValue(new Point2(x, y), out var organism))
                {
                    var visuals = GetVisuals(organism);
                    Console.ForegroundColor = visuals.Color;
                    Console.Write(visuals.Glyph);
                    Console.ResetColor();
                }
                else
                {
                    Console.Write(' ');
                }
            }

            Console.WriteLine();
        }
    }
}
