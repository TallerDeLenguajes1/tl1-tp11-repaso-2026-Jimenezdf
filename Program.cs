
using System.Text.Json;

var opciones = new JsonSerializerOptions 
{ 
    PropertyNameCaseInsensitive = true,
    WriteIndented = true 
};

string jsonOriginal = File.ReadAllText("productos1.json");

List<Producto> listaOriginal = JsonSerializer.Deserialize<List<Producto>>(jsonOriginal, opciones);

List<ProductoReporte> listaNueva = new List<ProductoReporte>();

foreach (var prod in listaOriginal)
{
    ProductoReporte nuevoProd = new ProductoReporte();
    
    nuevoProd.Nombre = prod.Nombre;
    nuevoProd.ValorTotalStock = prod.Precio * prod.Stock;
    nuevoProd.NecesitaRepo = prod.Stock < 3; 
    
    listaNueva.Add(nuevoProd);
}

string jsonReporte = JsonSerializer.Serialize(listaNueva, opciones);

File.WriteAllText("Reporte.json", jsonReporte);

Console.WriteLine("¡El archivo Reporte.json se generó con éxito!");
