using BaseDatos.Documents;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
namespace BaseDatos.Repositories;

public class LibrosRepository : Repository
{
    private readonly IMongoCollection<Libro> libros;

    public LibrosRepository(IMongoClient client, IOptions<MongoDbSettings> options) 
        : base(client, options)
    {
        var db = client.GetDatabase(options.Value.DatabaseName);
        this.libros = db.GetCollection<Libro>("Libros");
    }

    public async Task<List<Libro>> ListarTodos()
    {
        return await libros.Find(x => true).ToListAsync();
    }

    public async Task<Libro?> ObtenerLibroPorISBN(string isbn)
    {
        return await libros.Find(x => x.ISBN == isbn).FirstOrDefaultAsync();
    }
}
