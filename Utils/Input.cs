namespace ProjectInfos.Api.Utils
{
    public static class Input
    {
        public static string TrimOrEmpty(string? s) => (s ?? "").Trim();

        public static bool IsAscii(string s) => s.All(c => c <= 127);

        public static string NormalizeEmail(string s) => TrimOrEmpty(s).ToLowerInvariant();

        public static string NormalizePassword(string s) => TrimOrEmpty(s);
    }
}
