using BaseDatos.Documents;
using BaseDatos.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace BaseDatos;
public class PasesSalidaRepositoryTest
{
    private IServiceProvider serviceProvider;

    [SetUp]
    public void Setup()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", false)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.Configure<MongoDbSettings>(configuration.GetSection("MongoDb"));

        services.AddSingleton<IMongoClient>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
            return new MongoClient(settings.ConnectionString);
        });

        services.AddTransient<PaseSalidaRepository>();

        this.serviceProvider = services.BuildServiceProvider();
    }

    [TearDown]
    public void TearDown()
    {
        if(this.serviceProvider is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }

    //1. Listar pases de salida de un alumno existente
    [Test] 
    public async Task ListarPasesAlumno()
    {
        var repository = this.serviceProvider.GetRequiredService<PaseSalidaRepository>();
        var list = await repository.ListarPasesAlumno(25328051050223);
        int cantidadPasesEsperados = 2;
        Assert.That(list.Count == cantidadPasesEsperados, $"Se esperaban {cantidadPasesEsperados} pases de salida, pero se obtuvieron {list.Count}");
    }

    [Test]
    public async Task ObtenerPase()
    {
       var repository = this.serviceProvider.GetRequiredService<PaseSalidaRepository>();
       ObjectId id = ObjectId.Parse("6afbba962b083811cbd1440b");
       var pase = await repository.Consultar(id);
       Assert.That(pase is not null, "No se encontro el pase con el ID proporcionado"); 
    }

    [Test]
    public async Task Insertar()
    {
        var repository = this.serviceProvider.GetRequiredService<PaseSalidaRepository>();
        PaseSalida pase = new PaseSalida();
        pase.Carrera = "Mecanica Industrial"; 
        pase.Fecha = new DateTime(2024, 11, 1, 9, 15, 0); 
        pase.Grupo = "B";
        pase.Motivo = "Cuestiones Familiares";
        pase.NombreTutor = "Sr. Breton"; 
        pase.NumControl = 12151108; 
        pase.Parentesco = "Padre" ;
        pase.Semestre = 3; 
        pase.Telefono = "833 121 110"; 
        
        await repository.Insertar(pase);
    }


    [Test]
    public async Task Modificar()
    {
        var repository = this.serviceProvider.GetRequiredService<PaseSalidaRepository>();
        PaseSalidaModificar pase = new PaseSalidaModificar();
        pase.Id = ObjectId.Parse("6afc6996443daf23f0e56de3");
        pase.Fecha = new DateTime(2024, 10, 21, 9, 15, 0); 
        pase.Motivo = "Cuestiones Familiares";
        pase.NombreTutor = "Sr. Breton"; 
        pase.Parentesco = "Padre" ;
        pase.Telefono = "833 121 115";
        pase.Comentarios = "La familia tuvo que salir por cuestion de deportes";
        await repository.Modificar(pase);
    }


    [Test]
    public async Task Eliminar()
    {
        var repository = this.serviceProvider.GetRequiredService<PaseSalidaRepository>();
        ObjectId id = ObjectId.Parse("6afc6996443daf23f0e56de3");


        await repository.Eliminar(id);
    }

}
