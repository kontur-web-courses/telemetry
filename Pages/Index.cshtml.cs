using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace telemetry.Pages;

public class IndexModel : PageModel
{
    private readonly Metrics _metrics;

    public IndexModel(Metrics metrics)
    {
        _metrics = metrics;
    }

    public void OnGet()
    {
        var stopwatch = Stopwatch.StartNew();
        var count = Random.Shared.Next(100);
        for (var i = 0; i < count; i++)
        {
            Console.Write("1");
        }

        stopwatch.Stop();
        _metrics.RequestToIndex(stopwatch.Elapsed);
    }
}
