using System;
using System.Collections.Generic;
using System.Text;

namespace Laba10Shakal
{
    public class Teacher
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime BirthDate { get; set; }
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Department { get; set; } = null!;
        public string AcademicDegree { get; set; } = null!;
        public DateTime StartDate { get; set; }
    }
}
