namespace tryNullableValueTypes;

class Program
{
    static void Main(string[] args)
    {
        PlayerProfile pP = new PlayerProfile();
        TimeSpan difference;
        
        pP.LastLogin = DateTime.Now.AddDays(-5);

        //if(pP.Nickname == null) pP.Nickname = "Guest";
        //string displayNick = pP.Nickname ?? "Guest";
        pP.Nickname ??= "Guest";

        //if(!pP.HighScore.HasValue) pP.HighScore = 0;
        //int displayScore = pP.HighScore ?? 0;
        pP.HighScore ??= 0;

        if (pP.LastLogin.HasValue) difference = DateTime.Now - pP.LastLogin.Value;
        else difference = TimeSpan.Zero;

        Console.WriteLine(pP);
        Console.WriteLine($"Dnu od posledniho prihlaseni: {difference}");

    }
}
