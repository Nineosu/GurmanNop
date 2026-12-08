namespace Nop.Core.Security;

/// <summary>
/// Represents default values related to account security rate limiting
/// </summary>
public static partial class NopRateLimitingDefaults
{
    #region Policies

    /// <summary>
    /// Gets the name of the login rate limiting policy
    /// </summary>
    public const string LoginPolicy = "Nop.Login";

    /// <summary>
    /// Gets the name of the password recovery request rate limiting policy
    /// </summary>
    public const string PasswordRecoveryPolicy = "Nop.PasswordRecovery";

    /// <summary>
    /// Gets the name of the password recovery confirmation rate limiting policy
    /// </summary>
    public const string PasswordRecoveryConfirmPolicy = "Nop.PasswordRecoveryConfirm";

    /// <summary>
    /// Gets the name of the registration rate limiting policy
    /// </summary>
    public const string RegistrationPolicy = "Nop.Registration";

    #endregion

    #region Limits

    /// <summary>
    /// Gets the maximum number of login attempts per minute per client
    /// </summary>
    public const int LoginPermitLimit = 10;

    /// <summary>
    /// Gets the maximum number of password recovery requests per minute per client
    /// </summary>
    public const int PasswordRecoveryPermitLimit = 5;

    /// <summary>
    /// Gets the maximum number of password recovery confirmations per minute per client
    /// </summary>
    public const int PasswordRecoveryConfirmPermitLimit = 10;

    /// <summary>
    /// Gets the maximum number of registrations per minute per client
    /// </summary>
    public const int RegistrationPermitLimit = 5;

    #endregion
}
