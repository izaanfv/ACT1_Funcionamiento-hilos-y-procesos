public class Banco
{
    private readonly CuentaBancaria[] cuentas;
    private readonly object cerrojo = new object();

    public int Aplicadas { get; private set; }
    public int Rechazadas { get; private set; }

    public Banco(int numCuentas, int saldoInicial)
    {
        cuentas = new CuentaBancaria[numCuentas];
        for (int i = 0; i < numCuentas; i++)
        {
            cuentas[i] = new CuentaBancaria(i, saldoInicial);
        }
    }

    public void Transferir(Transaccion t)
    {
        lock (cerrojo)
        {
            CuentaBancaria origen = cuentas[t.Origen];
            CuentaBancaria destino = cuentas[t.Destino];

            if (origen.Saldo >= t.Cantidad)
            {
                origen.Reintegro(t.Cantidad);
                destino.Ingreso(t.Cantidad);
                Aplicadas++;
            }
            else
            {
                Rechazadas++;
            }
        }
    }

    public int ObtenerSaldoCuenta(int id)
    {
        lock (cerrojo) { return cuentas[id].Saldo; }
    }

    public int ObtenerSaldoTotal()
    {
        lock (cerrojo)
        {
            int suma = 0;
            foreach (var c in cuentas) suma += c.Saldo;
            return suma;
        }
    }
}
