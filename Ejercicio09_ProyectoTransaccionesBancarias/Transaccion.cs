public class Transaccion
{
    public int Origen { get; }
    public int Destino { get; }
    public int Cantidad { get; }
    public bool EsFin { get; }

    public Transaccion(int origen, int destino, int cantidad, bool esFin = false)
    {
        Origen = origen;
        Destino = destino;
        Cantidad = cantidad;
        EsFin = esFin;
    }
}
