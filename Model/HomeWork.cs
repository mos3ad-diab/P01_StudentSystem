using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudentSystem.Model
{
    enum ContnetType
    {
        Application,
        Pdf,
        Zip
    }
    internal class HomeWork
    {
        public int HomeWorkId { get; set; }

        [Unicode(false)]
        public string Content { get; set; }
        

        public ContnetType ContentType { get; set; }
        public DateTime SubmissionTime { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public Cousre Course { get; set;}

        }
}
