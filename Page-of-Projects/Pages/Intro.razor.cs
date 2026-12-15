// --Copyright (c) 2026 Robert A. Howell

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
using TrafficRecord.Data;
using TrafficRecord.Domain.Models;

namespace ProjectsPage.Pages;

public partial class Intro : ComponentBase
{
    [Inject] private ILogger<Intro> Logger { get; set; } = default!;
    [Inject] private IHttpContextAccessor HttpContextAccessor { get; set; } = default!;

    protected override void OnInitialized()
    {
        TrafficRecordQueue Record = new(Logger);
        var context = HttpContextAccessor.HttpContext;
        if (context is null)
        {
            Logger.LogWarning("HttpContext is not available for Intro component.");
            return;
        }

        _ = new PageTrafficRecorder(nameof(Intro), Logger, Record, context);
    }
}