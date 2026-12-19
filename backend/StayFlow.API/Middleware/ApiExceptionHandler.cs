using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StayFlow.Application.Exceptions;
using StayFlow.Domain.Exceptions;

namespace StayFlow.API.Middleware;

internal sealed class ApiExceptionHandler(
    ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            ValidationException =>
                (StatusCodes.Status400BadRequest, "Validation failed",
                    "One or more request values are invalid."),
            BookingCancellationWindowException =>
                (StatusCodes.Status409Conflict, "Cancellation window has closed",
                    "Customers may cancel only before the UTC check-in date."),
            BookingStateException =>
                (StatusCodes.Status409Conflict, "Booking state conflict",
                    "The booking cannot transition from its current status."),
            DomainException =>
                (StatusCodes.Status400BadRequest, "Business rule violation",
                    "The request violates a business rule."),
            HotelNotFoundException =>
                (StatusCodes.Status404NotFound, "Hotel not found",
                    "The requested hotel does not exist or is inactive."),
            RoomNotFoundException =>
                (StatusCodes.Status404NotFound, "Room not found",
                    "The requested room does not exist."),
            RoomNumberAlreadyExistsException =>
                (StatusCodes.Status409Conflict, "Room number already exists",
                    "A room with this number already exists in the hotel."),
            RoomUnavailableException =>
                (StatusCodes.Status409Conflict, "Room unavailable",
                    "The room is inactive or already booked for the selected dates."),
            _ => (0, string.Empty, string.Empty)
        };

        if (statusCode == 0)
        {
            return false;
        }

        logger.LogInformation(
            "Returning HTTP {StatusCode} Problem Details for {RequestPath}: {Title}.",
            statusCode,
            httpContext.Request.Path,
            title);
        httpContext.Response.StatusCode = statusCode;

        if (exception is ValidationException validationException)
        {
            var errors = validationException.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).Distinct().ToArray());

            var validationProblem = new ValidationProblemDetails(errors)
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            await httpContext.Response.WriteAsJsonAsync(validationProblem, cancellationToken);
            return true;
        }

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}
