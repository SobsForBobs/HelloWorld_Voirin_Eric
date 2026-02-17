namespace HelloWorld_Voirin_Eric
{
    internal class Program
    {
        static void Main()
        {   // Ask the user for their first name
            Console.Write("What is your first name?");
            string firstName = Console.ReadLine();
            Console.WriteLine($"Your first name is: {firstName}");
            // Ask the user for their last name
            Console.Write("What is your last name?");
            string lastName = Console.ReadLine();
            Console.WriteLine($"Your last name is: {lastName}");
            // Greet the user by their full name
            Console.WriteLine($"Hello, {firstName} {lastName}!");
        }
    }
}
