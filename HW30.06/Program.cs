using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Process childProcess = new Process();
        childProcess.StartInfo.FileName = "notepad.exe";
        childProcess.StartInfo.UseShellExecute = false;

        try
        {
            childProcess.Start();
            Console.WriteLine("Child started");

            Console.WriteLine("Kakuyo kanfetu viberesh? sinaya ili blue?:");
            Console.WriteLine("1 — nu tam exite");
            Console.WriteLine("2 — a tam nu eto vot uzhe prinuditelno finish process");
            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine("Zhdat sho ono sdelaet exite");
                Console.WriteLine("ZHDAT!!!");
                childProcess.WaitForExit();
                int exitCode = childProcess.ExitCode;
                Console.WriteLine($"Paka: {exitCode}");
            }
            else if (choice == "2")
            {
                Console.WriteLine("prinuditelno finished child processing (nu umno napisano)");
                childProcess.Kill();
                childProcess.WaitForExit();
                Console.WriteLine("yo prinuditelno finish process");
            }
            else
            {
                Console.WriteLine("TA KUDA, uzhe vse!!! bolshe 2 nonono, Sie bestrafen dafür, es ist nicht schade zu töten");
            }
        }

        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error, Fataler Fehler: {ex.Message}");
        }

    }
}
