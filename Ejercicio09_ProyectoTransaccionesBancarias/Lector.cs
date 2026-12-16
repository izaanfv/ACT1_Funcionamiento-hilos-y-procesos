using System;

public class Lector
{
    private readonly BufferTransacciones buffer;
    private readonly int numCuentas;
    private readonly int totalTransferencias;
    private readonly int numTrabajadores;

    public Lector(BufferTransacciones buffer, int numCuentas, int totalTransferencias, int numTrabajadores)
    {
        this.buffer = buffer;
        this.numCuentas = numCuentas;
        this.totalTransferencias = totalTransferencias;
        this.numTrabajadores = numTrabajadores;
    }

    public void Run()
    {
        Random rnd = new Random();
        for (int i = 0; i < totalTransferencias; i++)
        {
            int origen = rnd.Next(0, numCuentas);
            int destino;
            do
            {
                destino = rnd.Next(0, numCuentas);
            } while (destino == origen);

            int cantidad = rnd.Next(1, 601);
            buffer.Almacenar(new Transaccion(origen, destino, cantidad));
        }

        for (int i = 0; i < numTrabajadores; i++)
        {
            buffer.Almacenar(new Transaccion(-1, -1, 0, esFin: true));
        }
    }
}
