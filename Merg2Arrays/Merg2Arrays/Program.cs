// See https://aka.ms/new-console-template for more information
Console.WriteLine($"Hello, brother \n" +
    $"plese enter first Array ");
bool IsConverted;
string inputs = Console.ReadLine();
string[] parts = inputs.Split(' ');
int[] FirstNumbers = new int[parts.Length];
IsConverted= int.TryParse(inputs,out FirstNumbers);
