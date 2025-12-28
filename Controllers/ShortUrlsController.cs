using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace UrlShortener.Controllers;

public class ShortUrlsController : Controller
{
    private static readonly List<ShortUrl> _shortUrls = new(); 

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return Content("❌ URL не может быть пустым.", "text/plain");

   
        if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            url = "https://" + url.TrimStart('/');

        
        string code;
        do
        {
            code = Math.Abs(url.GetHashCode() + _shortUrls.Count).ToString("x").Substring(0, 6);
        } while (_shortUrls.Any(x => x.ShortCode == code));

        
        _shortUrls.Add(new ShortUrl
        {
            OriginalUrl = url,
            ShortCode = code
        });

        
        string shortUrl = $"{Request.Scheme}://{Request.Host}/{code}";

       
        return Content($@"
<!DOCTYPE html>
<html lang=""ru"">
<head>
    <meta charset=""UTF-8"">
    <title>✅ Ссылка сокращена</title>
    <style>body {{ font-family: sans-serif; max-width: 600px; margin: 50px auto; padding: 20px; }}</style>
</head>
<body>
    <h2>✅ Ссылка сокращена!</h2>
    <p><strong>Оригинал:</strong><br><a href=""{url}"" target=""_blank"">{url}</a></p>
    <p><strong>Короткая:</strong><br>
        <a href=""{shortUrl}"" target=""_blank"">{shortUrl}</a>
    </p>
    <a href=""/ShortUrls"" style=""display: inline-block; margin-top: 20px; color: #007bff;"">← Назад</a>
</body>
</html>", "text/html", System.Text.Encoding.UTF8);
    }

    public IActionResult RedirectToOriginal(string shortCode)
    {
        var item = _shortUrls.FirstOrDefault(x => x.ShortCode == shortCode);
        if (item == null)
            return Content("❌ Ссылка не найдена.", "text/plain", System.Text.Encoding.UTF8);

        return RedirectPermanent(item.OriginalUrl);
    }
}


public class ShortUrl
{
    public string OriginalUrl { get; set; } = string.Empty;
    public string ShortCode { get; set; } = string.Empty;
}