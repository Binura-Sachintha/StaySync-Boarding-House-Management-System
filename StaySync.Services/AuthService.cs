using StaySync.Common;
using StaySync.Data.Repositories;

namespace StaySync.Services;

public class AuthService
{
    private readonly IUserRepository _userRepository;

    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public OperationResult Login(string username, string password, bool rememberMe)
    {
        if (!ValidationHelper.IsNotEmpty(username))
        {
            return OperationResult.Fail("Username is required.");
        }

        if (!ValidationHelper.IsNotEmpty(password))
        {
            return OperationResult.Fail("Password is required.");
        }

        var user = _userRepository.GetByUsername(username.Trim());
        if (user == null || !PasswordHasher.VerifyPassword(password, user.PasswordHash))
        {
            return OperationResult.Fail("Invalid username or password.");
        }

        SessionManager.CurrentUser = user;

        if (rememberMe)
        {
            SessionManager.RememberSession(user.Username);
        }
        else
        {
            SessionManager.ClearSession();
            SessionManager.CurrentUser = user;
        }

        return OperationResult.Ok("Login successful.");
    }

    public OperationResult UpdateCredentials(
        string currentUsername,
        string currentPassword,
        string newUsername,
        string newPassword,
        string confirmNewPassword)
    {
        if (!ValidationHelper.IsNotEmpty(currentUsername))
        {
            return OperationResult.Fail("Current username is required.");
        }

        if (!ValidationHelper.IsNotEmpty(currentPassword))
        {
            return OperationResult.Fail("Current password is required.");
        }

        if (!ValidationHelper.IsNotEmpty(newUsername))
        {
            return OperationResult.Fail("New username is required.");
        }

        if (!ValidationHelper.IsNotEmpty(newPassword))
        {
            return OperationResult.Fail("New password is required.");
        }

        if (!ValidationHelper.IsNotEmpty(confirmNewPassword))
        {
            return OperationResult.Fail("Password confirmation is required.");
        }

        if (!string.Equals(newPassword, confirmNewPassword, StringComparison.Ordinal))
        {
            return OperationResult.Fail("New password and confirmation do not match.");
        }

        var user = _userRepository.GetByUsername(currentUsername.Trim());
        if (user == null)
        {
            return OperationResult.Fail("Current username is incorrect.");
        }

        if (!PasswordHasher.VerifyPassword(currentPassword, user.PasswordHash))
        {
            return OperationResult.Fail("Current password is incorrect.");
        }

        var trimmedNewUsername = newUsername.Trim();
        if (_userRepository.UsernameExists(trimmedNewUsername, user.UserID))
        {
            return OperationResult.Fail("The new username is already in use.");
        }

        user.Username = trimmedNewUsername;
        user.PasswordHash = PasswordHasher.HashPassword(newPassword);
        _userRepository.Update(user);

        if (SessionManager.CurrentUser?.UserID == user.UserID)
        {
            SessionManager.CurrentUser = user;
        }

        return OperationResult.Ok("Credentials updated successfully. Changes will take effect on next login.");
    }
}
