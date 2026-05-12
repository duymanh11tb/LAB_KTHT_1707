using Lab_2;
using System;
using System.Collections.Generic;

namespace Lab_2
{
    public class StudentUI
    {
        private readonly StudentLogic _logic;

        public StudentUI(StudentLogic logic)
        {
            _logic = logic;
        }

        public void Run()
        {
            while (true)
            {
                DisplayMenu();
                string choice = GetInput("Nhập lựa chọn của bạn: ");

                try
                {
                    switch (choice)
                    {
                        case "1":
                            DisplayAllStudents();
                            break;
                        case "2":
                            AddStudent();
                            break;
                        case "3":
                            UpdateStudent();
                            break;
                        case "4":
                            DeleteStudent();
                            break;
                        case "5":
                            SearchStudents();
                            break;
                        case "6":
                            Console.WriteLine("Tạm biệt!");
                            return;
                        default:
                            Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng thử lại.\n");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi: {ex.Message}\n");
                }
            }
        }

        private void DisplayMenu()
        {
            Console.WriteLine("\n===== Hệ Thống Quản Lý Sinh Viên =====");
            Console.WriteLine("1. Hiển thị danh sách sinh viên");
            Console.WriteLine("2. Thêm sinh viên mới");
            Console.WriteLine("3. Cập nhật sinh viên");
            Console.WriteLine("4. Xoá sinh viên");
            Console.WriteLine("5. Tìm kiếm sinh viên");
            Console.WriteLine("6. Thoát");
            Console.WriteLine("=====================================");
        }

        private void DisplayAllStudents()
        {
            Console.WriteLine("\n--- Danh Sách Sinh Viên ---");
            var students = _logic.GetAllStudents();

            if (students.Count == 0)
            {
                Console.WriteLine("Không có sinh viên nào.");
            }
            else
            {
                foreach (var student in students)
                {
                    Console.WriteLine(student);
                }
            }
            Console.WriteLine();
        }

        private void AddStudent()
        {
            Console.WriteLine("\n--- Thêm Sinh Viên Mới ---");
            int id = GetIntInput("Nhập Mã Số Sinh Viên: ");
            string name = GetInput("Nhập Họ Tên: ");
            string email = GetInput("Nhập Email: ");
            string address = GetInput("Nhập Địa Chỉ: ");
            int age = GetIntInput("Nhập Tuổi: ");
            double grade = GetDoubleInput("Nhập Điểm (0-10): ");

            _logic.AddStudent(id, name, email, address, age, grade);
            Console.WriteLine("Thêm sinh viên thành công!\n");
        }

        private void UpdateStudent()
        {
            Console.WriteLine("\n--- Cập Nhật Sinh Viên ---");
            int id = GetIntInput("Nhập Mã Số Sinh Viên cần cập nhật: ");

            var student = _logic.GetStudentById(id);
            if (student == null)
            {
                Console.WriteLine("Không tìm thấy sinh viên.\n");
                return;
            }

            Console.WriteLine($"Thông tin hiện tại: {student}");
            string name = GetInput("Nhập Họ Tên mới: ");
            string email = GetInput("Nhập Email mới: ");
            string address = GetInput("Nhập Địa Chỉ mới: ");
            int age = GetIntInput("Nhập Tuổi mới: ");
            double grade = GetDoubleInput("Nhập Điểm mới (0-10): ");

            _logic.UpdateStudent(id, name, email, address, age, grade);
            Console.WriteLine("Cập nhật sinh viên thành công!\n");
        }

        private void DeleteStudent()
        {
            Console.WriteLine("\n--- Xoá Sinh Viên ---");
            int id = GetIntInput("Nhập Mã Số Sinh Viên cần xoá: ");

            var student = _logic.GetStudentById(id);
            if (student == null)
            {
                Console.WriteLine("Không tìm thấy sinh viên.\n");
                return;
            }

            Console.WriteLine($"Xoá: {student}");
            string confirm = GetInput("Bạn có chắc chắn không? (có/không): ");

            if (confirm.ToLower() == "có" || confirm.ToLower() == "c")
            {
                _logic.DeleteStudent(id);
                Console.WriteLine("Xoá sinh viên thành công!\n");
            }
            else
            {
                Console.WriteLine("Huỷ xoá.\n");
            }
        }

        private void SearchStudents()
        {
            Console.WriteLine("\n--- Tìm Kiếm Sinh Viên ---");
            Console.WriteLine("1. Tìm kiếm theo Mã Số");
            Console.WriteLine("2. Tìm kiếm theo Họ Tên");
            Console.WriteLine("3. Tìm kiếm theo Địa Chỉ");
            Console.WriteLine("4. Tìm kiếm theo Điểm");

            string choice = GetInput("Nhập loại tìm kiếm: ");

            try
            {
                switch (choice)
                {
                    case "1":
                        SearchById();
                        break;
                    case "2":
                        SearchByName();
                        break;
                    case "3":
                        SearchByAddress();
                        break;
                    case "4":
                        SearchByGrade();
                        break;
                    default:
                        Console.WriteLine("Loại tìm kiếm không hợp lệ.\n");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi tìm kiếm: {ex.Message}\n");
            }
        }

        private void SearchById()
        {
            int id = GetIntInput("Nhập Mã Số cần tìm: ");
            var student = _logic.GetStudentById(id);

            if (student == null)
            {
                Console.WriteLine("Không tìm thấy sinh viên.\n");
            }
            else
            {
                Console.WriteLine($"Tìm thấy: {student}\n");
            }
        }

        private void SearchByName()
        {
            string name = GetInput("Nhập Họ Tên cần tìm: ");
            var results = _logic.SearchByName(name);
            DisplaySearchResults(results);
        }

        private void SearchByAddress()
        {
            string address = GetInput("Nhập Địa Chỉ cần tìm: ");
            var results = _logic.SearchByAddress(address);
            DisplaySearchResults(results);
        }

        private void SearchByGrade()
        {
            double grade = GetDoubleInput("Nhập Điểm cần tìm: ");
            var results = _logic.SearchByGrade(grade);
            DisplaySearchResults(results);
        }

        private void DisplaySearchResults(List<Student> results)
        {
            if (results.Count == 0)
            {
                Console.WriteLine("Không tìm thấy sinh viên nào.\n");
            }
            else
            {
                Console.WriteLine($"Tìm thấy {results.Count} sinh viên:");
                foreach (var student in results)
                {
                    Console.WriteLine(student);
                }
                Console.WriteLine();
            }
        }

        private string GetInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? "";
        }

        private int GetIntInput(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int result))
                {
                    return result;
                }
                Console.WriteLine("Dữ liệu không hợp lệ. Vui lòng nhập một số nguyên.\n");
            }
        }

        private double GetDoubleInput(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double result))
                {
                    return result;
                }
                Console.WriteLine("Dữ liệu không hợp lệ. Vui lòng nhập một số thập phân.\n");
            }
        }
    }
}
