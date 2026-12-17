namespace BotDashboard.App.Components.Account;

/// <summary>
/// What the passkey-submit element posts back: either the browser's credential as JSON, or the
/// reason it could not get one.
/// </summary>
public class PasskeyInputModel
{
    public string CredentialJson { get; set; }
    public string Error { get; set; }
}
