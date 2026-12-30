// --Copyright (c) 2026 Robert A. Howell

using System.Data;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using ProjectsPage.Domain;
using ProjectsPage.Infrastructure;

namespace ProjectsPage.Components.Primary;

public partial class GlobalNavPanel : ComponentBase
{
    private bool _toggleGlobalNavCollapse = false;

    private List<FrameSelectionOption> AllSelections { get; set; } = [];
    private void ToggleGlobalNavCollapse()
    {
        _toggleGlobalNavCollapse = !_toggleGlobalNavCollapse;
    }

    public static List<DomainOption> DomainOptionsData(string projectName)
    {
        ArgumentNullException.ThrowIfNull(projectName);

        var websitesDocsArray = new FrameSelectionFetch().GetWebsitesData(projectName);

        if (websitesDocsArray == null) throw new DataException("Data fetch is null");

        var websitesData = websitesDocsArray.First();

        return JsonSerializer.Deserialize<List<DomainOption>>(websitesData,
                                                              new JsonSerializerOptions
                                                              { PropertyNameCaseInsensitive = true }) ??
                throw new ApplicationException("WebsitesOptions is null");
    }
}