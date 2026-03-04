using PuppeteerSharp;

namespace LetsInvitesWorld.Services
{
    public class PdfService
    {
        private static bool _isChromiumDownloaded = false;

        public async Task<byte[]> GenerateInvitationPdfAsync(string html)
        {
            if (!_isChromiumDownloaded)
            {
                var browserFetcher = new BrowserFetcher();
                await browserFetcher.DownloadAsync(); // no arguments needed in recent versions
                _isChromiumDownloaded = true;
            }

            var launchOptions = new LaunchOptions
            {
                Headless = true,
                Args = new[] { "--no-sandbox", "--disable-setuid-sandbox" }
            };

            using var browser = await Puppeteer.LaunchAsync(launchOptions);
            using var page = await browser.NewPageAsync();

            await page.SetViewportAsync(new ViewPortOptions
            {
                Width = 800,
                Height = 600
            });

            await page.SetContentAsync(html, new NavigationOptions
            {
                WaitUntil = new[] { WaitUntilNavigation.Load }
            });

            var pdfBytes = await page.PdfDataAsync(new PdfOptions
            {
                Width = "800px",
                Height = "600px",
                PrintBackground = true
            });

            return pdfBytes;
        }
    }
}