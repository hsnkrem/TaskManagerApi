namespace TaskManegerApi.Models;

public  class TaskItem
{
    public int Id {get; set;}
    public string Name {get; set;} = string.Empty;
    public string Description {get; set;} = string.Empty;
    public bool IsDone {get; set;}
    public int UserId {get; set;}
}