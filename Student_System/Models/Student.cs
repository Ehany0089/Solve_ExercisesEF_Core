using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Student_System.Models
{
   public class Student
    {
        public int StudentId {  get; set; }

      
        [MaxLength(100)]
        public string Name {  get; set; }

        [Unicode(false)]
        [MaxLength(10)]
        public string? PhoneNumber {  get; set; }
        public DateTime Birthday {  get; set; }
        public ICollection<Homework> Homeworks { get; set; }

        public ICollection<StudentCourse> StudentCourses { get; set; }

    }
}
