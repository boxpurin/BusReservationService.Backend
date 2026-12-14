using BusReservationService.Domain.ValueObject.AccountRole;
using BusReservationService.Domain.ValueObject.AccountStatus;
using BusReservationService.Domain.ValueObject.UserType;
using BusReservationService.Models;
using BusReservationService.Services.Interface;
using FastEndpoints;
using FluentValidation;

namespace BusReservationService.Endpoints.User;

internal class UpdateUserProfile(IUserProfileCommandService userProfileCommandService) : Endpoint<UpdateUserProfileRequest, UpdateUserProfileResponse>
{

    public override void Configure()
    {
        Post("/user/profile");
        Claims("AccuntId");
    }

    public override async Task HandleAsync(UpdateUserProfileRequest req, CancellationToken ct)
    {
        // Implement the logic to update the user profile here
        var dto = new UpdateUserProfileDto(
            req.AccuntId,
            req.FirstName,
            req.LastName,
            req.ZipCode,
            req.StreetAddress,
            req.PhoneNumber,
            req.FaxNumber
        );

        var result = await userProfileCommandService.UpdateUserProfileAsync(dto);


        var updated = result.Unwrap();

        await Send.OkAsync(new UpdateUserProfileResponse
        {
            UpdatedProfile = updated
        }, cancellation: ct);
    }
}


internal record UpdateUserProfileRequest
{
    [FromClaim]
    public Guid AccuntId { get; init; }
    public string? Email { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? ZipCode { get; init; }
    public string? StreetAddress { get; init; }
    public string? PhoneNumber { get; init; }
    public string? FaxNumber { get; init; }
}

class UpdateUserProfileValidator : Validator<UpdateUserProfileRequest>
{
    public UpdateUserProfileValidator()
    {
        RuleFor(x => x.Email)
            .EmailAddress();
        RuleFor(x => x.ZipCode);
        RuleFor(x => x.StreetAddress);
        RuleFor(x => x.PhoneNumber);
        RuleFor(x => x.FaxNumber);
    }
}

internal record UpdateUserProfileResponse
{
    public required UserProfile UpdatedProfile { get; init; }
}
