namespace ProjectInfos.Api.Models;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Score { get; set; }
    public int DurationInDays { get; set; }
    public int BugsCount { get; set; }
    public bool MadeDadeline { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }
}
