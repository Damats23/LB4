using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LB4
{
    public class Subject : INameable
    {
        public string Name { get; set; }

        public Subject(string name)
        {
            Name = name;
        }

        public string GetName() => Name;

        public override string ToString()
        {
            return Name;
        }
    }
}
