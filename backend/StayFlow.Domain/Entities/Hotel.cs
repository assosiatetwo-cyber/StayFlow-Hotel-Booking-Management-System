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
        Id = Guid.NewGuid();
        UpdateDetails(name, location, description);
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Location { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public void UpdateDetails(string name, string location, string? description = null)
    {
        Name = ValidateRequiredText(name, NameMaxLength, "Hotel name");
        Location = ValidateRequiredText(location, LocationMaxLength, "Hotel location");
        Description = ValidateOptionalText(description, DescriptionMaxLength, "Hotel description");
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
