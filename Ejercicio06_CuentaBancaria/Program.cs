using System;
using System.Threading;

class Cuenta
{
    private int saldo;
    private readonly object cerrojo = new object();

    public Cuenta(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo
    {
        get { lock (cerrojo) { return saldo; } }
    }

    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
            Console.WriteLine($"[Ingreso] +{cantidad}€ -> Saldo actual: {saldo}€");
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            while (saldo < cantidad)
            {
                Console.WriteLine($"[Retiro] Saldo insuficiente ({saldo}€ < {cantidad}€). Esperando...");
                Monitor.Wait(cerrojo);
            }
            saldo -= cantidad;
            Console.WriteLine($"[Retiro] -{cantidad}€ -> Saldo actual: {saldo}€");
        }
    }
}

class Ej6
{
    static void Main()
    {
        Cuenta c = new Cuenta(0);
        Thread hiloRetiro = new Thread(() => c.Retirar(50));
        Thread hiloIngresos = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                Thread.Sleep(100);
                c.Ingresar(10);
            }
        });

        hiloRetiro.Start();
        hiloIngresos.Start();

        hiloRetiro.Join();
        hiloIngresos.Join();

        Console.WriteLine($"Saldo final: {c.Saldo}€ (esperado 0€)");
    }
}
