Console.Clear();
Console.WriteLine("SZámológép\n\n");
Console.Write("Kérem az első számot!");
double aSzam=Convert.ToDouble (Console.ReadLine());
Console.Write("Kérem a második számot!");
double bSzam=Convert.ToDouble (Console.ReadLine());
Console.Write("Milyen műveletet hajtsunk végre? [+ - * /] :");
string muvelet=Console.ReadLine();

if (muvelet == "+")
    Console.WriteLine("Eredmény: " + (aSzam + bSzam));
else if (muvelet == "-")
    Console.WriteLine("Eredmény: " + (aSzam - bSzam));
else if (muvelet == "*")
    Console.WriteLine("Eredmény: " + (aSzam * bSzam));
else
{if (bSzam != 0)
    Console.WriteLine("Eredmény: " + (aSzam / bSzam)); 
else
    Console.WriteLine("0-val nem lehet osztani!");
}

string a = "+";
string b = "-";
string c = "*";
string d = "/";
string? v = muvelet;
bool v1 = v != a;
bool v2 = v != b;
bool v3 = v != c;
bool v4 = v != d;
if (muvelet != a)
{
        Console.WriteLine("Hibás műveleti jel, kérem próbálja újra!");
}

else if (muvelet != b)
{
    Console.WriteLine("Hibás műveleti jel, kérem próbálja újra!");
}

else if (muvelet != c)
{
    Console.WriteLine("Hibás műveleti jel, kérem próbálja újra!");
}

if (muvelet != d)
{
    Console.WriteLine("Hibás műveleti jel, kérem próbálja újra!");
}
