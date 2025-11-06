using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mp2
{
    public class Author
    {
        string name;
        string biography;
        List<Book> books=new List<Book>();
        public string Biography { get { return biography; } set { biography = value; } }
        public string Name { get { return name; } set { name = value; } }
       


    }
}
