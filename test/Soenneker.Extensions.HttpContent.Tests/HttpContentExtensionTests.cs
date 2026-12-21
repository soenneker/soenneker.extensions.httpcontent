using System;
using System.Net.Http;
using System.Threading;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.HttpContent.Tests;

public class HttpContentExtensionTests : UnitTest
{
    [Test]
    [Arguments("example.com", null, "example.com; Path=/")]
    [Arguments("https://EXAMPLE.com/a%20b?q=foo", null, "example.com; Path=/a%20b")]
    [Arguments("example.com", "/custom", "example.com; Path=/custom")]
    public async System.Threading.Tasks.Task CookiePreservesDomainAndPath(string input, string? path, string expected)
    {
        using var content = new ByteArrayContent([]);
        content.AddCookie("key", "a=b", input, path);
        await Assert.That(string.Join(",", content.Headers.GetValues("Cookie"))).IsEqualTo("key=a=b; Domain=" + expected);
    }

    [Test]
    public async System.Threading.Tasks.Task ClonePreservesBodyAndRepeatedHeaderValues(CancellationToken cancellationToken)
    {
        using var source = new StringContent("payload");
        source.Headers.Add("X-Test", new[] { "one", "two" });
        using var copy = await source.Clone(cancellationToken: cancellationToken);
        if (copy is null || string.Join(",", copy.Headers.GetValues("X-Test")) != "one,two" ||
            copy.Headers.ContentType?.MediaType != "text/plain" || await copy.ReadAsStringAsync(cancellationToken) != "payload")
            throw new InvalidOperationException("Content clone changed the body or headers.");
    }
}
