using ConfranceeMSApp.DAL.Configurations;
using ConfranceeMSApp.DAL.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ConfranceeMSApp.DAL.Entities;
[EntityTypeConfiguration(typeof(PersonConfiguration))]
public class Person : BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateOnly DateOfBirth { get; set; }
    [Required (ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; }
    [Phone(ErrorMessage = "Invalid phone number.")]
    public string Phone { get; set; } = string.Empty;
    public string UserId { get; set; }
    public IdentityUser User { get; set; } = null!;
    public PersonRole Role { get; set; }

    public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    public ICollection<Invitation> Invitations { get; set; } = new List<Invitation>();

}
