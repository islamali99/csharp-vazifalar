using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Vazifalar.Tests;

/// <summary>What the server answered.</summary>
internal sealed record Javob(HttpStatusCode Kod, string Tana, HttpResponseMessage Xabar)
{
    /// <summary>The body as text; a JSON string ("matn") loses its quotes.</summary>
    public string Matn => Tana.StartsWith('"') ? JsonSerializer.Deserialize<string>(Tana)! : Tana;

    public JsonElement Json
    {
        get
        {
            try
            {
                return JsonSerializer.Deserialize<JsonElement>(Tana);
            }
            catch(JsonException)
            {
                throw new AssertFailedException($"Javob JSON emas (status kod {(int)Kod}): `{Tana}`");
            }
        }
    }
}

/// <summary>
/// Runs a student's web server as a separate process on a free port and talks to it over HTTP.
/// Disposing stops the process. The working folder is temporary, so files the server creates do not stay.
/// </summary>
internal sealed class ServerRunner : IDisposable
{
    private static readonly TimeSpan StartTimeout = TimeSpan.FromSeconds(30);

    private readonly string project;
    private readonly Process process;
    private readonly StringBuilder output = new();
    private readonly HttpClient http;

    private ServerRunner(string project, string folder, (string Nom, string? Qiymat)[] settings)
    {
        this.project = project;
        var port = FreePort();
        // Hundreds of new connections at once overflow the system's queue and are refused,
        // so parallel requests share a limited number of them.
        http = new HttpClient(new SocketsHttpHandler { MaxConnectionsPerServer = 32, AllowAutoRedirect = false })
        {
            BaseAddress = new Uri($"http://127.0.0.1:{port}"),
            Timeout = TimeSpan.FromSeconds(20),
        };

        var tests = new DirectoryInfo(AppContext.BaseDirectory);
        var source = Path.Combine(TaskRunner.Repo(), "vazifalar", project);
        // The same configuration and framework folders as the tests: bin/Debug/net10.0
        var dll = Path.Combine(source, "bin", tests.Parent!.Name, tests.Name, $"{project}.dll");
        Assert.IsTrue(File.Exists(dll), $"{project}: dastur qurilmagan. Avval `dotnet build` qiling.");

        ProcessStartInfo info = new("dotnet", [dll, "--urls", http.BaseAddress.ToString(), "--contentRoot", source])
        {
            WorkingDirectory = folder,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        info.Environment.Remove("ASPNETCORE_URLS");
        info.Environment.Remove("DOTNET_ENVIRONMENT");
        info.Environment["ASPNETCORE_ENVIRONMENT"] = "Production";
        // Same number format on every computer.
        info.Environment["DOTNET_SYSTEM_GLOBALIZATION_INVARIANT"] = "1";
        foreach(var (nom, qiymat) in settings)
        {
            if(qiymat is null)
            {
                info.Environment.Remove(nom);
            }
            else
            {
                info.Environment[nom] = qiymat;
            }
        }

        process = new Process { StartInfo = info };
        process.OutputDataReceived += (_, e) => Append(e.Data);
        process.ErrorDataReceived += (_, e) => Append(e.Data);
        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
    }

    /// <summary>Everything the server printed so far.</summary>
    public string Ekran
    {
        get
        {
            lock(output)
            {
                return output.ToString();
            }
        }
    }

    /// <summary>A temporary folder for one test; the caller deletes it with <see cref="DeleteFolder"/>.</summary>
    public static string NewFolder() => Directory.CreateTempSubdirectory("vazifa-").FullName;

    public static void DeleteFolder(string folder)
    {
        try
        {
            Directory.Delete(folder, recursive: true);
        }
        catch(IOException)
        {
            // Windows may hold a file for a moment; the system cleans the temp folder itself.
        }
    }

    /// <summary>Starts the server and waits until it answers.</summary>
    public static async Task<ServerRunner> Start(string project, string folder, params (string Nom, string? Qiymat)[] settings)
    {
        ServerRunner server = new(project, folder, settings);
        try
        {
            await server.WaitUntilReady();
            return server;
        }
        catch
        {
            server.Dispose();
            throw;
        }
    }

    /// <summary>Starts a server that must refuse to start, and returns what it printed.</summary>
    public static async Task<string> StartAndFail(string project, string folder, params (string Nom, string? Qiymat)[] settings)
    {
        using ServerRunner server = new(project, folder, settings);
        var clock = Stopwatch.StartNew();
        while(clock.Elapsed < StartTimeout)
        {
            if(server.process.HasExited)
            {
                server.CheckTodo();
                return server.Ekran;
            }

            if(await server.Answers())
            {
                throw new AssertFailedException($"{project}: server to'xtashi kerak edi, lekin ishga tushdi.");
            }

            await Task.Delay(50);
        }

        throw new AssertFailedException($"{project}: server to'xtashi kerak edi, lekin ishlab turibdi.");
    }

    public Task<Javob> Get(string path) => Send(new HttpRequestMessage(HttpMethod.Get, path));

    public Task<Javob> Post(string path, string? json = null)
        => Send(new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = json is null ? null : new StringContent(json, Encoding.UTF8, "application/json"),
        });

    public async Task<Javob> Send(HttpRequestMessage request)
    {
        try
        {
            var response = await http.SendAsync(request);
            return new Javob(response.StatusCode, await response.Content.ReadAsStringAsync(), response);
        }
        catch(Exception e) when(e is HttpRequestException or TaskCanceledException)
        {
            throw new AssertFailedException(
                $"{project}: {request.Method} {request.RequestUri} javobsiz qoldi: {e.Message}\n{Ekran}");
        }
    }

    public void Dispose()
    {
        if(!process.HasExited)
        {
            process.Kill(entireProcessTree: true);
        }

        process.WaitForExit();
        process.Dispose();
        http.Dispose();
    }

    private async Task WaitUntilReady()
    {
        var clock = Stopwatch.StartNew();
        while(clock.Elapsed < StartTimeout)
        {
            if(process.HasExited)
            {
                CheckTodo();
                throw new AssertFailedException(
                    $"{project}: server ishga tushmadi yoki darrov tugadi. Oxirida `app.Run();` bormi?\n{Ekran}");
            }

            if(await Answers())
            {
                return;
            }

            // It listens, but not on our port: the address is written in the code.
            if(Ekran.Contains("Now listening on:") && !Ekran.Contains($"Now listening on: {http.BaseAddress!.ToString().TrimEnd('/')}"))
            {
                break;
            }

            await Task.Delay(50);
        }

        throw new AssertFailedException(
            $"{project}: server {http.BaseAddress} manzilida javob bermadi. `app.Run()` ichiga manzil yozmang.\n{Ekran}");
    }

    private void CheckTodo()
    {
        // Without a timeout it also waits for the redirected output to end.
        process.WaitForExit();
        if(Ekran.Trim() == "TODO")
        {
            Assert.Inconclusive($"{project}: vazifa hali boshlanmagan (TODO).");
        }
    }

    private async Task<bool> Answers()
    {
        try
        {
            using var response = await http.GetAsync("/");
            return true;
        }
        catch(Exception e) when(e is HttpRequestException or TaskCanceledException)
        {
            return false;
        }
    }

    private void Append(string? line)
    {
        lock(output)
        {
            if(line is not null)
            {
                output.AppendLine(line);
            }
        }
    }

    private static int FreePort()
    {
        using TcpListener listener = new(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }
}
