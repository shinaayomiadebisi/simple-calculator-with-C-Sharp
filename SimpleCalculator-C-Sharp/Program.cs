// See https://aka.ms/new-console-template for more information
Console.WriteLine("Enter first number: ");
var number1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter second number: ");
var number2 = Convert.ToInt32(Console.ReadLine());

var sum = number1 + number2;
Console.Write("Sum is => ");
Console.WriteLine(sum);

var sub = number1 - number2;
Console.Write("Subtraction is => ");
Console.WriteLine(sub);

var div = (float)number1 / number2;
Console.Write("Division is => ");
Console.WriteLine(div);

var mod = number1 % number2;
Console.Write("Modulus is => ");
Console.WriteLine(mod);

var mul = number1 * number2;
Console.Write("Multiplication is => ");
Console.WriteLine(mul);