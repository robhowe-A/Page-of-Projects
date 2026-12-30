// --Copyright (c) 2026 Robert A. Howell

using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using ProjectsPage.Domain;

namespace UnitTests;

public class FrameSelectionOptionTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private const string FullDocumentJson = """
        {
            "Href": "/websites/randomwebbits",
            "Title": "Random Web Bits",
            "InnerText": "Random Web Bits",
            "ExternalHref": "https://www.randomwebbits.com/",
            "ExternalTitle": "www.randomwebbits.com",
            "ImageUrl": "./images/RWB__2026-02-05.png",
            "ImageAltText": "Website tile image.",
            "ReferenceHrefs": [],
            "SelectionDetails": {
                "Details": "An interactive website providing information and insights about the web and web development.",
                "ProgrammingLanguage": "TypeScript",
                "Framework": "Node",
                "Deployment": "Azure App Service",
                "SecondaryLanguage": [ "JavaScript", "C#" ],
                "DetailsList": [ "First detail", "Second detail" ],
                "Descriptions": [ "First description" ],
                "StartDateMonth": "2022-12",
                "Miscellaneous": {
                    "Items": [ "Misc item" ],
                    "RequirementsOl": [ "Requirement" ]
                },
                "Database": {
                    "Name": "Projects",
                    "Engine": "SQL Server",
                    "DataAccess": "Entity Framework, ORM",
                    "Migrations": false,
                    "HasDatabase": true,
                    "ApproachType": "Database First",
                    "IsRelationalDb": true
                },
                "HostingDetails": {
                    "OS": "Linux",
                    "IsCloud": true,
                    "WebServer": "Kestrel",
                    "CloudProvider": "Azure",
                    "Containerized": false
                }
            },
            "IsSelected": true,
            "Type": "frontend",
            "Networking": {
                "IsCloud": true,
                "Security": "TLS",
                "IsProxyBased": true,
                "DnsRecordTypes": [ "A", "AAAA", "CNAME" ],
                "IpAccessControlled": false,
                "BackendUriEndpoints": [ "/api" ]
            },
            "Guid": "7c9e6679-7425-40de-944b-e07fc1f90ae7"
        }
        """;

    private const string MinimalDocumentJson = """
        {
            "Href": "/websites/minimal",
            "Title": "Minimal",
            "InnerText": "Minimal",
            "ExternalHref": "https://example.com/",
            "ExternalTitle": "example.com",
            "ImageUrl": "./images/minimal.png",
            "ImageAltText": "Minimal tile image.",
            "SelectionDetails": {},
            "Type": "frontend",
            "Networking": {}
        }
        """;

    [Fact]
    public void Deserialize_FullDocument_MapsAllValues()
    {
        FrameSelectionOption option = Deserialize(FullDocumentJson);

        Assert.Equal("/websites/randomwebbits", option.Href);
        Assert.Equal("Random Web Bits", option.Title);
        Assert.Equal("Random Web Bits", option.InnerText);
        Assert.Equal("https://www.randomwebbits.com/", option.ExternalHref);
        Assert.Equal("www.randomwebbits.com", option.ExternalTitle);
        Assert.Equal("./images/RWB__2026-02-05.png", option.ImageUrl);
        Assert.Equal("Website tile image.", option.ImageAltText);
        Assert.Empty(option.ReferenceHrefs!);
        Assert.True(option.IsSelected);
        Assert.Equal("frontend", option.Type);
        Assert.Equal(Guid.Parse("7c9e6679-7425-40de-944b-e07fc1f90ae7"), option.Guid);
        Assert.Empty(option.DocHrefTitles);

        SelectionDetails details = option.SelectionDetails;
        Assert.Equal("An interactive website providing information and insights about the web and web development.", details.Details);
        Assert.Equal("TypeScript", details.ProgrammingLanguage);
        Assert.Equal("Node", details.Framework);
        Assert.Equal("Azure App Service", details.Deployment);
        Assert.Equal([ "JavaScript", "C#" ], details.SecondaryLanguage!);
        Assert.Equal([ "First detail", "Second detail" ], details.DetailsList!);
        Assert.Equal([ "First description" ], details.Descriptions!);
        Assert.Equal("2022-12", details.StartDateMonth);
        Assert.Equal(new DateOnly(2022, 12, 1), details.StartDate);
        Assert.Equal([ "Misc item" ], details.Miscellaneous!.Items!);
        Assert.Equal([ "Requirement" ], details.Miscellaneous.RequirementsOl!);

        Database database = details.Database!;
        Assert.Equal("Projects", database.Name);
        Assert.Equal("SQL Server", database.Engine);
        Assert.Equal("Entity Framework, ORM", database.DataAccess);
        Assert.False(database.Migrations);
        Assert.True(database.HasDatabase);
        Assert.Equal("Database First", database.ApproachType);
        Assert.True(database.IsRelationalDb);

        HostingDetails hosting = details.HostingDetails!;
        Assert.Equal("Linux", hosting.OS);
        Assert.True(hosting.IsCloud);
        Assert.Equal("Kestrel", hosting.WebServer);
        Assert.Equal("Azure", hosting.CloudProvider);
        Assert.False(hosting.Containerized);

        Networking networking = option.Networking;
        Assert.True(networking.IsCloud);
        Assert.Equal("TLS", networking.Security);
        Assert.True(networking.IsProxyBased);
        Assert.Equal([ "A", "AAAA", "CNAME" ], networking.DnsRecordTypes!);
        Assert.False(networking.IpAccessControlled);
        Assert.Equal([ "/api" ], networking.BackendUriEndpoints!);
    }

    [Fact]
    public void Deserialize_CaseInsensitivePropertyNames_MapsValues()
    {
        JsonNode document = JsonNode.Parse(FullDocumentJson)!;
        string lowercaseJson = LowercasePropertyNames(document).ToJsonString();

        FrameSelectionOption option = Deserialize(lowercaseJson);

        Assert.Equal("Random Web Bits", option.Title);
        Assert.Equal("TypeScript", option.SelectionDetails.ProgrammingLanguage);
        Assert.Equal("TLS", option.Networking.Security);
        Assert.Equal(Guid.Parse("7c9e6679-7425-40de-944b-e07fc1f90ae7"), option.Guid);
    }

    [Fact]
    public void Deserialize_OptionalMembersOmitted_UsesDefaults()
    {
        JsonObject document = JsonNode.Parse(FullDocumentJson)!.AsObject();
        document.Remove("IsSelected");
        document.Remove("ReferenceHrefs");
        document.Remove("Guid");

        FrameSelectionOption option = Deserialize(document.ToJsonString());

        Assert.False(option.IsSelected);
        Assert.Null(option.ReferenceHrefs);
        Assert.Null(option.Guid);
        Assert.Empty(option.DocHrefTitles);
    }

    [Fact]
    public void Deserialize_MinimalDocument_DefaultsOptionalAndNestedMembers()
    {
        FrameSelectionOption option = Deserialize(MinimalDocumentJson);

        Assert.False(option.IsSelected);
        Assert.Null(option.ReferenceHrefs);
        Assert.Null(option.Guid);
        Assert.Empty(option.DocHrefTitles);

        SelectionDetails details = option.SelectionDetails;
        Assert.Null(details.Details);
        Assert.Null(details.ProgrammingLanguage);
        Assert.Null(details.Framework);
        Assert.Null(details.Deployment);
        Assert.Null(details.SecondaryLanguage);
        Assert.Null(details.DetailsList);
        Assert.Null(details.Descriptions);
        Assert.Null(details.StartDateMonth);
        Assert.Null(details.StartDate);
        Assert.Null(details.Miscellaneous);
        Assert.Null(details.Database);
        Assert.Null(details.HostingDetails);

        Networking networking = option.Networking;
        Assert.Null(networking.IsCloud);
        Assert.Null(networking.Security);
        Assert.Null(networking.IsProxyBased);
        Assert.Null(networking.DnsRecordTypes);
        Assert.Null(networking.IpAccessControlled);
        Assert.Null(networking.BackendUriEndpoints);
    }

    [Fact]
    public void Deserialize_ExplicitFalseAndNullOptionalValues_PreservesValues()
    {
        JsonObject document = JsonNode.Parse(FullDocumentJson)!.AsObject();
        document["IsSelected"] = false;
        document["Guid"] = null;
        document["ReferenceHrefs"] = null;

        FrameSelectionOption option = Deserialize(document.ToJsonString());

        Assert.False(option.IsSelected);
        Assert.Null(option.Guid);
        Assert.Null(option.ReferenceHrefs);
        Assert.Empty(option.DocHrefTitles);
        Assert.Equal("TypeScript", option.SelectionDetails.ProgrammingLanguage);
        Assert.Equal("TLS", option.Networking.Security);
    }

    [Theory]
    [InlineData(null, null, null, null)]
    [InlineData("", null, null, null)]
    [InlineData("   ", null, null, null)]
    [InlineData("2022-12", 2022, 12, 1)]
    public void Deserialize_StartDateMonth_ComputesStartDate(string? startDateMonth, int? year, int? month, int? day)
    {
        JsonObject document = JsonNode.Parse(MinimalDocumentJson)!.AsObject();
        document["SelectionDetails"]!["StartDateMonth"] = startDateMonth;

        FrameSelectionOption option = Deserialize(document.ToJsonString());

        DateOnly? expected = year.HasValue ? new DateOnly(year.Value, month!.Value, day!.Value) : null;
        Assert.Equal(expected, option.SelectionDetails.StartDate);
    }

    [Fact]
    public void Deserialize_FlatTopLevelNestedProperties_AreNotAccepted()
    {
        JsonObject document = JsonNode.Parse(FullDocumentJson)!.AsObject();
        document.Remove("SelectionDetails");
        document.Remove("Networking");
        document["ProgrammingLanguage"] = "TypeScript";
        document["Security"] = "TLS";

        Assert.Throws<JsonException>(() => Deserialize(document.ToJsonString()));
    }

    [Theory]
    [InlineData("Href")]
    [InlineData("Title")]
    [InlineData("InnerText")]
    [InlineData("ExternalHref")]
    [InlineData("ExternalTitle")]
    [InlineData("ImageUrl")]
    [InlineData("ImageAltText")]
    [InlineData("SelectionDetails")]
    [InlineData("Type")]
    [InlineData("Networking")]
    public void Deserialize_MissingRequiredMember_ThrowsJsonException(string propertyName)
    {
        JsonObject document = JsonNode.Parse(FullDocumentJson)!.AsObject();
        document.Remove(propertyName);

        Assert.Throws<JsonException>(() => Deserialize(document.ToJsonString()));
    }

    [Theory]
    [InlineData("Href", "href")]
    [InlineData("Title", "title")]
    [InlineData("InnerText", "innerText")]
    [InlineData("ExternalHref", "externalHref")]
    [InlineData("ExternalTitle", "externalTitle")]
    [InlineData("ImageUrl", "imageUrl")]
    [InlineData("ImageAltText", "imageAltText")]
    [InlineData("SelectionDetails", "selectionDetails")]
    [InlineData("Type", "type")]
    [InlineData("Networking", "networking")]
    public void Deserialize_NullRequiredMember_ThrowsArgumentNullException(string propertyName, string parameterName)
    {
        JsonObject document = JsonNode.Parse(FullDocumentJson)!.AsObject();
        document[propertyName] = null;

        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(
            () => Deserialize(document.ToJsonString()));

        Assert.Equal(parameterName, exception.ParamName);
    }

