public class Vuelo
{
    public string CiudadDestino { get; set; }
    public double Costo { get; set; }

    public Vuelo(string destino, double costo)
    {
        CiudadDestino = destino;
        Costo = costo;
    }
}