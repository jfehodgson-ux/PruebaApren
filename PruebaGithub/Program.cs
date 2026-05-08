// Calculadora Simple
Console.WriteLine("Num 1:");
double n1 = double.Parse(Console.ReadLine()!);
Console.WriteLine("Operación (+, -):");
char op = Console.ReadKey().KeyChar;


while (op != '+' && op != '-' && op != '*' && op != '/')
{
    Console.WriteLine("\nOperación no válida. Intente de nuevo:");
    op = Console.ReadKey().KeyChar;
    Console.WriteLine();
    Console.WriteLine("Num 2:");
    double n2 = double.Parse(Console.ReadLine()!);
    switch (op)
    {
        case '+':
            Console.WriteLine($"Resultado de la Suma: {n1 + n2}");
            break;
        case '-':
            Console.WriteLine($"Resultado de la Resta: {n1 - n2}");
            break;
        case '*':
            Console.WriteLine($"Resultado de la Multiplicación  : {n1 * n2}");
            break;
        case '/':
            if (n2 != 0)
                Console.WriteLine($"Resultado de la División: {n1 / n2}");
            else
                Console.WriteLine("Error: División por cero.");
            break;
    }
}