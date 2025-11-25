using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LB4
{
    public class Institute
    {
        public string Name { get; set; }
        public List<Department> Departments { get; set; } = new List<Department>();

        public Institute(string name)
        {
            Name = name;
        }

        public override string ToString()
        {
            return $"Институт: {Name}, Кафедр: {Departments.Count}";
        }
    }
}
