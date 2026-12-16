using Labb3Skola.Models;
using System;
using System.Linq;
using System.Text;

namespace Labb3Skola
{
    internal class Menus
    {
        public static void ShowLogo()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Clear();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(" ██████╗██╗  ██╗ █████╗ ███████╗ ██████╗ ██████╗ ██████╗ ███████╗");
            Console.WriteLine("██╔════╝██║  ██║██╔══██╗██╔════╝██╔════╝██╔═══██╗██╔══██╗██╔════╝");
            Console.WriteLine("██║     ███████║███████║███████╗██║     ██║   ██║██████╔╝█████╗  ");

            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("██║     ██╔══██║██╔══██║╚════██║██║     ██║   ██║██╔══██╗██╔══╝  ");
            Console.WriteLine("╚██████╗██║  ██║██║  ██║███████║╚██████╗╚██████╔╝██║  ██║███████╗");
            Console.WriteLine(" ╚═════╝╚═╝  ╚═╝╚═╝  ╚═╝╚══════╝ ╚═════╝ ╚═════╝ ╚═╝  ╚═╝╚══════╝");

            Console.ResetColor();
        }

        public static void StartMenu()
        {
            ShowLogo();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("                        V Ä L K O M M E N");

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("                    Chas Academys skoldatabas");

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("─────────────────────────────────────────────────────────────────");

            Console.ResetColor();
            Console.WriteLine();

            Console.WriteLine("[1] Elever");
            Console.WriteLine("[2] Personal");
            Console.WriteLine();
            Console.WriteLine("[0] Avsluta programmet");
            Console.WriteLine();
            Console.Write("Ange ditt val: ");
        }

