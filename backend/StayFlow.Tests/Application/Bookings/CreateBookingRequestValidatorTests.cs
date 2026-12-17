using StayFlow.Application.Bookings;

namespace StayFlow.Tests.Application.Bookings;

public class CreateBookingRequestValidatorTests
{
    [Fact]
    public void Validate_AcceptsValidRequest()
    {
        var request = new CreateBookingRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new DateOnly(2027, 1, 10),
            new DateOnly(2027, 1, 13));

        var result = ValidateRequest(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_RejectsEmptyRoomAndGuestIds()
    {
        var request = new CreateBookingRequest(
            Guid.Empty,
            Guid.Empty,
            new DateOnly(2027, 1, 10),
            new DateOnly(2027, 1, 13));

        var result = ValidateRequest(request);

        Assert.Contains(nameof(request.RoomId), result.ErrorProperties);
        Assert.Contains(nameof(request.GuestId), result.ErrorProperties);
    }

    [Fact]
    public void Validate_RejectsCheckoutOnOrBeforeCheckin()
    {
        var checkIn = new DateOnly(2027, 1, 10);
        var request = new CreateBookingRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            checkIn,
            checkIn);

        var result = ValidateRequest(request);

        Assert.Contains(nameof(request.CheckOut), result.ErrorProperties);
    }

    [Fact]
    public void Validate_RejectsDefaultDates()
    {
        var request = new CreateBookingRequest(
            Guid.NewGuid(),
            Guid.NewGuid(),
            default,
            default);

        var result = ValidateRequest(request);

        Assert.Contains(nameof(request.CheckIn), result.ErrorProperties);
        Assert.Contains(nameof(request.CheckOut), result.ErrorProperties);
    }

    private static ValidationSummary ValidateRequest(CreateBookingRequest request)
    {
        var validatorType = typeof(CreateBookingRequest).Assembly.GetType(
            "StayFlow.Application.Bookings.CreateBookingRequestValidator",
            throwOnError: true)!;
        var validator = Activator.CreateInstance(validatorType)!;
        var validateMethod = validatorType.GetMethod("Validate", new[] { request.GetType() })!;
        var result = validateMethod.Invoke(validator, new object[] { request })!;
        var resultType = result.GetType();
        var isValid = (bool)resultType.GetProperty("IsValid")!.GetValue(result)!;
        var errors = (System.Collections.IEnumerable)resultType
            .GetProperty("Errors")!
            .GetValue(result)!;
        var errorProperties = new System.Collections.Generic.List<string>();

        foreach (var error in errors)
        {
            errorProperties.Add((string)error!.GetType()
                .GetProperty("PropertyName")!
                .GetValue(error)!);
        }

        return new ValidationSummary(isValid, errorProperties);
    }

    private sealed record ValidationSummary(bool IsValid, System.Collections.Generic.List<string> ErrorProperties);
}
