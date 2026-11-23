using BaseDatos;
using BaseDatos.Documents;
using DnsClient.Protocol;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace BaseDatos.Repositories;

public class InstrumentosRepository : Repository
{
     private readonly IMongoCollection<Instrumentos> instrumentos;

    public InstrumentosRepository(IMongoClient client, IOptions<MongoDbSettings> options) : base(client, options)
    {
        var db = client.GetDatabase(options.Value.DatabaseName);
       this.instrumentos = db.GetCollection<Instrumentos>("Instrumentos-musicales");
    }
    
    public async Task<List<Instrumentos>> ListarTodos()
    {
        var instrumentos = await this.instrumentos.FindAsync(x => true);
        return instrumentos.ToList();
    }

    public async Task<List<Instrumentos>> ListarPorMarca(string marca)
{
    var instrumentos = await this.instrumentos.FindAsync(
        x => x.Marca == marca
    );

    return instrumentos.ToList();
}
}