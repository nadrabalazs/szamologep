Console.Clear();
Console.WriteLine("SZámológép\n\n");
Console.Write("Kérem az első számot!");
double aSzam=Convert.ToDouble (Console.ReadLine());
Console.Write("Kérem a második számot!");
double bSzam=Convert.ToDouble (Console.ReadLine());
Console.Write("Milyen műveletet hajtsunk végre? [+ - * /] :");
string muvelet=Console.ReadLine();

string[] validOperators = { "+", "-", "*", "/" };
if (!validOperators.Contains(muvelet))
{
    Console.WriteLine("Hibás műveleti jel!");
}
else
{
    if (muvelet == "+")
        Console.WriteLine("Eredmény: " + (aSzam + bSzam));
    else if (muvelet == "-")
        Console.WriteLine("Eredmény: " + (aSzam - bSzam));
    else if (muvelet == "*")
        Console.WriteLine("Eredmény: " + (aSzam * bSzam));
    else // muvelet == "/"
    {
        if (bSzam != 0)
            Console.WriteLine("Eredmény: " + (aSzam / bSzam));
        else
            Console.WriteLine("0-val nem lehet osztani!");
    }
}