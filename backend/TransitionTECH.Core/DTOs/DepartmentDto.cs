using System.ComponentModel.DataAnnotations;

namespace TransitionTECH.Core.DTOs;

public class DepartmentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Manager { get; set; }
    public DateTime CreatedAt { get; set; }
    public int EmployeeCount { get; set; }
}

public class CreateDepartmentDto
{
    [Required(ErrorMessage = "Department name is required")]
    [StringLength(200, ErrorMessage = "Department name cannot exceed 200 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Manager name cannot exceed 100 characters")]
    public string? Manager { get; set; }
}
