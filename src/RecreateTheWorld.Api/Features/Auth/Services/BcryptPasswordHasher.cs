namespace RecreateTheWorld.Api.Features.Auth.Services;

public sealed class BcryptPasswordHasher : IPasswordHasher
{
    // Bcrypt salt tự sinh trong hash; cost 11 cân bằng giữa an toàn và độ trễ đăng nhập.
    private const int WorkFactor = 11;

    // Hash giả để vẫn chạy bcrypt khi email không tồn tại, tránh lộ qua thời gian phản hồi.
    private static readonly Lazy<string> DummyHash = new(
        () => BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString("N"), WorkFactor)
    );

    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public bool Verify(string password, string passwordHash)
    {
        if (string.IsNullOrEmpty(passwordHash))
        {
            _ = BCrypt.Net.BCrypt.Verify(password, DummyHash.Value);
            return false;
        }

        try
        {
            // BCrypt.Verify so sánh constant-time để không lộ thông tin qua timing.
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            // Hash lưu trong DB hỏng vẫn coi là sai thông tin đăng nhập, không lộ lỗi nội bộ.
            return false;
        }
    }
}
