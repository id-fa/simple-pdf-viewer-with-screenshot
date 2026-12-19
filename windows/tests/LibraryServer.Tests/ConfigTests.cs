using LibraryServer.Core.Config;
using Xunit;

namespace LibraryServer.Tests;

public class ConfigTests
{
    [Theory]
    [InlineData("", "")]
    [InlineData("   ", "")]
    [InlineData("https://books.example.com", "https://books.example.com/")]
    [InlineData("https://books.example.com/", "https://books.example.com/")]
    [InlineData(" https://example.com/books ", "https://example.com/books/")]
    [InlineData("https://example.com/books/comic-viewer.html", "https://example.com/books/comic-viewer.html")]
    [InlineData("http://example.com:8080/x/?a=1#frag", "http://example.com:8080/x/")]
    public void PublicUrl_is_normalized(string input, string expected)
    {
        Assert.True(LibraryConfig.TryNormalizePublicUrl(input, out var normalized));
        Assert.Equal(expected, normalized);
    }

    [Theory]
    [InlineData("books.example.com")]
    [InlineData("/books/")]
    [InlineData("javascript:alert(1)")]
    [InlineData("file:///C:/Books/")]
    [InlineData("ftp://example.com/")]
    public void PublicUrl_rejects_non_http(string input)
    {
        Assert.False(LibraryConfig.TryNormalizePublicUrl(input, out var normalized));
        Assert.Equal("", normalized);
    }

    [Fact]
    public void Normalize_drops_invalid_public_url_and_keeps_new_keys_through_clone()
    {
        var bad = new LibraryConfig { PublicUrl = "not a url" }.Normalize();
        Assert.Equal("", bad.PublicUrl);

        var cfg = new LibraryConfig { PublicUrl = "https://example.com", ExitOnClose = true }.Normalize().Clone();
        Assert.Equal("https://example.com/", cfg.PublicUrl);
        Assert.True(cfg.ExitOnClose);
        Assert.False(new LibraryConfig().ExitOnClose);
    }
}
