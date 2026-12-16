// --Copyright (c) 2026 Robert A. Howell

using Microsoft.AspNetCore.Components;
using ProjectsPage.Domain;

namespace ProjectsPage.Components.Pages.Demos;

public partial class SecurePasswordGeneratorDemo
{
    [Inject] public PageTrafficRecorder PageTrafficRecorder { get; set; } = default!;

    protected override void OnInitialized()
    {
        if (RendererInfo.IsInteractive)
            return;

        PageTrafficRecorder.RecordPageTraffic();
    }
}