// Calculadora Simple
Console.WriteLine("Num 1:");
double n1 = double.Parse(Console.ReadLine()!);
Console.WriteLine("Operación (+, -):");
char op = Console.ReadKey().KeyChar;
Console.WriteLine("\nNum 2:");
double n2 = double.Parse(Console.ReadLine()!);


if (op == '+') Console.WriteLine($"Suma: {n1+n2}");
else if (op == '-') Console.WriteLine($"Resta: {n1-n2}");
else Console.WriteLine("Operación no válida");


