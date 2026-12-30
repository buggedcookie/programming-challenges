#!/usr/bin/env dotnet

while (true)
{
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("Please enter any number.");
    Console.Write("Input >> : ");
    var userInput = Console.ReadLine();
    var isNumber = float.TryParse(userInput, out float result);

    if (isNumber)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"{result} is {(IsEven(result) ? "even" : "odd")}");
    }

    Console.ResetColor();
    Console.WriteLine("\nPress any key to continue...\n");
    Console.ReadKey();
    Console.Clear();
}

bool IsEven(float number) => number % 2 == 0;

