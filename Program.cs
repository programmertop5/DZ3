namespace dz3
{
    internal class Program
    {
        /*1 завдання*/
        static void Square(int length, char symbol)
        {
            for (int i = 0; i < length; i++)
            {
                for (int j = 0; j < length; j++)
                {
                    Console.Write(symbol);
                }
                Console.WriteLine();
            }
        }

        /*2 завдання*/
        static bool Palidrom(int number)
        {
            int reserved = 0;
            int original = number;
            while(number > 0)
            {
                int digit = number % 10;
                reserved = reserved * 10 + digit;
                number = number / 10;
            }
            return reserved == original;
        }
        /*4 завдання*/

        static int CalculateExpression(string expression)
        {
            int result = 1;

            try
            {
                
                foreach (string number in expression.Split('*'))
                {
                    result = result * int.Parse(number);
                }
            }
            catch
            {
                Console.WriteLine("\"Input error! Make sure you entered numbers with '*'");
                return 0;
            }

            return result;
        }
        /*5 завдання*/
        static int Symbols(string characterSet)
        {
            try
            {
                int number = Convert.ToInt32(characterSet);
                return number;
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: The string contains illegal characters! Enter only numbers 0–9.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: number exceeds the limits of type int!");
            }

            return 0;
        }
      
        static void Main(string[] args)
        {
            /*1 завдання*/
            Square(5, '*');
            /*2 завдання*/
            Console.WriteLine("Enter the number: ");
            int number = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(number);
            if(Palidrom(number)){
                Console.WriteLine("Palidrom");
            }
            else
            {
                Console.WriteLine("Not palidrome");
            }

            /*4 завдання*/
            Console.Write("Enter expression with * : ");
            string expInput = Console.ReadLine();

            int expResult = CalculateExpression(expInput);
            Console.WriteLine("Result = " + expResult);

            /*5 завдання*/
            Console.WriteLine("Enter character set from 0-9:");
            string input = Console.ReadLine();

            int result = Symbols(input);

            Console.WriteLine("Result: " + result);

         }
    }
}
