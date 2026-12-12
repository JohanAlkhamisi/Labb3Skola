using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labb3Skola
{
    internal class SchoolApp
    {
        public static void Run()
        {
            int menuChoice = -1;

            while (menuChoice != 0)
            {
                Menus.StartMenu();

                if (!int.TryParse(Console.ReadLine(), out menuChoice))
                {
                    menuChoice = -1;
                }

                switch (menuChoice)
                {
                    case 1:
                        Menus.StudentMenu();
                        break;

                    case 2:
                        Menus.StaffMenu();
                        break;

                    case 0:
                        Console.WriteLine("Applikationen avslutas.");
                        break;

                    default:
                        Console.WriteLine("Ogiltigt val. Tryck valfri tangent.");
                        Console.ReadKey(true);
                        break;
                }
            }
        }
    }






}


