// --Copyright (c) 2026 Robert A. Howell

using Microsoft.AspNetCore.Components;
using ProjectsPage.Domain;

namespace ProjectsPage.Components.Pages.Websites;

public partial class RHDevelopingDocs
{
    [Inject] public PageTrafficRecorder PageTrafficRecorder { get; set; } = default!;

    protected override void OnInitialized()
    {
        if (RendererInfo.IsInteractive)
            return;

        PageTrafficRecorder.RecordPageTraffic();
    }
}