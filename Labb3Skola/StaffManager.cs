using Labb3Skola.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labb3Skola
{
    internal class StaffManager
    {

        public static void ShowStaff(string staffPosition = "")
        {
            Console.Clear();

            using (var schoolContext = new SkolaContext())
            {
                var query = from staff in schoolContext.Personals
                            select staff;

                if (!string.IsNullOrWhiteSpace(staffPosition))
                {
                    staffPosition = staffPosition.Trim();

                    query = from staff in query
                            where staff.Befattning == staffPosition
                            select staff;
                }

                var staffList = query.ToList();

                if (staffList.Count == 0)
                {
                    Console.WriteLine("Det finns ingen personal att visa.");
                }


                foreach (var staff in staffList)
                {
                    Console.WriteLine($"Personal-id {staff.PersonalId}");
                    Console.WriteLine($"Namn {staff.Fornamn} {staff.Efternamn}");
                    Console.WriteLine($"Befattning {staff.Befattning}");
                    Console.WriteLine("---------------------------------------------------");
                }
            }


        }

        public static void AddStaff(int staffId, string staffFirstName, string staffLastName, string staffPosition)
        {
            Console.Clear();
            var newStaff = new Personal();

            newStaff.PersonalId = staffId;

            newStaff.Fornamn = staffFirstName;

            newStaff.Efternamn = staffLastName;

            newStaff.Befattning = staffPosition;

            using (var schoolContext = new SkolaContext())
            {
                schoolContext.Personals.Add(newStaff);
                schoolContext.SaveChanges();
            }

        }



    }
}
