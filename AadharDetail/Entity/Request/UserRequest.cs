using AadharDetail.Entity.Request;

public class UserAadharRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Address { get; set; } 

    public AadharRequest? AadharRequest { get; set; }
}