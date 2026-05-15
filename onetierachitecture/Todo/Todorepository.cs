using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace Todo
{
    public class Todorepository
    {
        private readonly List<Todo> _todos = new();
        private int _nextId;
        private readonly string _filePath = "todo.txt";

        public Todorepository()
        {
            LoadFromFile();
        }

        public void LoadFromFile()
        {
            if (!File.Exists(_filePath)) return;
            foreach (var line in File.ReadAllLines(_filePath))
            {
                var item = Todo.FromFileString(line);
                _todos.Add(item);
                if (item.Id >= _nextId)
                {
                    _nextId = item.Id + 1;
                }
            }
            Public void SaveChanges()
            {
                           File.WriteAllLines(_filePath, _todos.Select(t => t.ToFileString()));
            }
        Public List<Todo> GetAll()=> _todos;
        public Todo Add (string title )
            {
            var todo = new Todo
            {
                Id = _nextId++,
                Title = title,
                IsSuccess = false
            };
            _todos.Add(todo);
            SaveChanges();
            return todo;

        }
    public bool Delete(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) ;
            {
                _todos.Remove(todo);
                SaveChanges();
                return true;
            }
            return false;
        }
        public bool MarkAsSuccess(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) return false;
            todo.IsSuccess = true;
            SaveChanges();
            return true;
        }
    public bool Toggle (int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) return false;
            todo.IsSuccess = !todo.IsSuccess;
            SaveChanges();
            return true;
        }

        internal List<Todo> GetAll()
        {
            throw new NotImplementedException();
        }

        internal bool Update(int id, bool isSuccess)
        {
            throw new NotImplementedException();
        }
    }
}
