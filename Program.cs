using System.Text;
using System.Diagnostics;
using System.Text.RegularExpressions;

string path = @"C:\Quarm\TAKPv22\eqlog_Ironstrike_pq.proj.txt";
int totalDamage = 0;

using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
using (StreamReader sr = new(fs, Encoding.Default))
{
    string? line;
    while (true)
    {
        
        if ((line = sr.ReadLine()) is not null)
        {
            //Console.WriteLine(line);
            // parse the damage from each line
            totalDamage += ParseDamage(line);
            
            // calculate dps using the timestamp
            CalculateDps();
        }
        else
        {
            // wait until there is more to read
            Thread.Sleep(500);
            //Console.WriteLine($"The test total damage = {totalDamage}");

        }
    }
}

// How do we deal with old content? We can use a last DateTime that the log is stamped with to
// make sure we are always adding the most recent damage and not old damamge

static int ParseDamage(string line)
{
    // look for text that contains "You" and "damage" with "kick, punch, or strike"
    // take that number and add it to total damage

    int damage = 0;
    if (Regex.IsMatch(line, @"(?=.*\bYou\b)(?=.*\bdamage\b)(?=.*\b(kick|punch|strike)\b)"))
    {
        string lineWithDateRemoved = Regex.Replace(line, @"^\[[A-Za-z]{3}\s+[A-Za-z]{3}\s+\d{1,2}\s+\d{2}:\d{2}:\d{2}\s+\d{4}\]\s*", "");
        string damageText = Regex.Match(lineWithDateRemoved, @"\d+").Value;
        int.TryParse(damageText, out int result);
        damage += result;
        Console.WriteLine(damage);
    }
    return damage;
}

static void CalculateDps()
{
    
}