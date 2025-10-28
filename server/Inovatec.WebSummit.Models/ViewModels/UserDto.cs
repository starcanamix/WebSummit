namespace Inovatec.WebSummit.Models.ViewModels
{
    public class UserDto
    {
        public long Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}";
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int ApprovalStatus { get; set; }
        public string? ProfilePicture { get; set; }
        public DateTime CreatedOn { get; set; }
    }

}
