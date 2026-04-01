using System.Text;
using System.Net;

namespace spring2026_Project3_jkwest2.Services;

public static class SampleArtworkFactory
{
    public static (byte[] Bytes, string ContentType) CreateMoviePoster(string title, string genre)
    {
        var colors = PickPalette(title);
        var safeTitle = WebUtility.HtmlEncode(title);
        var safeGenre = WebUtility.HtmlEncode(genre);
        var svg = $$"""
                    <svg xmlns="http://www.w3.org/2000/svg" width="480" height="720" viewBox="0 0 480 720">
                      <defs>
                        <linearGradient id="bg" x1="0%" y1="0%" x2="100%" y2="100%">
                          <stop offset="0%" stop-color="{{colors.Start}}" />
                          <stop offset="100%" stop-color="{{colors.End}}" />
                        </linearGradient>
                      </defs>
                      <rect width="480" height="720" fill="url(#bg)" rx="32" />
                      <rect x="28" y="28" width="424" height="664" rx="24" fill="rgba(8,12,24,0.16)" stroke="rgba(255,255,255,0.24)" />
                      <text x="48" y="130" font-family="Segoe UI, Arial, sans-serif" font-size="28" fill="#f4f1de" letter-spacing="5">NOW SHOWING</text>
                      <text x="48" y="290" font-family="Georgia, serif" font-weight="700" font-size="50" fill="#ffffff">{{safeTitle}}</text>
                      <text x="48" y="370" font-family="Segoe UI, Arial, sans-serif" font-size="26" fill="#f4f1de">{{safeGenre}}</text>
                      <text x="48" y="620" font-family="Segoe UI, Arial, sans-serif" font-size="24" fill="#ffffff">CINEMASCOPE COLLECTION</text>
                    </svg>
                    """;

        return (Encoding.UTF8.GetBytes(svg), "image/svg+xml");
    }

    public static (byte[] Bytes, string ContentType) CreateActorPortrait(string name)
    {
        var colors = PickPalette(name);
        var initials = string.Concat(name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(part => char.ToUpperInvariant(part[0]))
            .Take(2));

        var safeName = WebUtility.HtmlEncode(name);
        var safeInitials = WebUtility.HtmlEncode(initials);
        var svg = $$"""
                    <svg xmlns="http://www.w3.org/2000/svg" width="480" height="560" viewBox="0 0 480 560">
                      <defs>
                        <linearGradient id="portrait" x1="0%" y1="0%" x2="100%" y2="100%">
                          <stop offset="0%" stop-color="{{colors.Start}}" />
                          <stop offset="100%" stop-color="{{colors.End}}" />
                        </linearGradient>
                      </defs>
                      <rect width="480" height="560" rx="36" fill="url(#portrait)" />
                      <circle cx="240" cy="200" r="110" fill="rgba(255,255,255,0.15)" />
                      <text x="240" y="225" text-anchor="middle" font-family="Segoe UI, Arial, sans-serif" font-size="84" font-weight="700" fill="#ffffff">{{safeInitials}}</text>
                      <text x="240" y="470" text-anchor="middle" font-family="Segoe UI, Arial, sans-serif" font-size="34" fill="#ffffff">{{safeName}}</text>
                    </svg>
                    """;

        return (Encoding.UTF8.GetBytes(svg), "image/svg+xml");
    }

    private static (string Start, string End) PickPalette(string input)
    {
        string[] starts = ["#0f4c5c", "#7f5539", "#3a5a40", "#5a189a", "#1b4965", "#5f0f40"];
        string[] ends = ["#e36414", "#ddb892", "#a3b18a", "#ff8500", "#62b6cb", "#9a031e"];
        var index = Math.Abs(input.GetHashCode()) % starts.Length;
        return (starts[index], ends[index]);
    }
}
