using MongoDB.Bson;

namespace BaseDatos.Documents;
public class Instrumentos 
{
    public ObjectId Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string TipoInstrumento { get; set; } = string.Empty;
    public string MaterialFabricacion { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public decimal Precio { get; set; }
}