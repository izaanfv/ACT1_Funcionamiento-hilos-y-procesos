using System;
using System.Threading;

class Ej4
{
    static void Main()
    {
        Thread t = new Thread(() => Thread.Sleep(500));
        Console.WriteLine(t.ThreadState);   // (1) Unstarted
        Console.WriteLine(t.IsAlive);       // False (antes de Start)
        t.Start();
        Console.WriteLine(t.ThreadState);   // (2) Running
        Thread.Sleep(100);
        Console.WriteLine(t.ThreadState);   // (3) WaitSleepJoin
        t.Join();
        Console.WriteLine(t.ThreadState);   // (4) Stopped
        Console.WriteLine(t.IsAlive);       // (5) False
    }
}
