public class CuentaBancaria
{
    public int Id { get; }
    public int Saldo { get; private set; }

    public CuentaBancaria(int id, int saldoInicial)
    {
        Id = id;
        Saldo = saldoInicial;
    }

    public void Ingreso(int cant)
    {
        Saldo += cant;
    }

    public void Reintegro(int cant)
    {
        Saldo -= cant;
    }
}
