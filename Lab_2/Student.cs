using MongoDB.Bson.Serialization.Attributes;

namespace Lab_2
{
    public class Student
    {
        [BsonId]
        public int Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("email")]
        public string Email { get; set; } = string.Empty;

        [BsonElement("address")]
        public string Address { get; set; } = string.Empty;

        [BsonElement("age")]
        public int Age { get; set; }

        [BsonElement("grade")]
        public double Grade { get; set; }

        public Student() { }

        public Student(int id, string name, string email, string address, int age, double grade)
        {
            Id = id;
            Name = name;
            Email = email;
            Address = address;
            Age = age;
            Grade = grade;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Email: {Email}, Address: {Address}, Age: {Age}, Grade: {Grade:F2}";
        }
    }
}
