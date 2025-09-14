namespace Todo.Models;

public class ListItem
{
    public required string Content { get; init; }
    public bool IsFinished { get; set; }

    public void Toggle()
    {
        IsFinished = !IsFinished;
    }
}