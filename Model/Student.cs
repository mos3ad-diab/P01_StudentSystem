using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace P01_StudentSystem.Model
{
    internal class Student
    {
        public int studentId { get; set; }
        [Unicode (true)]
        public string Name { get; set; }
        [MaxLength(100)]
        public string? PhoneNumber { get; set; }
        [MaxLength(10)]
        [Unicode(false)]
        public DateTime RegisteredOn { get; set; }
        public DateTime? Birthday { get; set; }


        public List<HomeWork> homeWorkSubmissions { get; set; }

        public List<Cousre> Cousres { get; set; }
    }
}
