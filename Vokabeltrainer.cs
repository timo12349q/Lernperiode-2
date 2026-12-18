
string[] fragen;
string[] antworten;

List<string> markiertDeutsch = new List<string>();
List<string> markiertFranzösisch = new List<string>();
List<string> falschDeutsch = new List<string>();
List<string> falschFranzösisch = new List<string>();

string auswahl = lektion.ToLower().Trim();

List<string> alleDeutsch = new List<string>();
List<string> alleFranzösisch = new List<string>();

if (auswahl == "lektion 3 e")
{
    fragen = deutsch;
    antworten = französisch;
}
else if (auswahl == "lektion 3 a")
{
    fragen = deutschA;
    antworten = französischA;
}
else if (auswahl == "lektion 3 b")
{
    fragen = deutschB;
    antworten = französischB;
}
else if (auswahl == "lektion 4 e")
{
    fragen = deutsch4E;
    antworten = französisch4E;
}
else if (auswahl == "lektion 4 a")
{
    fragen = deutsch4A;
    antworten = französisch4A;
}
else if (auswahl == "lektion 4 b")
{
    fragen = deutsch4B;
    antworten = französisch4B;
}
else if (auswahl == "alle")
{
    alleDeutsch.AddRange(deutsch);
    alleDeutsch.AddRange(deutschA);
    alleDeutsch.AddRange(deutschB);
    alleDeutsch.AddRange(deutsch4E);
    alleDeutsch.AddRange(deutsch4A);
    alleDeutsch.AddRange(deutsch4B);

    alleFranzösisch.AddRange(französisch);
    alleFranzösisch.AddRange(französischA);
    alleFranzösisch.AddRange(französischB);
    alleFranzösisch.AddRange(französisch4E);
    alleFranzösisch.AddRange(französisch4A);
    alleFranzösisch.AddRange(französisch4B);

    fragen = alleDeutsch.ToArray();
    antworten = alleFranzösisch.ToArray();
}
else
{
    Console.WriteLine("Ungültige Eingabe.");
    Console.ReadKey();
    return;
}

Console.WriteLine();
Console.WriteLine("Was möchtest du machen?");
Console.WriteLine("1 - Vokabeln lernen");
Console.WriteLine("2 - Vokabel suchen");
Console.WriteLine("3 - Vokabeln lernen (zufällige Reihenfolge)");

string modus = Console.ReadLine();

if (modus == "2")
{
    Console.Write("Welche Vokabel möchtest du suchen? ");
    string suche = Console.ReadLine().ToLower().Trim();

    bool gefunden = false;

    for (int i = 0; i < fragen.Length; i++)
    {
        if (fragen[i].ToLower().Contains(suche) ||
            antworten[i].ToLower().Contains(suche))
        {
            Console.WriteLine();
            Console.WriteLine("Deutsch: " + fragen[i]);
            Console.WriteLine("Französisch: " + antworten[i]);
            gefunden = true;
        }
    }

    if (!gefunden)
    {
        Console.WriteLine("Keine passende Vokabel gefunden.");
    }

    Console.ReadKey();
    return;
}

if (modus == "3")
{
    Random zufall = new Random();

    for (int i = fragen.Length - 1; i > 0; i--)
    {
        int j = zufall.Next(i + 1);

        string temp = fragen[i];
        fragen[i] = fragen[j];
        fragen[j] = temp;

        temp = antworten[i];
        antworten[i] = antworten[j];
        antworten[j] = temp;
    }
}

Console.WriteLine();
Console.WriteLine("Drücke eine Taste, um zu beginnen.");
Console.ReadKey();

int punkte = 0;

for (int i = 0; i < fragen.Length; i++)
{
    Console.WriteLine();
    Console.WriteLine("Vokabel " + (i + 1) + " von " + fragen.Length);
    Console.WriteLine("Deutsch: " + fragen[i]);

    bool beantwortet = false;

    while (!beantwortet)
    {
        Console.Write("Französisch: ");
        string eingabe = Console.ReadLine().Trim();

        if (eingabe.ToLower() == "karte")
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Lernkarte:");
            Console.WriteLine("Deutsch: " + fragen[i]);
            Console.WriteLine("Französisch: " + antworten[i]);
            Console.ResetColor();
        }
        else if (eingabe.ToLower() == "m")
        {
            if (!markiertDeutsch.Contains(fragen[i]))
            {
                markiertDeutsch.Add(fragen[i]);
                markiertFranzösisch.Add(antworten[i]);

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Vokabel wurde markiert!");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Diese Vokabel ist bereits markiert.");
            }
        }
        else if (eingabe.ToLower() == antworten[i].ToLower())
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Richtig!");
            Console.ResetColor();

            punkte++;
            beantwortet = true;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Falsch. Richtig wäre: " + antworten[i]);
            Console.ResetColor();

            if (!falschDeutsch.Contains(fragen[i]))
            {
                falschDeutsch.Add(fragen[i]);
                falschFranzösisch.Add(antworten[i]);
            }

            beantwortet = true;
        }
    }
}

Console.WriteLine();
Console.WriteLine("===== ERGEBNIS =====");

double prozent = (double)punkte / fragen.Length * 100;

Console.WriteLine("Punkte: " + punkte + " von " + fragen.Length);
Console.WriteLine("Prozent: " + prozent.ToString("F1") + "%");

if (punkte == fragen.Length)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Perfekt! Alle Vokabeln richtig!");
}
else if (prozent >= 80)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Sehr gut gemacht!");
}
else if (prozent >= 50)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Gut gemacht! Weiter üben!");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Du solltest diese Lektion nochmals lernen.");
}

Console.ResetColor();

// Falsche Vokabeln wiederholen

if (falschDeutsch.Count > 0)
{
    Console.WriteLine();
    Console.WriteLine("===== FALSCHE VOKABELN WIEDERHOLEN =====");

    for (int i = 0; i < falschDeutsch.Count; i++)
    {
        Console.WriteLine();
        Console.WriteLine("Deutsch: " + falschDeutsch[i]);
        Console.Write("Französisch: ");

        string eingabe = Console.ReadLine();

        if (eingabe.Trim().ToLower() == falschFranzösisch[i].ToLower())
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Richtig!");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Richtig wäre: " + falschFranzösisch[i]);
        }

        Console.ResetColor();
    }
}

// Markierte Vokabeln wiederholen

if (markiertDeutsch.Count > 0)
{
    Console.WriteLine();
    Console.WriteLine("===== DEINE MARKIERTEN VOKABELN =====");

    for (int i = 0; i < markiertDeutsch.Count; i++)
    {
        Console.WriteLine();
        Console.WriteLine("Deutsch: " + markiertDeutsch[i]);
        Console.Write("Französisch: ");

        string eingabe = Console.ReadLine();

        if (eingabe.Trim().ToLower() == markiertFranzösisch[i].ToLower())
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Richtig!");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Richtig wäre: " + markiertFranzösisch[i]);
        }

        Console.ResetColor();
    }
}

Console.WriteLine();
Console.WriteLine("Lernen abgeschlossen!");
Console.ReadKey();
