


Console.WriteLine("Du vaknar upp på en okänd plats, du har ingen aning vart du är.");
Console.WriteLine("Du ser dig omkring och bemötts endast av skugga. Du tar ett par steg och råkar sparka bort något.");
Console.WriteLine("När du tittar ner så hittar du en ficklampa, du försöker tända den men det verkar inte funka,");
Console.WriteLine("du bestämmer dig för att skaka till ficklampan lite svagt. Den lyser och slocknar några gånger men tänds till slut.");
Console.WriteLine("Du tittar dig omkring med ljuset och ser tre dörrar genom dimman.");
Console.WriteLine("Den vänstra dörren har ett lejon inristat i den, dörren i mitten har UTGÅNG inristat i den.");
Console.WriteLine("Den sista och högersta dörren har en symbol som verkar representera två piller.");
Console.WriteLine("Väljer du att gå till dörren åt vänster, i mitten, eller den åt höger? ");
Console.WriteLine("");


string val = Console.ReadLine();

if (val == "vänster")
{
    Console.WriteLine("");
    Console.WriteLine("Du dog. Det var ett lejon på andra sidan dörren, pantskalle.");
}
else if (val == "mitten")
{
    Console.WriteLine("");
    Console.WriteLine("Du fortsätter genom en mörk korridor tills du bemöts av ett ljus i distansen.");
    Console.WriteLine("Din ficklampa har slut på batteri, men du fortsätter mot ljuset i distansen.");
    Console.WriteLine("Du når ljuset som visar sig vara tre lampor med olika färger, gul, grön och röd.");
    Console.WriteLine("Under lamporna finns det några spakar.");
    Console.WriteLine("Vilken färg väljer du?");
    Console.WriteLine("");

    string farg = Console.ReadLine();
    if (farg == "gul")
    {
        Console.WriteLine("En lucka öppnas upp under dig och du faller till din död.");
    }
    else if (farg == "grön")
    {
        Console.WriteLine("");
        Console.WriteLine("En dörr åt vänster öppnas upp och ljus fyller hela rummet, du klarade det, du är fri!");
    }
    else if (farg == "röd")
    {
        Console.WriteLine("");
        Console.WriteLine("En dörr åt höger öppnas upp, du går genom dörren och bemötts av fler dörrar, men bara två den här gången.");
        Console.WriteLine("Ännu en dörr med ett lejon inristat i den och ännu en med piller symbol.");
        Console.WriteLine("Väljer du lejonet eller pillren?");
        Console.WriteLine("");

        string svar = Console.ReadLine();
        if (svar == "lejonet")
        {
            Console.WriteLine("");
            Console.WriteLine("Du dog. Det var ett lejon på andra sidan dörren, pantskalle.");
        }
        else if (svar == "pillren")
        {
            Console.WriteLine("");
            Console.WriteLine("Du står inför ett val. Välj mellan två piller, höger eller vänster?");
            Console.WriteLine("");
            Console.ReadLine();
            int pill = Random.Shared.Next(0, 2);
            if (pill == 1)

            {
                Console.WriteLine("");
                Console.WriteLine("Du överlevde!");
                Console.WriteLine("En dörr öppnas upp och du kan lämna den här platsen och bli fri!");
                Console.WriteLine("");
            }
            if (pill == 0)
            {
                Console.WriteLine("");
                Console.WriteLine("Du dog!");
                Console.WriteLine("");
            }
        }
    }
}
else if (val == "höger")
{
    Console.WriteLine("");
    Console.WriteLine("Du står inför ett val. Välj mellan två piller, höger eller vänster?");
    Console.WriteLine("");
    Console.ReadLine();
    int pill = Random.Shared.Next(0, 2);
    if (pill == 1)
    {
        Console.WriteLine("");
        Console.WriteLine("Du överlevde!");
        Console.WriteLine("En dörr öppnas upp och du kan lämna den här platsen och bli fri!");
        Console.WriteLine("");
    }
    else if (pill == 0)
    {
        Console.WriteLine("");
        Console.WriteLine("Du dog!");
        Console.WriteLine("");
    }
}




Console.ReadLine();