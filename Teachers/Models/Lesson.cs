using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teachers.Models
{
    public class Lesson
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public string TeacherName { get; set; }
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public DateTime DateTime { get; set; }
        public string Date => DateTime.ToString("yyyy-MM-dd");
        public string Time => DateTime.ToString("HH:mm");
    }
}