        public static void StudentMenu()
        {
            int menuChoice = -1;

            while (menuChoice != 0)
            {
                ShowLogo();
                Console.WriteLine();

                Console.WriteLine("[1] Visa alla elever");
                Console.WriteLine("[2] Visa elever i en viss klass");
                Console.WriteLine("[3] Lägg till en ny elev");
                Console.WriteLine();
                Console.WriteLine("[0] Tillbaka till huvudmenyn");
                Console.WriteLine();
                Console.Write("Ange ditt val: ");

                if (!int.TryParse(Console.ReadLine(), out menuChoice))
                {
                    menuChoice = -1;
                }

                switch (menuChoice)
                {
                    case 1:
                        {
                            Console.Clear();


                            Console.WriteLine("[1] Sortera efter förnamn");
                            Console.WriteLine("[2] Sortera efter efternamn");
                            Console.WriteLine("[0] Visa utan sortering");
                            Console.WriteLine();
                            Console.Write("Ange ditt val: ");

                            if (!int.TryParse(Console.ReadLine(), out int sortBy) || sortBy < 0 || sortBy > 2)
                            {
                                Console.WriteLine("Ogiltigt val.");
                                break;
                            }

                            int sortOrder = 1;

                            if (sortBy != 0)
                            {
                                Console.WriteLine();
                                Console.WriteLine("[1] Stigande");
                                Console.WriteLine("[2] Fallande");
                                Console.Write("Ange ditt val: ");

                                if (!int.TryParse(Console.ReadLine(), out sortOrder) || sortOrder < 1 || sortOrder > 2)
                                {
                                    Console.WriteLine("Ogiltigt val.");
                                    break;
                                }
                            }

                            StudentManager.ShowAllStudents(sortBy, sortOrder);
                            break;
                        }

                    case 2:
                        {
                            Console.Clear();

                            using (var schoolContext = new SkolaContext())
                            {
                                var classes = schoolContext.Klassers.ToList();

                                if (classes.Count == 0)
                                {
                                    Console.WriteLine("Det finns inga klasser.");
                                    break;
                                }

                                foreach (var schoolClass in classes)
                                {
                                    Console.WriteLine($"{schoolClass.KlassId}. {schoolClass.Klassnamn}");
                                }

                                Console.Write("\nAnge klassens id: ");

                                if (!int.TryParse(Console.ReadLine(), out int classId))
                                {
                                    Console.WriteLine("Skriv ett giltigt heltal.");
                                    break;
                                }

                                var selectedClass = schoolContext.Klassers.Find(classId);

                                if (selectedClass == null)
                                {
                                    Console.WriteLine("Klassen finns inte.");
                                    break;
                                }

                                StudentManager.ShowStudentsByClass(classId);
                            }

                            break;
                        }

                    case 3:
                        {
                            Console.Clear();

                            Console.WriteLine("Ange elevens id");
                            if (!int.TryParse(Console.ReadLine(), out int studentId))
                            {
                                Console.WriteLine("Skriv ett giltigt heltal.");
                                break;
                            }

                            Console.WriteLine("Ange förnamn");
                            var firstName = Console.ReadLine();

                            Console.WriteLine("Ange efternamn");
                            var lastName = Console.ReadLine();

                            Console.WriteLine("Ange personnummer");
                            var personalNumber = Console.ReadLine();

                            Console.WriteLine("Ange klassens id");
                            if (!int.TryParse(Console.ReadLine(), out int klassId))
                            {
                                Console.WriteLine("Skriv ett giltigt heltal.");
                                break;
                            }

                            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(personalNumber))
                            {
                                Console.WriteLine("Fyll i alla elevens uppgifter.");
                                break;
                            }

                            using (var schoolContext = new SkolaContext())
                            {
                                if (schoolContext.Elevers.Find(studentId) != null)
                                {
                                    Console.WriteLine("Elevens id används redan.");
                                    break;
                                }

                                var query = from student in schoolContext.Elevers
                                            where student.Personnummer == personalNumber
                                            select student;

                                var students = query.ToList();

                                if (students.Count > 0)
                                {
                                    Console.WriteLine("Personnumret finns redan registrerat.");
                                    break;
                                }

                                if (schoolContext.Klassers.Find(klassId) == null)
                                {
                                    Console.WriteLine("Klassen finns inte.");
                                    break;
                                }
                            }

                            StudentManager.AddStudent(studentId, firstName, lastName, personalNumber, klassId);

                            Console.WriteLine("Eleven har sparats.");
                            break;
                        }

                    case 0:
                        break;

                    default:
                        Console.WriteLine("Ogiltigt val.");
                        break;
                }

                if (menuChoice != 0)
                {
                    Console.WriteLine("\nTryck valfri tangent för att återgå till elevmenyn.");
                    Console.ReadKey(true);
                }
            }
        }

        public static void StaffMenu()
        {
            int menuChoice = -1;

            while (menuChoice != 0)
            {
                ShowLogo();
                Console.WriteLine();

                Console.WriteLine("[1] Visa personal");
                Console.WriteLine("[2] Lägg till ny personal");
                Console.WriteLine();
                Console.WriteLine("[0] Tillbaka till huvudmenyn");
                Console.WriteLine();
                Console.Write("Ange ditt val: ");

                if (!int.TryParse(Console.ReadLine(), out menuChoice))
                {
                    menuChoice = -1;
                }

                switch (menuChoice)
                {
                    case 1:
                        {
                            Console.Clear();

                            Console.WriteLine("Ange befattning, exempelvis Lärare.");
                            Console.WriteLine("Tryck Enter för att visa alla anställda.");

                            var staffPosition = Console.ReadLine();

                            if (string.IsNullOrWhiteSpace(staffPosition))
                            {
                                StaffManager.ShowStaff();
                            }
                            else
                            {
                                StaffManager.ShowStaff(staffPosition);
                            }

                            break;
                        }

                    case 2:
                        {
                            Console.Clear();

                            Console.WriteLine("Ange personal-id");
                            if (!int.TryParse(Console.ReadLine(), out int staffId))
                            {
                                Console.WriteLine("Skriv ett giltigt heltal.");
                                break;
                            }

                            Console.WriteLine("Ange förnamn");
                            var staffFirstName = Console.ReadLine();

                            Console.WriteLine("Ange efternamn");
                            var staffLastName = Console.ReadLine();

                            Console.WriteLine("Ange befattning");
                            var staffPosition = Console.ReadLine();

                            if (string.IsNullOrWhiteSpace(staffFirstName) || string.IsNullOrWhiteSpace(staffLastName) || string.IsNullOrWhiteSpace(staffPosition))
                            {
                                Console.WriteLine("Fyll i alla uppgifter.");
                                break;
                            }

                            using (var schoolContext = new SkolaContext())
                            {
                                if (schoolContext.Personals.Find(staffId) != null)
                                {
                                    Console.WriteLine("Personal-id används redan.");
                                    break;
                                }
                            }

                            StaffManager.AddStaff(staffId, staffFirstName, staffLastName, staffPosition);

                            Console.WriteLine("Personalen har sparats.");
                            break;
                        }

                    case 0:
                        break;

                    default:
                        Console.WriteLine("Ogiltigt val.");
                        break;
                }

                if (menuChoice != 0)
                {
                    Console.WriteLine("\nTryck valfri tangent för att återgå till personalmenyn.");
                    Console.ReadKey(true);
                }
            }
        }
    }
}