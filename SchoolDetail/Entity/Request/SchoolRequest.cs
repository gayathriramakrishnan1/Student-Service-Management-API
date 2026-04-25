namespace SchoolDetail.Entity.Request;

public class SchoolRequest
{
    public string? SchoolName { get; set; }
    public string? Address { get; set; }

    public List<StudentRequest>? Students { get; set; }
}