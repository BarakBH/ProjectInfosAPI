namespace ProjectInfos.Api.Dtos;

public class ProjectDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Score { get; set; }
    public int DurationInDays { get; set; }
    public int BugsCount { get; set; }
    public bool MadeDadeline { get; set; }
}
