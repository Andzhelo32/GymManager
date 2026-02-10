using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace GymManager.Data.Models
{
    public class Member
    {
        [BsonId] // Това казва на Mongo: "Това е уникалното ID"
        [BsonRepresentation(BsonType.String)] // Пази GUID като текст, за да го четем лесно
        public Guid Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime RegistrationDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
