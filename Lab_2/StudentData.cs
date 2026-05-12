using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Lab_2
{
    public class StudentData
    {
        private readonly IMongoCollection<Student> _students;

        public StudentData(
            string? connectionString = null,
            string databaseName = "studentmanager",
            string collectionName = "students")
        {
            connectionString ??= Environment.GetEnvironmentVariable("MONGODB_CONNECTION_STRING")
                ?? "mongodb://localhost:27017";

            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);
            _students = database.GetCollection<Student>(collectionName);
        }

        public List<Student> GetAllStudents()
        {
            return _students.Find(_ => true).ToList();
        }

        public Student? GetStudentById(int id)
        {
            return _students.Find(s => s.Id == id).FirstOrDefault();
        }

        public void AddStudent(Student student)
        {
            _students.InsertOne(student);
        }

        public bool UpdateStudent(int id, Student updatedStudent)
        {
            updatedStudent.Id = id;
            var result = _students.ReplaceOne(s => s.Id == id, updatedStudent);
            return result.MatchedCount > 0;
        }

        public bool DeleteStudent(int id)
        {
            var result = _students.DeleteOne(s => s.Id == id);
            return result.DeletedCount > 0;
        }

        public List<Student> SearchByName(string name)
        {
            var filter = Builders<Student>.Filter.Regex(s => s.Name, ToCaseInsensitiveRegex(name));
            return _students.Find(filter).ToList();
        }

        public List<Student> SearchByAddress(string address)
        {
            var filter = Builders<Student>.Filter.Regex(s => s.Address, ToCaseInsensitiveRegex(address));
            return _students.Find(filter).ToList();
        }

        public List<Student> SearchByGrade(double grade)
        {
            return _students.Find(s => s.Grade == grade).ToList();
        }

        private static BsonRegularExpression ToCaseInsensitiveRegex(string value)
        {
            var escapedValue = System.Text.RegularExpressions.Regex.Escape(value);
            return new BsonRegularExpression(escapedValue, "i");
        }
    }
}
