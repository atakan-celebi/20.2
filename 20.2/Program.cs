// See https://aka.ms/new-console-template for more information
Console.WriteLine("Inserisci FINE per uscire");
List <string> amici = new List<string>();
string s = "";
var FileAmici = new StreamWriter("C:\\Users\\ataka\\Desktop\\cartella file desktop\\20.2");
while (s != "FINE")
{
    s = Console.ReadLine();
    amici.Add(s);
}
for  (int i = 0; i < amici.Count-1; i++)
{
    FileAmici.WriteLine(amici[i]); 
}
Console.WriteLine("Numero di amici:{0}", amici.Count-1);
FileAmici.Close();