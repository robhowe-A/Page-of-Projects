// --Copyright (c) 2026 Robert A. Howell

using Microsoft.AspNetCore.Components;
using ProjectsPage.Domain;

namespace ProjectsPage.Pages.Database;

public partial class Spaceflight
{
    [Inject] public PageTrafficRecorder PageTrafficRecorder { get; set; } = default!;

    protected override void OnInitialized()
    {
        if (RendererInfo.IsInteractive)
            return;

        PageTrafficRecorder.RecordPageTraffic();
    }
}