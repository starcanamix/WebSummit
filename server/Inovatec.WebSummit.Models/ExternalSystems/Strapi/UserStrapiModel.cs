namespace Inovatec.WebSummit.Models.ExternalSystems.Strapi
{
    public class UserStrapiMidel
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Provider { get; set; }
        public string Password { get; set; } = string.Empty;
        public string? ResetPasswordToken { get; set; }
        public string? ConfirmationToken { get; set; }
        public bool Confirmed { get; set; }
        public bool Blocked { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string Role { get; set; } = string.Empty;
        public ICollection<LectureFeedback> LectureFeedbacks { get; set; } = new List<LectureFeedback>();
    }
}