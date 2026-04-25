using AadharDetail.Entity.Request;

namespace AadharDetail.Entity.Response
{
    public class UserAadharResponse
    {
        public int UserId { get; set;}
        public string FirstName { get; set;}
            public string LastName { get; set;}
        public string? Address { get; set; }
        public AadharResponse AadharResponse { get; set; }
    }
}
