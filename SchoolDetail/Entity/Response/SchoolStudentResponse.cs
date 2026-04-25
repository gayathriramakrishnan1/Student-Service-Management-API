namespace SchoolDetail.Entity.Response
{
    public class SchoolStudentResponse
    {
        public int SchoolId { get; set; }

        public string SchoolName { get; set; } = string.Empty;

        public List<string> Students { get; set; } = new();
    }
}