#if !LOOPBACK
    [Fact]
    public async Task Deserialize_ReferenceHref_FetchesAndParsesHtmlTitle()
    {
        await using var server = new OneShotHttpServer(
            "<html><head><title>Docs &amp; Guide &#8212; &lt;v1&gt;</title></head></html>");
        string url = server.Url("/doc-" + Guid.NewGuid().ToString("N"));

        FrameSelectionOption option = Deserialize(WithReferenceHrefs(url));

        Assert.Equal("Docs &amp; Guide - <v1>", option.DocHrefTitles[url]);
        await server.Completed;
    }

    [Fact]
    public async Task Deserialize_ReferenceHrefWithTitleOverride_UsesManualTitle()
    {
        await using var server = new OneShotHttpServer("<title>Ignored page title</title>");
        string baseUrl = server.Url("/source-" + Guid.NewGuid().ToString("N"));
        string referenceHref = $"{baseUrl}|Code|Widget Components";

        FrameSelectionOption option = Deserialize(WithReferenceHrefs(referenceHref));

        Assert.Equal("Widget Components", option.DocHrefTitles[baseUrl]);
        Assert.False(option.DocHrefTitles.ContainsKey(referenceHref));
        await server.Completed;
    }

    [Fact]
    public async Task Deserialize_ReferenceHrefWithoutTitle_UsesMissingTitle()
    {
        await using var server = new OneShotHttpServer("<html><body>No title element here.</body></html>");
        string url = server.Url("/untitled-" + Guid.NewGuid().ToString("N"));

        FrameSelectionOption option = Deserialize(WithReferenceHrefs(url));

        Assert.Equal("Missing title", option.DocHrefTitles[url]);
        await server.Completed;
    }

    [Fact]
    public async Task Deserialize_ReferenceHrefs_ReusesCachedTitleForSameUrl()
    {
        await using var server = new OneShotHttpServer("<title>Cached title</title>");
        string url = server.Url("/cached-" + Guid.NewGuid().ToString("N"));
        string json = WithReferenceHrefs(url);

        FrameSelectionOption first = Deserialize(json);
        await server.Completed;
        FrameSelectionOption second = Deserialize(json);

        Assert.Equal("Cached title", first.DocHrefTitles[url]);
        Assert.Equal("Cached title", second.DocHrefTitles[url]);
    }

    [Theory]
    [InlineData("|TitleOverride|Manual Title", "Manual Title")]
    [InlineData("|Code|Widget Components", "Widget Components")]
    [InlineData("|Reference|API Docs", "API Docs")]
    [InlineData("|Custom|Third Part Title", "Third Part Title")]
    public async Task Deserialize_ReferenceHrefWithManualTitlePatterns_UsesManualTitle(string suffix, string expectedTitle)
    {
        await using var server = new OneShotHttpServer("<title>Page HTML Title</title>");
        string url = server.Url("/override-" + Guid.NewGuid().ToString("N"));
        string referenceHref = url + suffix;

        FrameSelectionOption option = Deserialize(WithReferenceHrefs(referenceHref));

        Assert.Equal(expectedTitle, option.DocHrefTitles[url]);
        Assert.False(option.DocHrefTitles.ContainsKey(referenceHref));
        await server.Completed;
    }

    [Fact]
    public async Task Deserialize_MixedReferenceHrefs_ResolvesHtmlAndManualTitles()
    {
        await using var server = new OneShotHttpServer("<title>HTML Page Title</title>", requestCount: 2);
        string htmlUrl = server.Url("/html-" + Guid.NewGuid().ToString("N"));
        string manualUrl = server.Url("/manual-" + Guid.NewGuid().ToString("N"));

        FrameSelectionOption option = Deserialize(WithReferenceHrefs(htmlUrl, manualUrl + "|Code|Manual Override"));

        Assert.Equal(2, option.DocHrefTitles.Count);
        Assert.Equal("HTML Page Title", option.DocHrefTitles[htmlUrl]);
        Assert.Equal("Manual Override", option.DocHrefTitles[manualUrl]);
        await server.Completed;
    }

    [Fact]
    public async Task Deserialize_ManualTitleThenPlainUrl_ReusesCachedTitle()
    {
        await using var server = new OneShotHttpServer("<title>Ignored HTML Title</title>");
        string url = server.Url("/cached-override-" + Guid.NewGuid().ToString("N"));

        FrameSelectionOption first = Deserialize(WithReferenceHrefs(url + "|TitleOverride|Cached Manual Title"));
        await server.Completed;
        FrameSelectionOption second = Deserialize(WithReferenceHrefs(url));

        Assert.Equal("Cached Manual Title", first.DocHrefTitles[url]);
        Assert.Equal("Cached Manual Title", second.DocHrefTitles[url]);
    }
