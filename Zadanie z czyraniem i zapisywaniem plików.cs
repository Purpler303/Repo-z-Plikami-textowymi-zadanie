using System.Linq.Expressions;
try
{
if (File.Exists("./Tetstowe"))
{
    File.AppendAllText("/.testowe","a");
}
else
{
    File.WriteAllText("./testowe","a\n");
}
string tzp = File.ReadAllText("./testowe");
Console.WriteLine($"liczba {int.Parse(tzp)}");
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"Nieznaleziono pliku {ex.Message}");
}
catch (FormatException ex) 
{
    Console.WriteLine($"Nie można przekonwertowac liczby {ex.Message}");
}