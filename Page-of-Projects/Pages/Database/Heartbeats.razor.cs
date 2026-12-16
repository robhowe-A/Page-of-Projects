// --Copyright (c) 2026 Robert A. Howell

namespace ProjectsPage.Pages.Database;

public partial class Heartbeats
{
    protected override void OnInitialized()
    {
        if (RendererInfo.IsInteractive)
            return;

        PageTrafficRecorder.RecordPageTraffic();
    }
}