using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teachers.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public int LessonId { get; set; }
        public string Status { get; set; } // был или не был преподаватель
    }
}