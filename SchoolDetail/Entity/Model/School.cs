namespace SchoolDetail.Entity.Model
{
    public class School // Ensure this says 'public'
    {
        public int Id { get; set; }
        public string? SchoolName { get; set; }
        public string? Address { get; set; }
        public ICollection<Student>? Students { get; set; }
    }
}