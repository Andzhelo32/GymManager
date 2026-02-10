using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace GymManager.Data.Models
{
    public class Subscription
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public Guid Id { get; set; }

        
        [BsonRepresentation(BsonType.String)]
        public Guid MemberId { get; set; }

        public string Type { get; set; } = string.Empty; 

        public decimal Price { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }
    }
}
