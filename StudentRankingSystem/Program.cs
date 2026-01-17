/*Problem:
Create a program that manages a student ranking system.
• 	Each student has a name and a list of grades.
• 	The program should calculate each student’s average grade.
• 	Students must be ranked from highest to lowest average.
• 	Allow adding new students, updating grades, and showing the full ranking.*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentRankingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Vaughn's Student Ranking System!");
            Console.WriteLine("What would you like to do?");
            Console.WriteLine("1. Add Student\n2. Update Grades \n3. View Ranking\n4. Exit");
            t
            if ((Console.ReadLine()) == "1")
            {

                Console.WriteLine("Enter Student Name:");
                string name = Console.ReadLine();
                name = name.Trim();
                List<double> grades = new List<double>();
                Console.WriteLine("Enter grades separated by commas:");
                string gradesInput = Console.ReadLine();
                string[] strings = gradesInput.Split(',');
                foreach (string s in strings)
                {
                    grades.Add(double.Parse(s.Trim()));
                }
                Console.WriteLine($"Student: {name}, Grades: {string.Join(", ", grades)} added successfully.");
            }
            else if ((Console.ReadLine()) == "2")
            {
                Console.WriteLine("Enter Student Name to Update Grades:");
                string name = Console.ReadLine();
                name = name.Trim();
                List<double> grades = new List<double>();
                Console.WriteLine("Enter new grades separated by commas:");
                string gradesInput = Console.ReadLine();
                string[] strings = gradesInput.Split(',');
                foreach (string s in strings)
                {
                    grades.Add(double.Parse(s.Trim()));
                }
                Console.WriteLine($"Student: {name}, Grades updated to: {string.Join(", ", grades)} successfully.");
            }
            else if ((Console.ReadLine() == "3")
            {
                if (students.Count == 0) Console.WriteLine("No students available.");
                else
                {
                    string ranking = students.OrderByDescending(s => s.GetAverage()).ToList();
                    Console.WriteLine("\nStudent Rankings:");
                    for (int i = 0; i < ranking.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {ranking[i].Name} - Avg: {ranking[i].GetAverage():F2} - Grades: {ranking[i].GetGrades()}");
                    }
                }
            }

            else if ((Console.ReadLine()) == "4")
            {
                Console.WriteLine("Exiting the program. Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid option selected.");
            }
        }
