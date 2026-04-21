using System.Text;
using System.Diagnostics;
using System.Text.RegularExpressions;

string path = @"C:\Quarm\TAKPv22\eqlog_Ironstrike_pq.proj.txt";
int totalDamage = 0;
double elapsedTimeInSeconds = 0;
List<string> timeStamps = new();

using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
using (StreamReader sr = new(fs, Encoding.Default))
{
    string? line;
    while (true)
    {
        
        if ((line = sr.ReadLine()) is not null)
        {
            // parse the damage from each line
            totalDamage += ParseDamage(line);

            // strip the time stamps from each line
            GetTimeStamps(line, timeStamps);
        }
        else
        {
            // get elapsed time to calc dps
            elapsedTimeInSeconds = GetElapsedTime(timeStamps);

            // calc dps
            double dps = CalculateDps(elapsedTimeInSeconds, totalDamage);

            Console.WriteLine($"Total Damage: {totalDamage}\nElapsed Time: {elapsedTimeInSeconds}s\nDPS: {dps:N2}");
            //totalDamage = 0;
            //elapsedTimeInSeconds = 0;
            //timeStamps = [];


            Thread.Sleep(5000);
        }

        

        //ParseDps(timeStamps, totalDamage);
    }
}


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
    }
    return damage;
}

static double CalculateDps(double elapsedTime, int totalDamage)
{
    return totalDamage / elapsedTime;
}

static void GetTimeStamps(string line, List<string> timeStamps)
{
    if (Regex.IsMatch(line, @"(?=.*\bYou\b)(?=.*\bdamage\b)(?=.*\b(kick|punch|strike)\b)"))
    {
        string timeStamp = Regex.Match(line, @"(\d{2}:\d{2}:\d{2})").Value;
        timeStamps.Add(timeStamp);
    }  
}

static double GetElapsedTime(List<string> timeStamps)
{
    if (timeStamps.Count > 0)
    {
        // Get the first and last time stamp and split them into individual numbers
        string firstTimeStamp = timeStamps.First<string>();
        string lastTimeStamp = timeStamps.Last<string>();
        string[] firstSplitTimeStamp = firstTimeStamp.Split(':');
        string[] lastSplitTimeStamp = lastTimeStamp.Split(':');

        // Convert the time stamp into integers
        int firstHour = Convert.ToInt32(firstSplitTimeStamp[0]);
        int firstMinute = Convert.ToInt32(firstSplitTimeStamp[1]);
        int firstSecond = Convert.ToInt32(firstSplitTimeStamp[2]);

        int lastHour = Convert.ToInt32(lastSplitTimeStamp[0]);
        int lastMinute = Convert.ToInt32(lastSplitTimeStamp[1]);
        int lastSecond = Convert.ToInt32(lastSplitTimeStamp[2]);

        // Do TimeSpan math for total seconds elapsed
        TimeSpan firstSpan = new(firstHour, firstMinute, firstSecond);
        TimeSpan lastSpan = new(lastHour, lastMinute, lastSecond);
        TimeSpan elapsedSpan = lastSpan - firstSpan;

        return elapsedSpan.TotalSeconds;
    }
    return 0;
}