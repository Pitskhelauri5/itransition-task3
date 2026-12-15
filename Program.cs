using System.Numerics;

var builder = WebApplication.CreateBuilder(args);
var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
builder.WebHost.UseUrls($"http://127.0.0.1:{port}");

var app = builder.Build();

static BigInteger Gcd(BigInteger a, BigInteger b)
{
    while (b != 0)
    {
        var temp = b;
        b = a % b;
        a = temp;
    }
    return a;
}

static bool TryParseNatural(string? raw, out BigInteger value)
{
    value = BigInteger.Zero;
    if (string.IsNullOrWhiteSpace(raw))
        return false;

    var s = raw.Trim();
    if (s.StartsWith('+'))
        s = s[1..];

    if (s.Length == 0 || !s.All(char.IsAsciiDigit))
        return false;

    if (!BigInteger.TryParse(s, out value))
        return false;

    return value >= 1;
}

app.MapGet("/app/nikaficxelauri005_gmail_com", (HttpContext ctx) =>
{
    var xRaw = ctx.Request.Query["x"].ToString();
    var yRaw = ctx.Request.Query["y"].ToString();

    if (!TryParseNatural(xRaw, out var x) || !TryParseNatural(yRaw, out var y))
        return Results.Text("NaN", "text/plain");

    var lcm = (x / Gcd(x, y)) * y;
    return Results.Text(lcm.ToString(), "text/plain");
});

app.Run();