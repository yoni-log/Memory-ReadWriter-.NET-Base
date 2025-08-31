using System;

class Program
{
    readonly static nint health = (nint)0x3A581750;
    readonly static nint stamina = (nint)0x3A581754;

    readonly static nint localPlayerBase = (nint)0x36984FE0;

    static void Main(string[] args)
    {
        var process = new Process("ExampleProc.exe", "all");
        bool running = true;
        while (running)
        {

            // exit when pressed
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(intercept: true).Key;
                if (key == ConsoleKey.N)
                {
                    Console.WriteLine("Exiting...");
                    System.Threading.Thread.Sleep(200);
                    running = false;
                }
            }

            float currHealth = process.ReadMemory<float>(health);
            Console.WriteLine($"Health currHealth: {currHealth}");

            nint localPlayer = process.ReadMemory<nint>(localPlayerBase);
            float localPlayerHealth = process.ReadMemory<float>(localPlayerBase + 0x6C);
            Console.WriteLine($"LocalPlayer currHealth: {localPlayerHealth}");

        }
    }
}
