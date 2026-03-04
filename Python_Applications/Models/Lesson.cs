using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Python_Applications.Models
{
    public class Lesson
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public int Order_Number { get; set; }
        public string ContentMd { get; set; }
        public int EstimatedTimeMinutes { get; set; }

        public Lesson() { }
    }
}
