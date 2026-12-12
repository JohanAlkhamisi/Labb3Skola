using Labb3Skola.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labb3Skola
{
    internal class StudentManager
    {

        public static void ShowAllStudents(int sortBy = 0, int sortOrder = 1)
        {
            Console.Clear();

            using (var schoolContext = new SkolaContext())
            {
                var query = from student in schoolContext.Elevers
                            select student;

                if (sortBy == 1 && sortOrder == 1)
                {
                    query = from student in query
                            orderby student.Fornamn ascending
                            select student;
                }
                else if (sortBy == 1 && sortOrder == 2)
                {
                    query = from student in query
                            orderby student.Fornamn descending
                            select student;
                }
                else if (sortBy == 2 && sortOrder == 1)
                {
                    query = from student in query
                            orderby student.Efternamn ascending
                            select student;
                }
                else if (sortBy == 2 && sortOrder == 2)
                {
                    query = from student in query
                            orderby student.Efternamn descending
                            select student;
                }

                var students = query.ToList();

                foreach (var student in students)
                {
                    Console.WriteLine($"{student.Fornamn} {student.Efternamn}");
                }

            }
        }

        public static void ShowStudentsByClass(int classId)
        {
            Console.Clear();


            using (var schoolContext = new SkolaContext())
            {
                var query = from student in schoolContext.Elevers
                            where student.KlassId == classId
                            select student;

                var students = query.ToList();

                foreach (var student in students)
                {
                    Console.WriteLine($"{student.KlassId}. {student.Fornamn} {student.Efternamn}");
                }


            }

        }

        public static void AddStudent(int studentId, string firstName, string lastName, string personalNumber, int klassId)
        {
            Console.Clear();

            var newStudent = new Elever();

            newStudent.ElevId = studentId;

            newStudent.Fornamn = firstName;

            newStudent.Efternamn = lastName;

            newStudent.Personnummer = personalNumber;

            newStudent.KlassId = klassId;


            using (var schoolContext = new SkolaContext())
            {
                schoolContext.Elevers.Add(newStudent);
                schoolContext.SaveChanges();
            }

        }


    }
}
