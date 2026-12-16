using System;
using System.Threading;

class ContadorLock
{
    public int Valor;
    private readonly object cerrojo = new object();

    public void Incrementar()
    {
        lock (cerrojo)
        {
            Valor++;
        }
    }
}

class ContadorInterlocked
{
    public int Valor;

    public void Incrementar()
    {
        Interlocked.Increment(ref Valor);
    }
}

class Ej5
{
    const int HILOS = 4, VUELTAS = 100000;

    static void Main()
    {
        // Prueba con lock
        ContadorLock cLock = new ContadorLock();
        Thread[] t1 = new Thread[HILOS];
        for (int i = 0; i < HILOS; i++)
        {
            t1[i] = new Thread(() =>
            {
                for (int j = 0; j < VUELTAS; j++)
                    cLock.Incrementar();
            });
            t1[i].Start();
        }
        foreach (Thread h in t1)
            h.Join();
        Console.WriteLine($"[Lock] Esperado: {HILOS * VUELTAS}  Obtenido: {cLock.Valor}");

        // Prueba con Interlocked
        ContadorInterlocked cInter = new ContadorInterlocked();
        Thread[] t2 = new Thread[HILOS];
        for (int i = 0; i < HILOS; i++)
        {
            t2[i] = new Thread(() =>
            {
                for (int j = 0; j < VUELTAS; j++)
                    cInter.Incrementar();
            });
            t2[i].Start();
        }
        foreach (Thread h in t2)
            h.Join();
        Console.WriteLine($"[Interlocked] Esperado: {HILOS * VUELTAS}  Obtenido: {cInter.Valor}");
    }
}
