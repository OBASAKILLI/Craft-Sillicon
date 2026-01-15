using System.ComponentModel.DataAnnotations;

namespace Craf_Sillicon.Models;

public class AddressModel
{
    [Required]
    public string ResidentialAddress { get; set; } = string.Empty;

    [Required]
    public string BusinessAddress { get; set; } = string.Empty;

    [Required]
    public string OfficeAddress { get; set; } = string.Empty;

    [Required]
    public string MailingAddress { get; set; } = string.Empty;

    [Required]
    public string HomeCountryAddress { get; set; } = string.Empty;

    public string? Address2 { get; set; }

    public string? Street { get; set; }

    public string? RegionText { get; set; }

    public string? ZipCode { get; set; }

    [Required]
    public string Country { get; set; } = string.Empty;

    [Required]
    public string Region { get; set; } = string.Empty;

    [Required]
    public string Ward { get; set; } = string.Empty;

    [Required]
    public string District { get; set; } = string.Empty;

    [Required]
    public string PhoneWork { get; set; } = string.Empty;

    public string? PhoneHome { get; set; }

    [Required]
    public string FaxNo { get; set; } = string.Empty;

    [Required]
    public string Mobile { get; set; } = string.Empty;

    public string? LandMark { get; set; }

    [Required]
    [EmailAddress]
    public string EmailId { get; set; } = string.Empty;

    public BehindTheSceneModel BehindTheScene { get; set; } = new();
}
