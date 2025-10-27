using System;

namespace ejercicioEnClase3GestionAcademica
{
    public class Student : Person
    {
        public string Course { get; set; }
        public double Grade { get; set; }

        public Student() { }

        public Student(string course, string id, string firstName, string lastName, double grade)
            : base(id, firstName, lastName)
        {
            Course = course;
            Grade = grade;
        }

        public string FullName => $"{FirstName} {LastName}";

        public override string ToString()
        {
            return $"{Course} | {ID} | {FullName} | {Grade:F2}";
        }
    }
}
