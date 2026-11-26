public class PlayerProfile
{
    public string? Nickname {get; set;}
    public int? HighScore {get; set;}
    public DateTime? LastLogin {get; set;}

    public override string ToString()
    {
        return $"{Nickname} // {HighScore} // {LastLogin}";
    }
}