#else
    [Fact]
    public void Deserialize_ReferenceHref_LoopbackBuild_SkipsHttpFetch()
    {
        string url = "https://loopback.invalid/doc-" + Guid.NewGuid().ToString("N");

        FrameSelectionOption option = Deserialize(WithReferenceHrefs(url));

        Assert.False(option.DocHrefTitles.ContainsKey(url));
    }
#endif

    [Fact]
    public void Guid_CanBeReassignedAfterDeserialization()
    {
        FrameSelectionOption option = Deserialize(FullDocumentJson);
        Guid databaseGuid = Guid.NewGuid();

        option.Guid = databaseGuid;

        Assert.Equal(databaseGuid, option.Guid);
    }

    [Fact]
    public void SerializeThenDeserialize_PreservesContractAndNestedJsonShape()
    {
        FrameSelectionOption original = Deserialize(FullDocumentJson);

        string json = JsonSerializer.Serialize(original, JsonOptions);
        using JsonDocument document = JsonDocument.Parse(json);
        JsonElement root = document.RootElement;

        Assert.Equal(JsonValueKind.Object, root.GetProperty("Networking").ValueKind);
        Assert.Equal(JsonValueKind.Object, root.GetProperty("SelectionDetails").ValueKind);
        Assert.Equal(JsonValueKind.Object, root.GetProperty("SelectionDetails").GetProperty("Database").ValueKind);
        Assert.Equal(JsonValueKind.Object, root.GetProperty("SelectionDetails").GetProperty("HostingDetails").ValueKind);
        Assert.False(root.TryGetProperty("Security", out _));
        Assert.False(root.TryGetProperty("ProgrammingLanguage", out _));
        Assert.False(root.TryGetProperty("DocHrefTitles", out _));

        FrameSelectionOption roundTripped = Deserialize(json);
        Assert.Equal(original.Href, roundTripped.Href);
        Assert.Equal(original.Title, roundTripped.Title);
        Assert.Equal(original.ExternalHref, roundTripped.ExternalHref);
        Assert.Equal(original.Type, roundTripped.Type);
        Assert.Equal(original.IsSelected, roundTripped.IsSelected);
        Assert.Equal(original.Guid, roundTripped.Guid);
        Assert.Equal(original.SelectionDetails.ProgrammingLanguage, roundTripped.SelectionDetails.ProgrammingLanguage);
        Assert.Equal(original.SelectionDetails.Database!.Engine, roundTripped.SelectionDetails.Database!.Engine);
        Assert.Equal(original.SelectionDetails.HostingDetails!.WebServer, roundTripped.SelectionDetails.HostingDetails!.WebServer);
        Assert.Equal(original.Networking.Security, roundTripped.Networking.Security);
        Assert.Equal(original.Networking.DnsRecordTypes, roundTripped.Networking.DnsRecordTypes);
    }

    [Fact]
    public void Serialize_ExactJsonPropertyContract()
    {
        FrameSelectionOption original = Deserialize(FullDocumentJson);

        string json = JsonSerializer.Serialize(original, JsonOptions);
        using JsonDocument document = JsonDocument.Parse(json);
        JsonElement root = document.RootElement;

        Assert.Equal(
            Sorted(["Href", "Title", "InnerText", "ExternalHref", "ExternalTitle", "ImageUrl", "ImageAltText",
                    "ReferenceHrefs", "SelectionDetails", "IsSelected", "Type", "Networking", "Guid"]),
            Sorted(root.EnumerateObject().Select(property => property.Name)));

        JsonElement selectionDetails = root.GetProperty("SelectionDetails");
        Assert.Equal(
            Sorted(["Details", "Database", "HostingDetails", "ProgrammingLanguage", "Framework", "Deployment",
                    "SecondaryLanguage", "DetailsList", "Descriptions", "StartDateMonth", "StartDate", "Miscellaneous"]),
            Sorted(selectionDetails.EnumerateObject().Select(property => property.Name)));

        Assert.Equal(
            Sorted(["Name", "Engine", "DataAccess", "Migrations", "HasDatabase", "ApproachType", "IsRelationalDb"]),
            Sorted(selectionDetails.GetProperty("Database").EnumerateObject().Select(property => property.Name)));

        Assert.Equal(
            Sorted(["OS", "IsCloud", "WebServer", "CloudProvider", "Containerized"]),
            Sorted(selectionDetails.GetProperty("HostingDetails").EnumerateObject().Select(property => property.Name)));

        Assert.Equal(
            Sorted(["Items", "RequirementsOl"]),
            Sorted(selectionDetails.GetProperty("Miscellaneous").EnumerateObject().Select(property => property.Name)));

        Assert.Equal(
            Sorted(["IsCloud", "Security", "IsProxyBased", "DnsRecordTypes", "IpAccessControlled", "BackendUriEndpoints"]),
            Sorted(root.GetProperty("Networking").EnumerateObject().Select(property => property.Name)));

        static string[] Sorted(IEnumerable<string> names) =>
            names.OrderBy(name => name, StringComparer.Ordinal).ToArray();
    }

    [Fact]
    public void Deserialize_ReferenceHrefsEmptyArray_LeavesReferenceHrefsEmptyAndDocHrefTitlesEmpty()
    {
        FrameSelectionOption option = Deserialize(WithReferenceHrefs());

        Assert.NotNull(option.ReferenceHrefs);
        Assert.Empty(option.ReferenceHrefs);
        Assert.Empty(option.DocHrefTitles);
    }

    [Fact]
    public void Deserialize_ReferenceHrefsNull_KeepsReferenceHrefsNullAndDocHrefTitlesEmpty()
    {
        JsonObject document = JsonNode.Parse(FullDocumentJson)!.AsObject();
        document["ReferenceHrefs"] = null;

        FrameSelectionOption option = Deserialize(document.ToJsonString());

        Assert.Null(option.ReferenceHrefs);
        Assert.Empty(option.DocHrefTitles);
    }

    [Fact]
    public void RoundTrip_WithoutReferenceHrefs_PreservesNullReferenceHrefsAndEmptyDocHrefTitles()
    {
        JsonObject document = JsonNode.Parse(FullDocumentJson)!.AsObject();
        document.Remove("ReferenceHrefs");

        FrameSelectionOption original = Deserialize(document.ToJsonString());
        FrameSelectionOption roundTripped = Deserialize(JsonSerializer.Serialize(original, JsonOptions));

        Assert.Null(original.ReferenceHrefs);
        Assert.Null(roundTripped.ReferenceHrefs);
        Assert.Empty(roundTripped.DocHrefTitles);
    }

    private static FrameSelectionOption Deserialize(string json) =>
            JsonSerializer.Deserialize<FrameSelectionOption>(json, JsonOptions)
         ?? throw new InvalidOperationException("Deserialization returned null.");

    private static string WithReferenceHrefs(params string[] hrefs)
    {
        JsonObject document = JsonNode.Parse(FullDocumentJson)!.AsObject();
        var references = new JsonArray();
        foreach (string href in hrefs) references.Add(href);
        document["ReferenceHrefs"] = references;
        return document.ToJsonString();
    }

    private static JsonNode LowercasePropertyNames(JsonNode node)
    {
        if (node is JsonObject obj)
        {
            var result = new JsonObject();
            foreach (var property in obj)
            {
                result[property.Key.ToLowerInvariant()] = property.Value is null
                    ? null
                    : LowercasePropertyNames(property.Value);
            }
            return result;
        }

        if (node is JsonArray array)
        {
            var result = new JsonArray();
            foreach (JsonNode? item in array)
            {
                result.Add(item is null ? null : LowercasePropertyNames(item));
            }
            return result;
        }

        return node.DeepClone();
    }

    private sealed class OneShotHttpServer : IAsyncDisposable
    {
        private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
        private readonly CancellationTokenSource _cancellation = new();
        private readonly Task _completed;

        public OneShotHttpServer(string responseBody, int requestCount = 1)
        {
            _listener.Start();
            int port = ((IPEndPoint)_listener.LocalEndpoint).Port;
            BaseUrl = $"http://127.0.0.1:{port}";
            _completed = Task.Run(() => ServeAsync(responseBody, requestCount));
        }

        public string BaseUrl { get; }

        public Task Completed => _completed;

        public string Url(string path) => BaseUrl + path;

        private async Task ServeAsync(string responseBody, int requestCount)
        {
            try
            {
                byte[] body = Encoding.UTF8.GetBytes(responseBody);
                byte[] header = Encoding.ASCII.GetBytes(
                    $"HTTP/1.1 200 OK\r\nContent-Type: text/html; charset=utf-8\r\nContent-Length: {body.Length}\r\nConnection: close\r\n\r\n");

                for (int i = 0; i < requestCount; i++)
                {
                    using TcpClient client = await _listener.AcceptTcpClientAsync(_cancellation.Token);
                    await using NetworkStream stream = client.GetStream();
                    using var reader = new StreamReader(stream, Encoding.ASCII, false, 1024, leaveOpen: true);
                    while (await reader.ReadLineAsync(_cancellation.Token) is { Length: > 0 })
                    {
                    }

                    await stream.WriteAsync(header, _cancellation.Token);
                    await stream.WriteAsync(body, _cancellation.Token);
                    await stream.FlushAsync(_cancellation.Token);
                }
            }
            finally
            {
                _listener.Stop();
            }
        }

        public async ValueTask DisposeAsync()
        {
            _cancellation.Cancel();
            _listener.Stop();
            try
            {
                await _completed;
            }
            catch (OperationCanceledException)
            {
            }
            catch (SocketException)
            {
            }
            catch (ObjectDisposedException)
            {
            }
            finally
            {
                _cancellation.Dispose();
            }
        }
    }
}
