//Hosna hamdami
//bar asas saat dastmozd kargari ra hesab konad
// va tebegh sharayet zir maliyat 5 va 9 darsad hesab konad
Console.Clear();
Console.Write("Number of hours: ");
var hour = Convert.ToDouble(Console.ReadLine());
var wages = hour * 3.5;
if (wages < 100)
{
    Console.WriteLine(wages);
}
if (wages >= 100 && wages < 200)
{
    var tax = (wages * 5) / 100;
    var salary = wages - tax;
    Console.WriteLine($"pure: {wages}$");
    System.Console.WriteLine($"tax: {tax}$");
    System.Console.WriteLine($"salary: {salary}$");
}
if (wages >= 200)
{
    var tax = (wages * 9) / 100;
    var salary = wages - tax;
    Console.WriteLine($"pure: {wages}$");
    Console.WriteLine($"tax: {tax}$");
    Console.WriteLine($"salary: {salary}$");
}