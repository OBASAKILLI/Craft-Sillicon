using System.ComponentModel.DataAnnotations;

namespace Craf_Sillicon.Models;

public class CorporateModel
{
    [Required]
    public string ClientId { get; set; } = string.Empty;

    [Required]
    public string ClientType { get; set; } = string.Empty;

    public string ApplicationId { get; set; } = string.Empty;

    [Required]
    public string SegmentType { get; set; } = string.Empty;

    [Required]
    public string ClientName { get; set; } = string.Empty;

    [Required]
    public string SubSegmentType { get; set; } = string.Empty;

    public string BaseId { get; set; } = string.Empty;

    [Required]
    public string ClientClassification { get; set; } = string.Empty;

    [Required]
    public string CompanyName { get; set; } = string.Empty;

    [Required]
    public string LineOfBusiness { get; set; } = string.Empty;

    public string? LineOfBusinessMoreInfo { get; set; }

    public string? NatureOfBusiness { get; set; }

    [Required]
    public string IdentificationType { get; set; } = string.Empty;

    [Required]
    public string RegistrationNo { get; set; } = string.Empty;

    public DateTime? DateOfRegistration { get; set; }

    [Required]
    public string RegisteredAt { get; set; } = string.Empty;

    [Required]
    public string RegisteredOffice { get; set; } = string.Empty;

    [Required]
    public string BusinessStartedYear { get; set; } = string.Empty;

    [Required]
    public string NumberOfEmployees { get; set; } = string.Empty;

    public string? Comments { get; set; }

    public string? Website { get; set; }

    public string? OpenedBy { get; set; }

    public string? OpenedOn { get; set; }

    [Required]
    public string RelationshipManager { get; set; } = string.Empty;

    [Required]
    public string TinNumber { get; set; } = string.Empty;

    public BehindTheSceneModel BehindTheScene { get; set; } = new();
}
