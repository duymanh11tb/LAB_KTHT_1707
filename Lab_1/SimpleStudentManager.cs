using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab_1
{
    // Lớp đơn giản để quản lý sinh viên
    public class SimpleStudentManager
    {
        // Danh sách lưu trữ sinh viên trong bộ nhớ
        private List<Student> students = new List<Student>();

        // Hiển thị menu chính
        public void ShowMenu()
        {
            Console.WriteLine("\n===== QUẢN LÝ SINH VIÊN =====");
            Console.WriteLine("1. Xem danh sách sinh viên");
            Console.WriteLine("2. Thêm sinh viên mới");
            Console.WriteLine("3. Tìm kiếm sinh viên");
            Console.WriteLine("4. Cập nhật thông tin sinh viên");
            Console.WriteLine("5. Xoá sinh viên");
            Console.WriteLine("6. Thoát");
            Console.WriteLine("==============================");
            Console.Write("Chọn: ");
        }

        // 1. Xem tất cả sinh viên
        public void DisplayAllStudents()
        {
            Console.WriteLine("\n--- Danh sách sinh viên ---");

            if (students.Count == 0)
            {
                Console.WriteLine("Không có sinh viên nào trong danh sách!");
                return;
            }

            // In tiêu đề bảng
            Console.WriteLine("");
            Console.WriteLine(" ID     Tên              Email              Địa chỉ         Tuổi        Điểm ");
            Console.WriteLine("");

            // In từng sinh viên
            foreach (var student in students)
            {
                Console.WriteLine($"{student.Id,3} {student.Name,-12}   {student.Email,-21}{student.Address,-14}{student.Age,-5}{student.Grade,5:F1}");
            }

            Console.WriteLine("");
        }

        // 2. Thêm sinh viên mới
        public void AddNewStudent()
        {
            Console.WriteLine("\n--- Thêm Sinh Viên Mới ---");

            // Nhập Mã Số
            Console.Write("Nhập Mã Số Sinh Viên: ");
            int id = int.Parse(Console.ReadLine() ?? "0");

            // Kiểm tra Mã Số đã tồn tại chưa
            if (students.Any(s => s.Id == id))
            {
                Console.WriteLine("Mã số sinh viên đã tồn tại!");
                return;
            }

            // Nhập thông tin
            Console.Write("Nhập Họ Tên: ");
            string name = Console.ReadLine() ?? "";
            
            Console.Write("Nhập Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Nhập Địa Chỉ: ");
            string address = Console.ReadLine() ?? "";

            Console.Write("Nhập Tuổi: ");
            int age = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Nhập Điểm (0-10): ");
            double grade = double.Parse(Console.ReadLine() ?? "0");

            // Tạo sinh viên mới và thêm vào danh sách
            Student newStudent = new Student(id, name, email, address, age, grade);
            students.Add(newStudent);

            Console.WriteLine("Thêm sinh viên thành công!");
        }

        // 3. Tìm kiếm sinh viên
        public void SearchStudent()
        {
            Console.WriteLine("\n--- Tìm Kiếm Sinh Viên ---");
            Console.WriteLine("1. Tìm theo Mã Số");
            Console.WriteLine("2. Tìm theo Họ Tên");
            Console.WriteLine("3. Tìm theo Địa Chỉ");
            Console.Write("Chọn: ");

            string choice = Console.ReadLine() ?? "";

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
                default:
                    Console.WriteLine("Lựa chọn không hợp lệ!");
                    break;
            }
        }

        // Tìm theo Mã Số
        private void SearchById()
        {
            Console.Write("Nhập Mã Số Sinh Viên: ");
            int id = int.Parse(Console.ReadLine() ?? "0");

            Student found = students.FirstOrDefault(s => s.Id == id);

            if (found == null)
            {
                Console.WriteLine("Không tìm thấy sinh viên!");
            }
            else
            {
                Console.WriteLine($"\nTìm thấy: {found}");
            }
        }

        // Tìm theo Họ Tên
        private void SearchByName()
        {
            Console.Write("Nhập Họ Tên (hoặc một phần): ");
            string name = Console.ReadLine() ?? "";

            var results = students.Where(s => s.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("Không tìm thấy sinh viên nào!");
            }
            else
            {
                Console.WriteLine($"\nTìm thấy {results.Count} sinh viên:");
                foreach (var student in results)
                {
                    Console.WriteLine(student);
                }
            }
        }

        // Tìm theo Địa Chỉ
        private void SearchByAddress()
        {
            Console.Write("Nhập Địa Chỉ (hoặc một phần): ");
            string address = Console.ReadLine() ?? "";

            var results = students.Where(s => s.Address.Contains(address, StringComparison.OrdinalIgnoreCase)).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("Không tìm thấy sinh viên nào!");
            }
            else
            {
                Console.WriteLine($"\nTìm thấy {results.Count} sinh viên:");
                foreach (var student in results)
                {
                    Console.WriteLine(student);
                }
            }
        }

        // 4. Cập nhật thông tin sinh viên
        public void UpdateStudent()
        {
            Console.WriteLine("\n--- Cập Nhật Sinh Viên ---");
            Console.Write("Nhập Mã Số Sinh Viên cần cập nhật: ");
            int id = int.Parse(Console.ReadLine() ?? "0");

            Student student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                Console.WriteLine("Không tìm thấy sinh viên!");
                return;
            }

            Console.WriteLine($"Thông tin hiện tại: {student}");

            Console.Write("Nhập Họ Tên mới: ");
            student.Name = Console.ReadLine() ?? "";

            Console.Write("Nhập Email mới: ");
            student.Email = Console.ReadLine() ?? "";

            Console.Write("Nhập Địa Chỉ mới: ");
            student.Address = Console.ReadLine() ?? "";

            Console.Write("Nhập Tuổi mới: ");
            student.Age = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Nhập Điểm mới (0-10): ");
            student.Grade = double.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine("Cập nhật sinh viên thành công!");
        }

        // 5. Xoá sinh viên
        public void DeleteStudent()
        {
            Console.WriteLine("\n--- Xoá Sinh Viên ---");
            Console.Write("Nhập Mã Số Sinh Viên cần xoá: ");
            int id = int.Parse(Console.ReadLine() ?? "0");

            Student student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                Console.WriteLine("Không tìm thấy sinh viên!");
                return;
            }

            Console.WriteLine($"Xoá: {student}");
            Console.Write("Bạn có chắc chắn? (có/không): ");
            string confirm = Console.ReadLine() ?? "";

            if (confirm.ToLower() == "có" || confirm.ToLower() == "c")
            {
                students.Remove(student);
                Console.WriteLine("Xoá sinh viên thành công!");
            }
            else
            {
                Console.WriteLine("Huỷ xoá.");
            }
        }

        // Chạy chương trình
        public void Run()
        {
            // Thêm vài sinh viên mẫu
            students.Add(new Student(1, "Nguyễn Văn A", "a@email.com", "Hà Nội", 20, 8.5));
            students.Add(new Student(2, "Trần Thị B", "b@email.com", "TP HCM", 21, 9.0));
            students.Add(new Student(3, "Lê Văn C", "c@email.com", "Đà Nẵng", 19, 7.5));

            while (true)
            {
                ShowMenu();
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        DisplayAllStudents();
                        break;
                    case "2":
                        AddNewStudent();
                        break;
                    case "3":
                        SearchStudent();
                        break;
                    case "4":
                        UpdateStudent();
                        break;
                    case "5":
                        DeleteStudent();
                        break;
                    case "6":
                        Console.WriteLine("\nTạm biệt!");
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }
            }
        }
    }
}
