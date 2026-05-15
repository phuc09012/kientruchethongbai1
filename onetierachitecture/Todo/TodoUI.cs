using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todo
{
    public class TodoUI
    {
        private readonly Todoservice todoservice = new();
        private object _service;

        public void ShowTodos()
        {
            Console.WriteLine("1. danh sách công viẹc ");
            foreach (var item in _service.GetAllTodo())
            {
                Console.WriteLine(item.ToString());
            }

        }
        public void showMenu()
        {
            Console.WriteLine("1. Thêm công việc");
            Console.WriteLine("2. Xóa công việc");
            Console.WriteLine("3. Cập nhật công việc");
            Console.WriteLine("4. Chuyển trạng thái công việc");
            Console.WriteLine("5. Thoát");
            Console.WriteLine("chon ");
        }
        public void Delete()
        {
            Console.WriteLine("nhập id muon xoa");
            int id = int.Parse(Console.ReadLine());
            _service.RemoveTodo(id);
        }
        public void Add()
        {
            Console.WriteLine("nhập tiêu đề công việc");
            string title = Console.ReadLine();
            _service.AddTodo(title);
        }
        public void Toggle()
        {
            Console.WriteLine("nhập id muon chuyển trạng thái");
            int id = int.Parse(Console.ReadLine());
            _service.ToggleTodo(id);
        }
        public void Update()
            {
            Console.WriteLine("nhập id muon cập nhật");
            int id = int.Parse(Console.ReadLine());
            Console.WriteLine("nhập trạng thái mới (true/false)");
            bool isSuccess = bool.Parse(Console.ReadLine());
            _service.UpdateTodo(id, isSuccess);
        }
        public void run()
        {
            while (true)
            {
                Console.Clear();
                ShowTodos();
                showMenu();
                string choice = Console.ReadLine();
                switch (choice)
                {
                    default:
                        Console.WriteLine("lựa chọn không hợp lệ");
                        break;
                }
            }
            Console.WriteLine("nhan nut bat ki de tiep tuc");
            Console.ReadKey();
        }
    }
}
