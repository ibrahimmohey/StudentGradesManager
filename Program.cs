using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO;

namespace StudentGradesManager
{
    internal class Program
    {
        static string studentName = "";
        static int studentAge = 0;      
        static double[] grades = new double[5];
        static double totalMarks = 0;
        static double percentage = 0;
        static void Main(string[] args)
        {
            
            Thread thread1 = new Thread(InputAndCalculateData);
            Thread thread2 = new Thread(SaveDataToFile);
            thread1.Start();
            thread1.Join();
            thread2.Start();
            thread2.Join();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
        static void InputAndCalculateData()
        {
            Console.WriteLine(" Thread 1");

            Console.Write("Enter Student Name: ");
            studentName = Console.ReadLine() ?? "";

            Console.Write("Enter Student Age: ");
            studentAge = int.Parse(Console.ReadLine() ?? "0");

            totalMarks = 0;
            for (int i = 0; i < grades.Length; i++)
            {
                Console.Write($"Enter grade for subject {i + 1} (out of 100): ");
                grades[i] = double.Parse(Console.ReadLine() ?? "0");
                totalMarks += grades[i];
            }
            percentage = (totalMarks / 500.0) * 100;

            Console.WriteLine($"Total Marks: {totalMarks} / 500");
            Console.WriteLine($"Calculated Percentage: {percentage:F2}%");
        }
        static void SaveDataToFile()
        {
            Console.WriteLine("Thread 2");
            string filePath = "Students.txt";

            using (StreamWriter writer = new StreamWriter(filePath, true))
            {
                writer.WriteLine("Student Record");
                writer.WriteLine($"Student Name : {studentName}");
                writer.WriteLine($"Student Age  : {studentAge}");
                writer.WriteLine("Grades       :");

                for (int i = 0; i < grades.Length; i++)
                {
                    writer.WriteLine($"  Subject {i + 1}  : {grades[i]}");
                }

                writer.WriteLine($"Total Marks  : {totalMarks}");
                writer.WriteLine($"Percentage   : {percentage:F2}%");
                writer.WriteLine("====================================");
                writer.WriteLine();
            }

            Console.WriteLine($"Data saved successfully to {Path.GetFullPath(filePath)}!");
        }
    }
}
