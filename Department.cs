using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LB4
{
    public class Department : INameable, ICountable, IItemList
    {
        public string Name { get; set; }
        public List<Subject> Subjects { get; set; } = new List<Subject>();

        public Department(string name)
        {
            Name = name;
        }

        public string GetName() => Name;
        public int GetCount() => Subjects.Count;
        public string GetItemsInfo()
        {
            var items = Subjects.Select(s => s.GetName());
            return $"Предметы: {string.Join(", ", items)}";
        }


        public override string ToString()
        {
            return $"Кафедра: {Name}, Предметов: {Subjects.Count}";
        }
    }
}
