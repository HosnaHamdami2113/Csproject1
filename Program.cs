//Hosna hamdami
//bar asas saat dastmozd kargari ra hesab konad
// va tebegh sharayet zir maliyat 5 va 9 darsad hesab konad
using System.Security.Principal;

Console.Clear();
Console.Write("Number of hours: ");
var hour = Convert.ToDouble(Console.ReadLine());
var wages = hour * 3.5;
if (wages <= 100)
{
    Console.ForegroundColor = ConsoleColor.DarkBlue;
    Console.WriteLine(wages);
    Console.ResetColor();
}
if (wages > 100 && wages < 200)
{
    Console.ForegroundColor = ConsoleColor.DarkRed;
    var surplus = wages - 100;
    var tax = (surplus * 0 / 05);
    var salary = wages - tax;
    System.Console.WriteLine($"surplus: {surplus}$");
    Console.WriteLine($"pure: {wages}$");
    System.Console.WriteLine($"tax: {tax}$");
    System.Console.WriteLine($"salary: {salary}$");
    Console.ResetColor();
}
if (wages >= 200)
{
    Console.ForegroundColor = ConsoleColor.White;
    var surplus100 = 200 - 100;
    var tax100 = (surplus100 * 0 / 05);
    var surplus200 = wages - 200;
    var tax200 = (surplus200 * 0.09);
    var Principal = tax100 + tax200;
    var salary = wages - Principal;
    Console.WriteLine($"pure: {wages}$");
    Console.WriteLine($"surplus100: {surplus100}$");
    Console.WriteLine($"tax100: {tax100}$");
    System.Console.WriteLine($"surplus: {surplus200}$");
    Console.WriteLine($"tax200: {tax200}$");
    System.Console.WriteLine($"Principal: {Principal}$");
    Console.WriteLine($"salary: {salary}$");
    Console.ResetColor();
}