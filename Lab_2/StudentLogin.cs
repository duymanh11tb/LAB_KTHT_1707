using Lab_2;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab_2
{
    public class StudentLogic
    {
        private readonly StudentData _data;

        public StudentLogic(StudentData data)
        {
            _data = data;
        }

        public List<Student> GetAllStudents()
        {
            return _data.GetAllStudents().OrderBy(s => s.Id).ToList();
        }

        public Student? GetStudentById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Mã số sinh viên phải lớn hơn 0");

            return _data.GetStudentById(id);
        }

        public void AddStudent(int id, string name, string email, string address, int age, double grade)
        {
            ValidateStudent(id, name, email, address, age, grade);

            if (_data.GetStudentById(id) != null)
                throw new InvalidOperationException($"Sinh viên có mã số {id} đã tồn tại");

            var student = new Student(id, name, email, address, age, grade);
            _data.AddStudent(student);
        }

        public void UpdateStudent(int id, string name, string email, string address, int age, double grade)
        {
            ValidateStudent(id, name, email, address, age, grade);

            var student = _data.GetStudentById(id);
            if (student == null)
                throw new InvalidOperationException($"Không tìm thấy sinh viên có mã số {id}");

            var updatedStudent = new Student(id, name, email, address, age, grade);
            _data.UpdateStudent(id, updatedStudent);
        }

        public void DeleteStudent(int id)
        {
            var student = _data.GetStudentById(id);
            if (student == null)
                throw new InvalidOperationException($"Không tìm thấy sinh viên có mã số {id}");

            _data.DeleteStudent(id);
        }

        public List<Student> SearchByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Họ tên không được để trống");

            return _data.SearchByName(name);
        }

        public List<Student> SearchByAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Địa chỉ không được để trống");

            return _data.SearchByAddress(address);
        }

        public List<Student> SearchByGrade(double grade)
        {
            if (grade < 0 || grade > 10)
                throw new ArgumentException("Điểm phải từ 0 đến 10");

            return _data.SearchByGrade(grade);
        }

        private void ValidateStudent(int id, string name, string email, string address, int age, double grade)
        {
            if (id <= 0)
                throw new ArgumentException("Mã số sinh viên phải lớn hơn 0");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Họ tên không được để trống");

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("Định dạng email không hợp lệ");

            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Địa chỉ không được để trống");

            if (age < 15 || age > 100)
                throw new ArgumentException("Tuổi phải từ 15 đến 100");

            if (grade < 0 || grade > 10)
                throw new ArgumentException("Điểm phải từ 0 đến 10");
        }
    }
}
