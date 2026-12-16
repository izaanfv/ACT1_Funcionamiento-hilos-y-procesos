using System;
using System.Threading;

// Demostración de las 5 correcciones del Ejercicio 8
class Hilo
{
    private readonly string nombre;
    public Hilo(string nombre) { this.nombre = nombre; }
    public void Run()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"{nombre}: {i}");
            Thread.Sleep(50);
        }
    }
}

class Sumador8
{
    private readonly int[] datos;
    private readonly int ini, fin;
    public long Resultado { get; private set; }
    public Sumador8(int[] datos, int ini, int fin)
    {
        this.datos = datos;
        this.ini = ini;
        this.fin = fin;
    }
    public void Run()
    {
        long s = 0;
        for (int i = ini; i < fin; i++) s += datos[i];
        Resultado = s;
    }
}

class CuentaC
{
    private int saldo;
    private readonly object cerrojo = new object();
    public void Ingresar(int c)
    {
        lock (cerrojo)
        {
            saldo += c;
            Monitor.PulseAll(cerrojo);
        }
    }
    public void Retirar(int c)
    {
        lock (cerrojo)
        {
            while (saldo < c) // Corregido: while en lugar de if
                Monitor.Wait(cerrojo);
            saldo -= c;
        }
    }
}

class AvisoD
{
    private readonly object cerrojo = new object();
    private bool listo;
    public void Avisar()
    {
        lock (cerrojo) // Corregido: lock necesario antes de PulseAll
        {
            listo = true;
            Monitor.PulseAll(cerrojo);
        }
    }
    public void Esperar()
    {
        lock (cerrojo)
        {
            while (!listo)
                Monitor.Wait(cerrojo);
        }
    }
}

class ContadorE
{
    public int Valor;
    private readonly object cerrojo = new object(); // Corregido: instancia única de cerrojo
    public void Incrementar()
    {
        lock (cerrojo)
        {
            Valor++;
        }
    }
}

class Program
{
    static void Main()
    {
        // Caso A corregido
        Hilo uno = new Hilo("Jamaica");
        Hilo dos = new Hilo("Fiji");
        Thread t1 = new Thread(uno.Run);
        Thread t2 = new Thread(dos.Run);
        t1.Start();
        t2.Start();
        t1.Join();
        t2.Join();
        Console.WriteLine("Los dos hilos han trabajado a la vez\n");

        // Caso B corregido
        int[] datos = new int[5000000];
        for (int i = 0; i < datos.Length; i++) datos[i] = 1;
        Sumador8 s = new Sumador8(datos, 0, datos.Length);
        Thread t = new Thread(s.Run);
        t.Start();
        t.Join(); // Corregido: esperar antes de leer Resultado
        Console.WriteLine($"Suma: {s.Resultado} (esperado 5000000)\n");

        // Caso D corregido
        AvisoD a = new AvisoD();
        a.Avisar();
        Console.WriteLine("AvisoD ejecutado sin SynchronizationLockException\n");

        // Caso E corregido
        ContadorE c = new ContadorE();
        Thread[] hilosE = new Thread[4];
        for (int i = 0; i < 4; i++)
        {
            hilosE[i] = new Thread(() => { for (int j = 0; j < 100000; j++) c.Incrementar(); });
            hilosE[i].Start();
        }
        foreach (Thread h in hilosE) h.Join();
        Console.WriteLine($"Esperado: 400000  Obtenido: {c.Valor}");
    }
}
