// Clase principal del programa (Punto de entrada)
class Program
{
    static void Main(string[] args)
    {
        // Asegura la correcta visualización de caracteres como el $
        Console.OutputEncoding = Encoding.UTF8; 
        Console.WriteLine("=== SISTEMA DE GESTIÓN DE VUELOS BARATOS (DIJKSTRA) ===");
        
        SistemaVuelos sistema = new SistemaVuelos();
        
        // 1. Visualización de la estructura (Requisito de la guía)
        sistema.VisualizarGrafo();

        // 2. Casos de uso: Encontrar el vuelo más barato
        
        // Caso 1: Ruta de múltiples saltos (Quito -> Guayaquil -> Bogota -> Santiago -> Buenos Aires)
        string origen1 = "Quito";
        string destino1 = "Buenos Aires";

        Console.WriteLine($"\n>>> Búsqueda de la ruta más barata: {origen1} a {destino1}");
        sistema.EncontrarRutaMasBarata(origen1, destino1);

        // Caso 2: Ruta con alternativa más barata (Prueba de relajación: Quito -> Guayaquil -> Lima)
        string origen2 = "Quito";
        string destino2 = "Lima";
        
        Console.WriteLine($"\n>>> Búsqueda de la ruta más barata: {origen2} a {destino2}");
        sistema.EncontrarRutaMasBarata(origen2, destino2);

        // Caso 3: Prueba de un nodo sin ruta de retorno (o con destino inalcanzable)
        string origen3 = "Buenos Aires";
        string destino3 = "Quito";
        
        Console.WriteLine($"\n>>> Búsqueda de la ruta más barata: {origen3} a {destino3}");
        sistema.EncontrarRutaMasBarata(origen3, destino3);
        
        // Pausa la consola al finalizar
        Console.WriteLine("\nPresione cualquier tecla para finalizar...");
        Console.ReadKey();
    }
}