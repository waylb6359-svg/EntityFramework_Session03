namespace EntityFramework_Session03.Models;

public class Instructor
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Bio { get; set; }
    public DateTime JoinedAt { get; set; }
}