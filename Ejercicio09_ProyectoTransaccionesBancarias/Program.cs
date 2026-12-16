using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        const int NUM_CUENTAS = 5;
        const int SALDO_INICIAL = 1000;
        const int TOTAL_TRANSFERENCIAS = 200;
        const int NUM_TRABAJADORES = 3;

        Banco banco = new Banco(NUM_CUENTAS, SALDO_INICIAL);
        BufferTransacciones buffer = new BufferTransacciones(10);

        Lector lector = new Lector(buffer, NUM_CUENTAS, TOTAL_TRANSFERENCIAS, NUM_TRABAJADORES);
        Thread hiloLector = new Thread(lector.Run);

        Thread[] hilosTrabajadores = new Thread[NUM_TRABAJADORES];
        for (int i = 0; i < NUM_TRABAJADORES; i++)
        {
            Trabajador trabajador = new Trabajador(buffer, banco);
            hilosTrabajadores[i] = new Thread(trabajador.Run);
        }

        hiloLector.Start();
        foreach (var h in hilosTrabajadores)
            h.Start();

        hiloLector.Join();
        foreach (var h in hilosTrabajadores)
            h.Join();

        Console.WriteLine("=== SALDOS FINALES ===");
        for (int i = 0; i < NUM_CUENTAS; i++)
        {
            Console.WriteLine($"Cuenta {i}: {banco.ObtenerSaldoCuenta(i)}€");
        }
        Console.WriteLine("----------------------");
        Console.WriteLine($"Suma total saldos: {banco.ObtenerSaldoTotal()}€ (esperado: 5000€)");
        Console.WriteLine($"Aplicadas: {banco.Aplicadas} | Rechazadas: {banco.Rechazadas} | Total: {banco.Aplicadas + banco.Rechazadas} (esperado: 200)");
    }
}
