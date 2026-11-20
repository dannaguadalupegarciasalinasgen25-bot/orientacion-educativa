using MongoDB.Bson;

namespace BaseDatos.Documents; 

public class Libro
{
    public ObjectId Id { get; set; }
    
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public string Editorial { get; set; } = string.Empty;
    public int AnoPublicacion { get; set; }
    public string GeneroLiterario { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
}

