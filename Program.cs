using ExceptionTest;
using System;


Console.WriteLine("Hello World!");
FugtighedsMåling fugtighedsMåling = new FugtighedsMåling();


try
{
    int t1 = 0;
    int tal = 5 / t1;
    fugtighedsMåling.Sted = "A";
}
catch (Exception e)
{
    Console.WriteLine(e.Message);

}

Console.WriteLine("Hurra programmet gik ikke ned!!!!");



