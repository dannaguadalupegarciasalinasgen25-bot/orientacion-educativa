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
        var list = await repository.ListarPasesAlumno(25328051050220);
        int cantidadPasesEsperados = 2;
        Assert.That(list.Count == cantidadPasesEsperados, $"Se esperaban {cantidadPasesEsperados} pases de salida, pero se obtuvieron {list.Count}");
    }
}
