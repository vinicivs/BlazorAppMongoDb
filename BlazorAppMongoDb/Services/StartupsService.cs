using Microsoft.Extensions.Options;
using MongoDB.Driver;
using BlazorAppMongoDb.Models;

namespace BlazorAppMongoDb.Services
{
    public class StartupsService
    {
        private readonly IMongoCollection<Startup> _startupsCollection;

        public StartupsService(IOptions<StartupStoreDatabaseSettings> settings)
        {
            var mongoClient = new MongoClient(settings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(settings.Value.DatabaseName);
            _startupsCollection = mongoDatabase.GetCollection<Startup>(
                settings.Value.Startup_logCollectionName);
        }

        // Ler (lista)
        public async Task<List<Startup>> GetAsync() =>
            await _startupsCollection.Find(_ => true).ToListAsync();

        // Ler (único)
        public async Task<Startup?> GetAsync(string id) =>
            await _startupsCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

        // Criar
        public async Task CreateAsync(Startup newStartup) =>
            await _startupsCollection.InsertOneAsync(newStartup);

        // Atualizar
        public async Task UpdateAsync(string id, Startup updatedStartup) =>
            await _startupsCollection.ReplaceOneAsync(x => x.Id == id, updatedStartup);

        // Excluir
        public async Task RemoveAsync(string id) =>
            await _startupsCollection.DeleteOneAsync(x => x.Id == id);
    }
}
