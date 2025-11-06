using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mp2
{
    public class Book
    {
        public string title { get; set; }   
        public Genre genre { get; set; }
        List<Author> authorList = new List<Author>(); 



        public enum Genre 
        { 
            Drama,
            Romance,
            Action,
            SF,
            Fantasy,
            Thriller,
            Horror,
            Mystery
        }

    }
}
