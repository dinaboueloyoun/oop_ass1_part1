using static ConsoleApp8.Q2;
using static ConsoleApp8.Q5;
using static ConsoleApp8.Q6;
namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
           
            #region Q1

            //foreach (Q1.WeekDays day in Enum.GetValues(typeof(Q1.WeekDays)))
            //{
            //    Console.WriteLine(day);
            //}

            #endregion
            #region Q2
            //Person[] people = new Person[3];

            //people[0].Name = "Ali";
            //people[0].Age = 20;

            //people[1].Name = "Mona";
            //people[1].Age = 22;

            //people[2].Name = "Omar";
            //people[2].Age = 25;

            //foreach (var person in people)
            //{
            //    Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
            //}

            #endregion
            #region Q3
            //Console.Write("Enter a season (Spring, Summer, Autumn, Winter): ");
            //string input = Console.ReadLine();

            //if (Enum.TryParse(input, true, out Q3.Season season))
            //{
            //    switch (season)
            //    {
            //        case Q3.Season.Spring:
            //            Console.WriteLine("Spring: March to May");
            //            break;
            //        case Q3.Season.Summer:
            //            Console.WriteLine("Summer: June to August");
            //            break;
            //        case Q3.Season.Autumn:
            //            Console.WriteLine("Autumn: September to November");
            //            break;
            //        case Q3.Season.Winter:
            //            Console.WriteLine("Winter: December to February");
            //            break;
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid season entered.");
            //}
            #endregion
            #region Q4
            //Q4.Permissions userPermissions = Q4.Permissions.None;

            //userPermissions |= Q4.Permissions.Read;
            //userPermissions |= Q4.Permissions.Write;

            //Console.WriteLine("Current Permissions: " + userPermissions);

            //if ((userPermissions & Q4.Permissions.Write) == Q4.Permissions.Write)
            //{
            //    Console.WriteLine("User has Write permission");
            //}

            //userPermissions &= ~Q4.Permissions.Write;
            //Console.WriteLine("After removing Write: " + userPermissions);

            //if ((userPermissions & Q4.Permissions.Write) != Q4.Permissions.Write)
            //{
            //    Console.WriteLine("User does NOT have Write permission");
            //}
            #endregion
            #region Q5
            //Console.Write("Enter a color name: ");
            //string input = Console.ReadLine();

            //if (Enum.TryParse(input, true, out Colors color))
            //{
            //    if (color == Colors.Red || color == Colors.Green || color == Colors.Blue)
            //    {
            //        Console.WriteLine($"{color} is a primary color.");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine($"{input} is NOT a primary color.");
            //}
            #endregion
            #region Q6
            //Point p1 = new Point();
            //Point p2 = new Point();

            //Console.WriteLine("Enter coordinates for Point 1:");
            //Console.Write("X1 = ");
            //p1.X = double.Parse(Console.ReadLine());
            //Console.Write("Y1 = ");
            //p1.Y = double.Parse(Console.ReadLine());

            //Console.WriteLine("Enter coordinates for Point 2:");
            //Console.Write("X2 = ");
            //p2.X = double.Parse(Console.ReadLine());
            //Console.Write("Y2 = ");
            //p2.Y = double.Parse(Console.ReadLine());

            //double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));

            //Console.WriteLine($"Distance between points = {distance}");
            #endregion
            #region Q7
            //Person[] persons = new Person[3];

            //for (int i = 0; i < persons.Length; i++)
            //{
            //    Console.Write($"Enter name of person {i + 1}: ");
            //    persons[i].Name = Console.ReadLine();

            //    Console.Write($"Enter age of person {i + 1}: ");
            //    persons[i].Age = int.Parse(Console.ReadLine());
            //}

            //Person oldest = persons[0];
            //foreach (var p in persons)
            //{
            //    if (p.Age > oldest.Age)
            //        oldest = p;
            //}

            //Console.WriteLine($"Oldest Person: {oldest.Name}, Age: {oldest.Age}");
            #endregion
        }
    }
}
