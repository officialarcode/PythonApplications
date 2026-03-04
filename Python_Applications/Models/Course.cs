using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Python_Applications.Models
{
    public class Course
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }

        public bool is_Publised;

        public Course(int id, string title, string description, string author, bool is_publised)
        {
            ID = id;
            Title = title;
            Description = description;
            Author = author;
            is_Publised = is_publised;
        }

        public Course() { }
    }
}
