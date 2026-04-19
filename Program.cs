


using (StreamReader sr = new(@"C:\Quarm\TAKPv22\eqlog_Ironstrike_pq.proj.txt"))
{
    string? line;
    while ((line = sr.ReadLine()) is not null)
    {
        Console.WriteLine(line);
    }
}