using System.Security.Cryptography;
using System.Text.RegularExpressions;
using lab4_13.Server.api.Models;
using lab4_13.Server.api.Protocol;
using Microsoft.EntityFrameworkCore;

namespace lab4_13.Server.api.Services;

public record LoginResult(int UserId, string Email, string Token, DateTime ExpiresAt);

public class AuthService
{
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(8);
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", RegexOptions.Compiled);
    private const string SpecialChars = "!@#$%^&*()-_=+[]{}|;:'\",.<>?/";

    private readonly AppDbContext _db;
    private readonly PasswordHasher _hasher;

    public AuthService(AppDbContext db, PasswordHasher hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    /// <summary>Реєстрація нового користувача (валідація → перевірка дубліката → запис хеша).</summary>
    public async Task<int> RegisterAsync(string email, string password, CancellationToken ct)
    {
        if (!EmailRegex.IsMatch(email) || email.Length > 120)
            throw new AppException("VALIDATION", "Некоректна адреса електронної пошти.");
        ValidatePassword(password);

        var emailLower = email.ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email.ToLower() == emailLower, ct))
            throw new AppException("CONFLICT", "Користувач з такою електронною поштою вже зареєстрований.");

        var user = new User
        {
            Email = email,
            PasswordHash = _hasher.Hash(password),
            CreatedAt = DateTime.Now
        };
        _db.Users.Add(user);
        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // гонка: інший клієнт встиг зареєструвати ту саму пошту
            throw new AppException("CONFLICT", "Користувач з такою електронною поштою вже зареєстрований.");
        }

        return user.Id;
    }

    /// <summary>Вхід: перевірка наявності користувача → верифікація пароля → створення сесії.</summary>
    public async Task<LoginResult> LoginAsync(string email, string password, CancellationToken ct)
    {
        var emailLower = email.ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == emailLower, ct);
        if (user == null)
            throw new AppException("USER_NOT_FOUND", "Користувача з такою поштою не знайдено.");
        if (!_hasher.Verify(password, user.PasswordHash))
            throw new AppException("WRONG_PASSWORD", "Невірний пароль.");

        var now = DateTime.Now;
        var session = new Session
        {
            UserId = user.Id,
            Token = Base64Url(RandomNumberGenerator.GetBytes(32)),
            CreatedAt = now,
            ExpiresAt = now + SessionLifetime
        };
        _db.Sessions.Add(session);
        await _db.SaveChangesAsync(ct);
        return new LoginResult(user.Id, user.Email, session.Token, session.ExpiresAt);
    }

    /// <summary>Повертає активну сесію або кидає UNAUTHORIZED.</summary>
    public async Task<Session> RequireSessionAsync(string token, CancellationToken ct)
    {
        var s = await _db.Sessions.Include(x => x.User).FirstOrDefaultAsync(x => x.Token == token, ct);
        if (s == null || s.ClosedAt != null || s.ExpiresAt <= DateTime.Now)
            throw new AppException("UNAUTHORIZED", "Сесія не активна або завершилась. Увійдіть у систему знову.");
        return s;
    }

    /// <summary>Вихід: перевірка сесії → закриття сесії в БД.</summary>
    public async Task LogoutAsync(string token, CancellationToken ct)
    {
        var s = await RequireSessionAsync(token, ct);
        s.ClosedAt = DateTime.Now;
        await _db.SaveChangesAsync(ct);
    }

    private static void ValidatePassword(string password)
    {
        if (password.Length < 8) throw new AppException("VALIDATION", "Пароль має бути не коротшим за 8 символів.");
        if (!password.Any(char.IsUpper)) throw new AppException("VALIDATION", "Пароль має містити хоча б одну велику літеру.");
        if (!password.Any(char.IsLower)) throw new AppException("VALIDATION", "Пароль має містити хоча б одну малу літеру.");
        if (!password.Any(char.IsDigit)) throw new AppException("VALIDATION", "Пароль має містити хоча б одну цифру.");
        if (!password.Any(c => SpecialChars.Contains(c))) throw new AppException("VALIDATION", "Пароль має містити хоча б один спеціальний символ.");
    }

    private static string Base64Url(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
