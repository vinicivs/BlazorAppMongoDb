using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlazorAppMongoDb.Models
{
    [BsonIgnoreExtraElements]
    public class Startup
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("hostname")]
        public string HostName { get; set; } = null!;

        //[BsonElement("starttime")]
        //public DateTime StartTime { get; set; }
        //[BsonElement("starttimelocal")]
        //public string StartTimeLocal { get; set; } = null!;
        //public object Author { get; set; } = null!;
    }
}
