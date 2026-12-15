namespace BusReservationService.Share.Utils.Error;

public class ApplicationErrorInfo
{
    public string Message { get; init; } = string.Empty;
    public string ErrorCode { get; init; } = string.Empty;
    public int StatusCode { get; init; } = 500;
}


public static class ApplicationServiceError
{
    /// <summary>
    /// アカウントが見つからない場合のエラー情報
    /// </summary>
    public static ApplicationErrorInfo AccountNotFound => new ApplicationErrorInfo {
        Message = "Account not found.",
        ErrorCode = "ACCOUNT_NOT_FOUND",
        StatusCode = 404
    };

    /// <summary>
    /// サインインに失敗した場合のエラー情報
    /// 具体情報は明記しない
    /// </summary>
    public static ApplicationErrorInfo SignInFailed => new ApplicationErrorInfo {
        Message = "Sign in failed.",
        ErrorCode = "SIGN_IN_FAILED",
        StatusCode = 401
    };

    /// <summary>
    /// ユーザーがすでに存在する場合のエラー情報
    /// </summary>
    public static ApplicationErrorInfo UserAlreadyExists => new ApplicationErrorInfo {
        Message = "User already exists.",
        ErrorCode = "USER_ALREADY_EXISTS",
        StatusCode = 409
    };

    /// <summary>
    /// メールアドレスがすでに使用されている場合のエラー情報
    /// </summary>
    public static ApplicationErrorInfo EmailAlreadyUsed => new ApplicationErrorInfo {
        Message = "Email already used.",
        ErrorCode = "EMAIL_ALREADY_USED",
        StatusCode = 409
    };

    /// <summary>
    /// 権限がない場合のエラー情報
    /// </summary>
    public static ApplicationErrorInfo Forbidden => new ApplicationErrorInfo {
        Message = "Forbidden.",
        ErrorCode = "FORBIDDEN",
        StatusCode = 403
    };

    /// <summary>
    /// 駐車場が見つからない場合のエラー情報
    /// </summary>
    public static ApplicationErrorInfo ParkingLotNotFound => new ApplicationErrorInfo {
        Message = "Parking lot not found.",
        ErrorCode = "PARKING_LOT_NOT_FOUND",
        StatusCode = 404
    };

    /// <summary>
    /// 駐車場を予約できない場合のエラー情報
    /// </summary>
    public static ApplicationErrorInfo CannotReserve => new ApplicationErrorInfo {
        Message = "Cannot reserve the parking lot.",
        ErrorCode = "CANNOT_RESERVE",
        StatusCode = 409
    };

    /// <summary>
    /// 予約が見つからない場合のエラー情報
    /// </summary>
    public static ApplicationErrorInfo ReservationNotFound => new ApplicationErrorInfo {
        Message = "Reservation not found.",
        ErrorCode = "RESERVATION_NOT_FOUND",
        StatusCode = 404
    };

    /// <summary>
    /// 予約に対するアクセス権がない場合のエラー情報
    /// </summary>
    public static ApplicationErrorInfo UnauthorizedReservationAccess => new ApplicationErrorInfo {
        Message = "Unauthorized reservation access.",
        ErrorCode = "UNAUTHORIZED_RESERVATION_ACCESS",
        StatusCode = 403
    };

    /// <summary>
    /// 予約がすでに存在する場合のエラー情報
    /// </summary>
    public static ApplicationErrorInfo ReservationAlreadyExists => new ApplicationErrorInfo {
        Message = "Reservation already exists.",
        ErrorCode = "RESERVATION_ALREADY_EXISTS",
        StatusCode = 409
    };

    /// <summary>
    /// 内部サーバーエラーの場合のエラー情報
    /// </summary>
    public static ApplicationErrorInfo InternalServerError => new ApplicationErrorInfo {
        Message = "Internal server error.",
        ErrorCode = "INTERNAL_SERVER_ERROR",
        StatusCode = 500
    };
}