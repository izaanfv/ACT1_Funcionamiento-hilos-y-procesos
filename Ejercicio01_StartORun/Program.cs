using System;
using System.Threading;

class Saludo
{
    private readonly string nombre;

    public Saludo(string nombre)
    {
        this.nombre = nombre;
    }

    public void Run()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"{nombre}: {i}");
            Thread.Sleep(100);
        }
    }
}

class Ej1
{
    static void Main()
    {
        Saludo a = new Saludo("Ana");
        Saludo b = new Saludo("Beto");

        // Creamos los hilos asociando el método Run de cada objeto
        Thread hiloA = new Thread(a.Run);
        Thread hiloB = new Thread(b.Run);

        // Arrancamos ambos hilos de forma concurrente
        hiloA.Start();
        hiloB.Start();

        // Esperamos a que ambos terminen para que "Fin de Main" salga el último
        hiloA.Join();
        hiloB.Join();

        Console.WriteLine("Fin de Main");
    }
}
