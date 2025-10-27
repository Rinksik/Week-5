// AND (&&) and OR (||)  logical operators

//AND
//true && true ==> true
//true && false ==> false
//false && true ==> false
// false && false ==> false

//login form - username and password

string username, password; //username: admin //password admin1234

Console.WriteLine("Sisetage oma kasutajanimi:");
username = Console.ReadLine();

Console.WriteLine("Sisestage oma parool:");
password = Console.ReadLine();

//OR
//true || true => true
//true || false => true
//false || true => true
//false || false => false

if (username != "admin" || password != "admin1234") //!= NOT
{
    Console.WriteLine("Valed kasutaja tunnused.");
} 
else
{
    Console.WriteLine("Tere tulemast!");
}


//if (username == "admin" && password == "admin1234")
//{
//    Console.WriteLine("Tere tulemast!");
//}
//else
//{
//    Console.WriteLine("Valed kasutaja tunnused.");
//}
