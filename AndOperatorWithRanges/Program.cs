//0 (or below) - Freezing
//from 0-5 - Cold
//from 5 to 10 Chilly
//from 10 to 15 - Cool
// from 15 to 26 - Warm
// above 26 - Hot


Console.WriteLine("Sisesta praegune temperatuur:");
int currentTemp = Int32.Parse(Console.ReadLine());

if(currentTemp <= 0)
{
    Console.WriteLine("Jäine");
}
