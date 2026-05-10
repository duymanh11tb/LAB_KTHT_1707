using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lab_1
{
    public class StudentData
    {
        private readonly string _filePath;
        private List<Student> _students;

        public StudentData(string filePath = "students.txt")
        {
            _filePath = filePath;
            _students = new List<Student>();
            LoadData();
        }

        public List<Student> GetAllStudents()
        {
            return new List<Student>(_students);
        }

        public Student GetStudentById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }

        public void AddStudent(Student student)
        {
            _students.Add(student);
            SaveData();
        }

        public bool UpdateStudent(int id, Student updatedStudent)
        {
            var student = GetStudentById(id);
            if (student == null) return false;

            student.Name = updatedStudent.Name;
            student.Email = updatedStudent.Email;
            student.Address = updatedStudent.Address;
            student.Age = updatedStudent.Age;
            student.Grade = updatedStudent.Grade;
            SaveData();
            return true;
        }

        public bool DeleteStudent(int id)
        {
            var student = GetStudentById(id);
            if (student == null) return false;

            _students.Remove(student);
            SaveData();
            return true;
        }

        public List<Student> SearchByName(string name)
        {
            return _students.Where(s => s.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }

        public List<Student> SearchByAddress(string address)
        {
            return _students.Where(s => s.Address.IndexOf(address, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }

        public List<Student> SearchByGrade(double grade)
        {
            return _students.Where(s => s.Grade == grade).ToList();
        }

        private void LoadData()
        {
            if (!File.Exists(_filePath))
            {
                return;
            }

            try
            {
                var lines = File.ReadAllLines(_filePath);
                _students.Clear();

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split('|');
                    if (parts.Length == 6 &&
                        int.TryParse(parts[0], out int id) &&
                        int.TryParse(parts[4], out int age) &&
                        double.TryParse(parts[5], out double grade))
                    {
                        _students.Add(new Student
                        {
                            Id = id,
                            Name = parts[1],
                            Email = parts[2],
                            Address = parts[3],
                            Age = age,
                            Grade = grade
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi tải dữ liệu: {ex.Message}");
            }
        }

        private void SaveData()
        {
            try
            {
                var lines = _students.Select(s =>
                    $"{s.Id}|{s.Name}|{s.Email}|{s.Address}|{s.Age}|{s.Grade}");

                File.WriteAllLines(_filePath, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lưu dữ liệu: {ex.Message}");
            }
        }
    }
}
