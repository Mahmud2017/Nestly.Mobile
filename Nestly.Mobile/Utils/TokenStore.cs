using System.Text.Json;

namespace Nestly.Mobile.Utils
{
    public static class TokenStore
    {
        private const string TokenKey = "jwt_token";

        public static Task SetAsync(string token) => SecureStorage.SetAsync(TokenKey, token);

        public static async Task<string?> GetAsync()
        {
            try { return await SecureStorage.GetAsync(TokenKey); }
            catch { return null; }
        }

        public static void Clear() => SecureStorage.Remove(TokenKey);

        public static bool IsExpired(string jwt)
        {
            try
            {
                var parts = jwt.Split('.');
                if (parts.Length != 3) return true;
                var json = System.Text.Encoding.UTF8.GetString(Base64UrlDecode(parts[1]));
                using var doc = JsonDocument.Parse(json);
                if (!doc.RootElement.TryGetProperty("exp", out var expProp)) return true;
                var exp = expProp.GetInt64();
                var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                return exp <= now;
            }
            catch { return true; }
        }

        private static byte[] Base64UrlDecode(string input)
        {
            input = input.Replace('-', '+').Replace('_', '/');
            switch (input.Length % 4)
            {
                case 2: input += "=="; break;
                case 3: input += "="; break;
            }
            return Convert.FromBase64String(input);
        }
    }
}
