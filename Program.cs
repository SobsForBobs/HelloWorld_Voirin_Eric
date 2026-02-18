namespace HelloWorld_Voirin_Eric
{
    internal class Program
    {
        static void Main()
        {   // Ask the user for their first name
            Console.Write("What is your first name?");
            // Read the user's input and store it in a variable
            string firstName = Console.ReadLine();
            // Display the user's first name
            Console.WriteLine($"Your first name is: {firstName}");
            // Ask the user for their last name
            Console.Write("What is your last name?");
            // Read the user's input and store it in a variable
            string lastName = Console.ReadLine();
            // Display the user's last name
            Console.WriteLine($"Your last name is: {lastName}");
            // Greet the user by their full name
            Console.WriteLine($"Hello, {firstName} {lastName}!");
        }
    }
}
