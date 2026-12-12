using PowerOfTwo.Core;

Console.WriteLine("Введите натуральное число n");
int n = Convert.ToInt32(Console.ReadLine());

try
{
    Console.WriteLine(Calculator.FindMinK(n));
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}


