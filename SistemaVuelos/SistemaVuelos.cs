// Clase que encapsula la lógica del grafo y el algoritmo de Dijkstra.
using System;
using System.Collections.Generic;
using System.Linq;

public class SistemaVuelos
{
    // Grafo representado por un Diccionario de Adyacencia
    // Clave: Ciudad Origen (Vértice); Valor: Lista de Vuelos (Aristas ponderadas)
    private Dictionary<string, List<Vuelo>> redVuelos; 

    public SistemaVuelos()
    {
        redVuelos = new Dictionary<string, List<Vuelo>>();
        InicializarBaseDatosFicticia();
    }

    // Inicializa el grafo con una base de datos de rutas y costos.
    private void InicializarBaseDatosFicticia()
    {
        // Ciudades iniciales para asegurar que los nodos existan
        AgregarCiudad("Quito");
        AgregarCiudad("Guayaquil");
        AgregarCiudad("Lima");
        AgregarCiudad("Bogota");
        AgregarCiudad("Santiago");
        AgregarCiudad("Buenos Aires");

        // Rutas y costos (Pesos no negativos, requisito de Dijkstra)
        AgregarRuta("Quito", "Guayaquil", 50);
        AgregarRuta("Quito", "Lima", 200);
        AgregarRuta("Guayaquil", "Bogota", 150);
        AgregarRuta("Guayaquil", "Lima", 100); // Ruta alternativa, más barata que la de Quito a Lima
        AgregarRuta("Lima", "Santiago", 300);
        AgregarRuta("Bogota", "Santiago", 250);
        AgregarRuta("Santiago", "Buenos Aires", 180);
        AgregarRuta("Lima", "Buenos Aires", 500);
    }

    // Método auxiliar para añadir un vértice (ciudad) si no existe.
    private void AgregarCiudad(string ciudad)
    {
        if (!redVuelos.ContainsKey(ciudad))
        {
            redVuelos[ciudad] = new List<Vuelo>();
        }
    }

    // Método para añadir una arista (vuelo) al grafo.
    public void AgregarRuta(string origen, string destino, double costo)
    {
        AgregarCiudad(origen); // Asegura que el origen exista
        AgregarCiudad(destino); // Asegura que el destino exista
        
        redVuelos[origen].Add(new Vuelo(destino, costo));
    }

    // Algoritmo de Dijkstra: Implementación O(V^2)
    // para encontrar el camino de menor costo (ruta más barata).
    public void EncontrarRutaMasBarata(string origen, string destino)
    {
        if (!redVuelos.ContainsKey(origen) || !redVuelos.ContainsKey(destino))
        {
            Console.WriteLine($"\n❌ Error: La ciudad {origen} o {destino} no está en la red.");
            return;
        }

        // 1. Inicialización de estructuras
        var distancias = new Dictionary<string, double>();
        var rutasPrevias = new Dictionary<string, string>();
        var nodosNoVisitados = new HashSet<string>(redVuelos.Keys);
        
        // Inicializa distancias: origen=0, otros=Infinito
        foreach (var ciudad in redVuelos.Keys)
        {
            distancias[ciudad] = double.MaxValue;
            rutasPrevias[ciudad] = null;
        }
        distancias[origen] = 0;

        // Bucle principal de Dijkstra
        while (nodosNoVisitados.Count > 0)
        {
            // Simulación del Priority Queue (Búsqueda lineal O(V)): 
            // Encuentra el nodo no visitado con la menor distancia.
            string nodoActual = nodosNoVisitados
                .OrderBy(n => distancias.GetValueOrDefault(n, double.MaxValue))
                .FirstOrDefault();

            if (nodoActual == null || distancias[nodoActual] == double.MaxValue)
                break; // No hay más nodos alcanzables o conectados.

            nodosNoVisitados.Remove(nodoActual);

            // Si llegamos al destino, se puede terminar anticipadamente.
            if (nodoActual == destino)
                break;

            // 2. Relajación de aristas
            if (redVuelos.ContainsKey(nodoActual))
            {
                foreach (var vuelo in redVuelos[nodoActual])
                {
                    double nuevaDistancia = distancias[nodoActual] + vuelo.Costo;
                    string destinoVecino = vuelo.CiudadDestino;
                    
                    // Condición de Relajación: Si encontramos un camino más corto, actualizamos.
                    if (nuevaDistancia < distancias.GetValueOrDefault(destinoVecino, double.MaxValue))
                    {
                        distancias[destinoVecino] = nuevaDistancia;
                        rutasPrevias[destinoVecino] = nodoActual; // Establece el predecesor
                    }
                }
            }
        }
        
        // 3. Reportería de la solución
        ConstruirYRreportarRuta(origen, destino, distancias, rutasPrevias);
    }

    // Reconstruye y presenta la ruta óptima mediante backtracking.
    private void ConstruirYRreportarRuta(string origen, string destino, 
                                        Dictionary<string, double> distancias, 
                                        Dictionary<string, string> rutasPrevias)
    {
        if (distancias[destino] == double.MaxValue)
        {
            Console.WriteLine($"\n❌ No se encontró una ruta directa o conectada de {origen} a {destino}.");
            return;
        }

        var ruta = new Stack<string>();
        string paso = destino;
        
        // Backtracking desde el destino hasta el origen usando rutasPrevias
        while (paso != null)
        {
            ruta.Push(paso);
            // Si la clave no existe o es nula, se detiene
            if (!rutasPrevias.ContainsKey(paso) || rutasPrevias[paso] == null) break;
            paso = rutasPrevias[paso];
        }
        
        // Verifica si la ruta empieza en el origen (Control de errores)
        if (ruta.Count == 0 || ruta.Peek() != origen)
        {
             Console.WriteLine($"\n❌ Error: La ruta no pudo ser reconstruida completamente.");
             return;
        }

        Console.WriteLine($"\n✅ Ruta más barata encontrada de {origen} a {destino}:");
        Console.WriteLine($"Costo Total Mínimo: ${distancias[destino]:F2}");
        Console.Write("Ruta: ");
        Console.WriteLine(string.Join(" -> ", ruta.ToArray()));
    }
    
    // Función de reportería para visualizar el grafo (estructura de adyacencia).
    public void VisualizarGrafo()
    {
        Console.WriteLine("\n=============================================");
        Console.WriteLine("--- Red de Vuelos (Grafo Dirigido Ponderado) ---");
        Console.WriteLine("=============================================");
        foreach(var origen in redVuelos.Keys)
        {
            if (redVuelos.GetValueOrDefault(origen)?.Any() == true)
            {
                Console.Write($"Desde {origen}: ");
                var rutas = redVuelos[origen].Select(v => $"{v.CiudadDestino} [Costo: ${v.Costo:F2}]");
                Console.WriteLine(string.Join("; ", rutas));
            }
            else
            {
                 Console.WriteLine($"Desde {origen}: (No hay vuelos salientes)");
            }
        }
        Console.WriteLine("=============================================");
    }
}