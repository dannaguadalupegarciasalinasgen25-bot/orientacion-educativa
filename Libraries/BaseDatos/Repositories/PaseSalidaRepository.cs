using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using BaseDatos.Documents;
using MongoDB.Bson;

namespace BaseDatos.Repositories;

public class PaseSalidaRepository : Repository
{
    private readonly IMongoCollection<PaseSalida> pases;  
    public PaseSalidaRepository(IMongoClient client, IOptions<MongoDbSettings> options) : base(client, options)
    {
        var db = client.GetDatabase(options.Value.DatabaseName);
        this.pases = db.GetCollection<PaseSalida>("pases-salida");
    }

    public async Task Insertar(PaseSalida item)
    {
        await this.pases.InsertOneAsync(item);
    }

    

    public async Task Eliminar (ObjectId id)
    {
        await this.pases.DeleteOneAsync(x => x.Id == id);
    }

    public async Task<PaseSalida> Consultar (ObjectId id)
    {
        var respuesta = await this.pases.FindAsync(x => x.Id == id);
        var pase = await respuesta.FirstOrDefaultAsync();
        return pase;
    }

    public async Task<List<PaseSalida>> ListarPasesAlumno (long numControl)
    {
        var respuesta = await this.pases.FindAsync(x => x.NumControl == numControl);
        var pases = await respuesta.ToListAsync();
        return pases;
    }

    public async Task Modificar(PaseSalidaModificar item)
    {
         await this.pases.UpdateOneAsync(
            x => x.Id == item.Id, 
            Builders<PaseSalida>.Update
            .Set(x => x.Fecha, item.Fecha)
            .Set(x => x.Motivo, item.Motivo)
            .Set(x => x.NombreTutor, item.NombreTutor)
            .Set(x => x.Parentesco, item.Parentesco)
            .Set(x => x.Telefono, item.Telefono)
            .Set(x => x.Comentarios, item.Comentarios)
            );
    }
}
