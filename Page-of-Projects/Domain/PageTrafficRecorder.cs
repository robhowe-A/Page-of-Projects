// --Copyright (c) 2026 Robert A. Howell

using ProjectsPage.Pages;
using TrafficRecord.Data;

namespace ProjectsPage.Domain;

public class PageTrafficRecorder
{
    private readonly ILogger<PageTrafficRecorder> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public PageTrafficRecorder(ILogger<PageTrafficRecorder> logger, IHttpContextAccessor httpContextAccessor)
    {
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
    }

    public void RecordPageTraffic()
    {

        TrafficRecordQueue Record = new(_logger);
        var context = _httpContextAccessor.HttpContext;
        if (context is null)
        {
            _logger.LogWarning("HttpContext is not available for ProjectsSummary component.");

            return;
        }

        _ = new TrafficRecord.Domain.Models.PageTrafficRecorder(nameof(ProjectsSummary), _logger, Record, context);
    }
}