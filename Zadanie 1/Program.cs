string sciezka = @"C:\test\";
string nazwaPliku = Path.GetFileName(@"C:\test\test_marcel_frączek.txt");
string imie = "";
string nazwisko = "";
string nazwaPliku2 = "test_";
string text = File.ReadAllText(sciezka + nazwaPliku);

for (int i = 5; i < nazwaPliku.Length; i++)
{
    if (nazwaPliku[i] == '_')
    {
        break;
    }
    imie += nazwaPliku[i];
}
for (int i = imie.Length + 6; i < nazwaPliku.Length - 4; i++)
{
    if (nazwaPliku[i] == '.')
    {
        break;
    }
    nazwisko += nazwaPliku[i];
}
int ile_a = 0;
for (int i = 0; i < text.Length; i++)
{
    if (text[i] == 'a' || text[i] == 'A')
    {
        ile_a++;
    }
}
if (nazwaPliku.Length > 15)
{
    for (int i = 0; i < 3; i++)
    {
        nazwaPliku2 += imie[i];
    }
    nazwaPliku2 += "_";
    for (int i = 0; i < 3; i++)
    {
        nazwaPliku2 += nazwisko[i];
    }
}
nazwaPliku2 += ".txt";
File.Move(sciezka + nazwaPliku, sciezka + nazwaPliku2);
Console.WriteLine("Ilość a w pliku: " + ile_a);