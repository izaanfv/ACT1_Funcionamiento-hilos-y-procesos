using System;
using System.Threading;

class Ej2
{
    // Método único compartido por ambos hilos
    static void EscribirNumeros(object inicioObj)
    {
        int inicio = (int)inicioObj;
        for (int i = inicio; i <= 10; i += 2)
        {
            Console.WriteLine($"{Thread.CurrentThread.Name}: {i}");
            Thread.Sleep(100);
        }
    }

    static void Main()
    {
        Thread hPares = new Thread(EscribirNumeros);
        hPares.Name = "pares";

        Thread hImpares = new Thread(EscribirNumeros);
        hImpares.Name = "impares";

        hPares.Start(0);   // Genera: 0, 2, 4, 6, 8, 10
        hImpares.Start(1); // Genera: 1, 3, 5, 7, 9

        hPares.Join();
        hImpares.Join();

        Console.WriteLine("Fin");
    }
}
