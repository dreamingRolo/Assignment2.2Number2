/* Overloading: Write a simple Maths class ( don’t use the keyword Math, it will be a conflict 
 * with standard class from system). Write overloaded methods with logic and give choice to 
 * user to call different methods :
a. Add(int num1, int num2)
b. Add(decimal num1, decimal num2, decimal num3)
c. Multiply(float num1, float num2)
d. Multiply( float num1, float num2, float num3)
Declare these methods as public and static. */

public class Maths
{
    public static int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    public static decimal Add(decimal num1, decimal num2, decimal num3)
    {
        return num1 + num2 + num3;
    }

    public static float Multiply(float num1, float num2)
    {
        return num1 * num2;
    }

    public static float Multiply(float num1, float num2, float num3)
    {
        return num1 * num2 * num3;
    }
}

public class Program
{
    public static void Main()
    {

        Console.WriteLine("Choose a math operation:  \n " +
        " 1. Add (int, int) \n " +
        " 2. Add (decimal, decimal, decimal) \n " +
        " 3. Multiply (float, float) \n " +
        " 4. Multiply (float, float, float) \n" +
        " Enter choice (1-4): ");

        string choice = Console.ReadLine();
        Console.WriteLine();

        switch (choice)
        {
            case "1":
                Console.WriteLine("Enter the first integer: ");
                int userEnteredInt1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the second integer: ");
                int userEnteredInt2 = int.Parse(Console.ReadLine());
                Console.WriteLine($"The result is: {Maths.Add(userEnteredInt1, userEnteredInt2)}");
                break;
            case "2":
                Console.WriteLine("Enter the first decimal: ");
                decimal userEnteredDec1 = decimal.Parse(Console.ReadLine());
                Console.WriteLine("Enter the second decimal: ");
                decimal userEnteredDec2 = decimal.Parse(Console.ReadLine());
                Console.WriteLine("Enter the third decimal: ");
                decimal userEnteredDec3 = decimal.Parse(Console.ReadLine());
                Console.WriteLine($"The result is: {Maths.Add(userEnteredDec1, userEnteredDec2, userEnteredDec3)}");
                break;

            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }
}