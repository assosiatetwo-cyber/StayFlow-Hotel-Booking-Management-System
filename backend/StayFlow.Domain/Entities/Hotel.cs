using StayFlow.Domain.Exceptions;

namespace StayFlow.Domain.Entities;

public sealed class Hotel
{
    private const int NameMaxLength = 200;
    private const int LocationMaxLength = 300;
    private const int DescriptionMaxLength = 2000;

    private Hotel()
    {
    }

    public Hotel(string name, string location, string? description = null)
    {
        UpdateDetails(name, location, description);
    }

    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Location { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public bool IsActive { get; private set; } = true;

    public void UpdateDetails(string name, string location, string? description = null)
    {
        Name = ValidateRequiredText(name, NameMaxLength, "Hotel name");
        Location = ValidateRequiredText(location, LocationMaxLength, "Hotel location");
        Description = ValidateOptionalText(description, DescriptionMaxLength, "Hotel description");
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private static string ValidateRequiredText(string value, int maxLength, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException($"{fieldName} is required.");
        }

        var trimmedValue = value.Trim();
        if (trimmedValue.Length > maxLength)
        {
            throw new DomainException($"{fieldName} cannot exceed {maxLength} characters.");
        }

        return trimmedValue;
    }

    private static string? ValidateOptionalText(string? value, int maxLength, string fieldName)
    {
        var trimmedValue = value?.Trim();
        if (string.IsNullOrEmpty(trimmedValue))
        {
            return null;
        }

        if (trimmedValue.Length > maxLength)
        {
            throw new DomainException($"{fieldName} cannot exceed {maxLength} characters.");
        }

        return trimmedValue;
    }
}
