using BusReservationService.Domain.ValueObject.AccountRole;
using BusReservationService.Domain.ValueObject.AccountStatus;
using BusReservationService.Domain.ValueObject.UserType;
using BusReservationService.Models;
using BusReservationService.Services.Interface;
using BusReservationService.Share;
using BusReservationService.Share.Utils.Error;
using FastEndpoints;

namespace BusReservationService.Endpoints.User;

internal class GetUserProfile(IUserProfileQueryService userProfileQueryService) : Endpoint<GetUserProfileRequest, GetUserProfileResponse>
{
    public override void Configure()
    {
        Verbs(Http.GET);
        Routes("/user/profile");
        Claims("AccountId");
        Roles("User");
    }

    public override async Task HandleAsync(GetUserProfileRequest req, CancellationToken c)
    {
        var result = await userProfileQueryService
        .GetUserProfileByAccountIdAsync(req.AccountId);
        if (result is Err<UserProfile, ApplicationErrorInfo> (var e))
        {
            AddError(e.Message, e.ErrorCode);
            await Send.NotFoundAsync();
            return;
        }

        await Send.OkAsync(new GetUserProfileResponse(result.Unwrap()));
    }
}

internal record GetUserProfileRequest
{
    [FromClaim]
    public Guid AccountId { get; set; } = Guid.Empty;
}

internal record GetUserProfileResponse(UserProfile UserProfile);