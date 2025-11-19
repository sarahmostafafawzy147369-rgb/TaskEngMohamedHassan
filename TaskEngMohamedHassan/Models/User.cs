using System.ComponentModel.DataAnnotations;

namespace TaskEngMohamedHassan.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Enter Name Yaaaamm")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Enter Password Yaaaamm")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Select Role Yaaaamm")]
        public Role role    { get; set; }
        [Required(ErrorMessage = "Select  Gender Yaaaamm")]
        public Gender Gender   { get; set; }
    }
    public enum Role
    {
        Admin,
        AnyUser
    }
    public enum Gender
    {
        Female,
        Male
    }
}
