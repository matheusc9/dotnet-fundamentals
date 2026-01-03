using Balta.ContentContext;
using Balta.SubscriptionContext;

namespace Balta;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();

        // Courses
        var courses = new List<Course>();

        var courseCs = new Course("Funds C#", "fund-csharp");
        var courseOOP = new Course("Funds OOP", "fund-oop");
        var courseAsp = new Course("Funds ASP.NET", "fund-aspnet");

        courses.Add(courseCs);
        courses.Add(courseOOP);
        courses.Add(courseAsp);


        // Careers
        var careers = new List<Career>();

        var careerDotnet = new Career("Specialist .NET", "specialist-dotnet");
        var careerItem = new CareerItem(1, "Start here", "none", courseCs);
        var careerItem2 = new CareerItem(2, "Learn OOP", "none", courseOOP);
        var careerItem3 = new CareerItem(3, "Learn ASP.NET", "none", courseAsp);

        careerDotnet.Items.Add(careerItem);
        careerDotnet.Items.Add(careerItem2);
        careerDotnet.Items.Add(careerItem3);

        careers.Add(careerDotnet);
        
        foreach (var career in careers)
        {
            Console.WriteLine($"=== {career.Title} ===");

            foreach (var item in career.Items.OrderBy(x => x.Order))
            {
                Console.WriteLine($"{item.Order} | {item.Title}");
                Console.WriteLine("- " + item.Course.Title);
                Console.WriteLine("- " + item.Course.Level);
                Console.WriteLine();

                foreach (var notification in item.Notifications)
                {
                    Console.WriteLine($"{notification.Property} - {notification.Message}");
                }
            }
        }


        // Subscriptions
        var student = new Student();
        var paypalsub = new PayPalSub();

        student.CreateSubscription(paypalsub);
    }
}