namespace StudentManagement.API.Interfaces
{
    public interface IEmailSender
    {
        /// <summary>
        /// True when messages really leave the server (SMTP). The development
        /// fallback only logs them, so it reports false.
        /// </summary>
        bool DeliversRealEmail { get; }

        Task SendAsync(string to, string subject, string body);
    }

    public interface IPasswordResetService
    {
        /// <summary>
        /// Starts a reset. Never reveals whether the e-mail has an account.
        /// Returns the reset link ONLY in the Development environment when no
        /// real e-mail is configured (so the flow can be tested locally);
        /// otherwise returns null.
        /// </summary>
        Task<string?> RequestResetAsync(string email);

        /// <summary>Sets a new password when the token is valid, unexpired and unused.</summary>
        Task<bool> ResetPasswordAsync(string token, string newPassword);
    }
}
