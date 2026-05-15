using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todo
{
    public class Todoservice
    {
        private readonly Todorepository _repository =new();
        public List<Todo> GetAll() => _repository.GetAll();
        public Todo Add(string title) => _repository.Add(title);
        public bool Delete(int id) => _repository.Delete(id);
        public bool Uplate(int id, bool isSuccess) => _repository.Update(id, isSuccess);
        public bool Toggle (int id) => _repository.Toggle(id);
    }
}
