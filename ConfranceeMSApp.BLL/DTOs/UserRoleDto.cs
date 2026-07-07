namespace ConfranceeMSApp.BLL.DTOs;

public record UserRoleDto
{
    public string Id { get; set; }
    public List<string> Roles { get; set; }
    public IList<string> SelectedRole { get; set; }
}
