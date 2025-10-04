using System.Data;
using System.Windows.Input;

namespace comman
{
    internal class Program
    {
        public static void RunAssignmentPart1()
        {
            comman.Person[] persons = new comman.Person[3];

            persons[0] = new comman.Person() { Name = "Alice", Age = 30 };
            persons[1] = new comman.Person() { Name = "Bob", Age = 25 };
            persons[2] = new comman.Person() { Name = "Charlie", Age = 35 };

            foreach (var person in persons)
            {
                Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
            }

        }

        public static void RunAssignmentPart2()
        {
            Console.WriteLine("Enter X for point 1:");
            double x1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter Y for point 1:");
            double y1 = double.Parse(Console.ReadLine());

            Point p1 = new Point () { X = x1, Y = y1 };

            Console.WriteLine("Enter X for point 2:");
            double x2 = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter Y for point 2:");
            double y2 = double.Parse(Console.ReadLine());

            Point p2 = new Point() { X = x2, Y = y2 };

            double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
            Console.WriteLine($"Distance between points = {distance}");

        }
        public static void RunAssignmentPart3()
        {
            Person2[] person2s = new Person2[3];

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter name for person {i + 1}:");
                string name = Console.ReadLine();
                Console.WriteLine($"Enter age for person {i + 1}:");
                int age = int.Parse(Console.ReadLine());
                person2s[i] = new Person2() { Name = name, Age = age };
            }
            Person2 oldest = person2s[0];
            foreach (var person in person2s)
            {
                if (person.Age > oldest.Age)
                {
                    oldest = person;
                }
            }
            Console.WriteLine($"The oldest person is {oldest.Name} with age {oldest.Age}");
        }
        public static void RunAssignmentPart4() 
        {
            Rectangle rect = new Rectangle();
            rect.Width = 5.5;
            rect.Height = 3.2;

            rect.DisplayInfo();
            rect.Width = -4;
        }

        static void Main(string[] args)
        {
            RunAssignmentPart4();
        }
    }
}
