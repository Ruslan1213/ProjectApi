using FluentAssertions;
using System.Diagnostics;
using System.Net.Http.Json;

public class E2ETest : IAsyncLifetime
{
    private Process? _userApiProcess;
    private Process? _projectApiProcess;
    private readonly HttpClient _httpClient;

    public E2ETest()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:7135")
        };
    }

    public async Task InitializeAsync()
    {
        _userApiProcess = StartApi("UserSubscribtions/UserSubscribtions.csproj", 7095);
        _projectApiProcess = StartApi("ProjectApi/ProjectApi.csproj", 7135,
             new Dictionary<string, string>
             {
                 { "UserApiSettings__BaseUrl", "http://localhost:7095/" }
             });

        await Task.Delay(15000);
    }

    public async Task DisposeAsync()
    {
        StopProcess(_userApiProcess);
        StopProcess(_projectApiProcess);
        await Task.CompletedTask;
    }

    [Fact]
    public async Task TopIndicators_ReturnsTop3_WhenUsersAreSuper()
    {
        var response = await _httpClient.GetAsync("/project/top-indicators/super");
        response.EnsureSuccessStatusCode();

        var indicators = await response.Content.ReadFromJsonAsync<List<IndicatorResult>>();

        indicators.Should().NotBeNull();
        indicators!.Count.Should().BeLessThanOrEqualTo(3);
    }

    private static Process StartApi(string csprojRelativePath, int port, Dictionary<string, string>? envVars = null)
    {
        var solutionRoot = Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.Parent!;
        var projectPath = Path.Combine(solutionRoot.FullName, csprojRelativePath.Replace("/", "\\"));

        var startInfo = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = $"run --project \"{projectPath}\" --urls=http://localhost:{port}",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        if (envVars != null)
        {
            foreach (var (key, value) in envVars)
            {
                startInfo.Environment[key] = value;
            }
        }

        return Process.Start(startInfo)!;
    }

    private static void StopProcess(Process? process)
    {
        if (process is { HasExited: false })
        {
            process.Kill(entireProcessTree: true);
            process.WaitForExit();
        }
    }

    private class IndicatorResult
    {
        public string Name { get; set; } = default!;
        public int Count { get; set; }
    }
}
