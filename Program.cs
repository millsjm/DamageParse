using System.Text;


string path = @"C:\Quarm\TAKPv22\eqlog_Ironstrike_pq.proj.txt";

using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
using (StreamReader sr = new(fs, Encoding.Default))
{
    string? line;
    while (true)
    {
        if ((line = sr.ReadLine()) is not null)
        {
            Console.WriteLine(line);
        }
        else
        {
            Thread.Sleep(500);
        }
    }
}
