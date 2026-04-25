namespace AadharDetail.Entity.Model
{
    public class Aadhar
    {
            public int Id { get; set; }  
            public int UserId { get; set; }
            public string AadharNumber { get; set; }
            public string Address { get; set; }
            public User User { get; set; }
    }
}
