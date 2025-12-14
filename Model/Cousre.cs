using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace P01_StudentSystem.Model
{
    internal class Cousre
    {
        public int CousreId { get; set; }

        [MaxLength(80)]
        public string Name { get; set; }
        
        public string? Description { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        [Precision(10, 2)]
        public decimal Price { get; set; }
        
        public List<Resourse> Resourses { get; set; }
        public List<HomeWork> HomeWorks { get; set; }
        public List<Student> StudentsEnrolled { get; set; }

    }
}