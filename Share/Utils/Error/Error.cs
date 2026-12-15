namespace BusReservationService.Share.Utils.Error;

public class ApplicationErrorInfo
{
    public string Message { get; init; } = string.Empty;
    public string ErrorCode { get; init; } = string.Empty;
    public int StatusCode { get; init; } = 500;
}