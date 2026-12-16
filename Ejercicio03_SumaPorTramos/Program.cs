using System;
using System.Threading;

class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin; // tramo [ini, fin)
    public long Resultado { get; private set; }

    public Sumador(int[] datos, int ini, int fin)
    {
        this.datos = datos;
        this.ini = ini;
        this.fin = fin;
    }

    public void Run()
    {
        long sumaLocal = 0;
        for (int i = ini; i < fin; i++)
        {
            sumaLocal += datos[i];
        }
        Resultado = sumaLocal;
    }
}

class Ej3
{
    static void Main()
    {
        int[] numeros = new int[1000];
        for (int i = 0; i < numeros.Length; i++)
            numeros[i] = i + 1;

        int numHilos = 4;
        int tramo = numeros.Length / numHilos;
        Sumador[] sumadores = new Sumador[numHilos];
        Thread[] hilos = new Thread[numHilos];

        for (int i = 0; i < numHilos; i++)
        {
            int ini = i * tramo;
            int fin = (i == numHilos - 1) ? numeros.Length : ini + tramo;
            sumadores[i] = new Sumador(numeros, ini, fin);
            hilos[i] = new Thread(sumadores[i].Run);
            hilos[i].Start();
        }

        long total = 0;
        for (int i = 0; i < numHilos; i++)
        {
            hilos[i].Join();
            total += sumadores[i].Resultado;
        }

        Console.WriteLine($"Total: {total}"); // Resultado esperado: 500500
    }
}
