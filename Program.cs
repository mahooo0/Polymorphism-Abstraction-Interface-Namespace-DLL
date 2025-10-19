

#region Task - Calculator
ICalculation calculator = new Calculator();

Console.WriteLine("ilk ededi daxil ed: ");
double num1 = double.Parse(Console.ReadLine());
Console.WriteLine("ikinci ededi daxil ed: ");
double num2 = double.Parse(Console.ReadLine());
Console.WriteLine("emeliyyati daxil et (+,-,*,/): ");
string operation = Console.ReadLine();
double result = calculator.Calculate(num1, num2, operation);
Console.WriteLine(result);
#endregion