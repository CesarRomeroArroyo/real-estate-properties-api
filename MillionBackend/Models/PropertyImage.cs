using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MillionBackend.Models;

public class PropertyImage
{
    [BsonElement("idPropertyImage")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? IdPropertyImage { get; set; }

    [BsonElement("file")]
    public string File { get; set; } = string.Empty;

    [BsonElement("enabled")]
    public bool Enabled { get; set; } = true;
}

