using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using TokenPulse.Models;

namespace TokenPulse.Services;

public sealed class AntigravityUsageService
{
    public async Task<UsageSnapshot> GetUsageAsync(CancellationToken cancellationToken)
    {
        var executable = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "agy", "bin", "agy.exe");
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));
        using var process = new Process
        {
            StartInfo = new ProcessStartInfo(executable, "usage --json")
            {
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                StandardOutputEncoding = Encoding.UTF8,
                CreateNoWindow = true
            }
        };

        try
        {
            if (!process.Start())
            {
                return UsageSnapshot.Unavailable("Gemini Models", "CLI 실행 실패");
            }
            process.StandardInput.Close();
            var output = process.StandardOutput.ReadToEndAsync(timeout.Token);
            await process.WaitForExitAsync(timeout.Token);
            var json = await output;
            if (process.ExitCode != 0)
            {
                return UsageSnapshot.Unavailable("Gemini Models", "CLI 로그인·버전 확인");
            }

            using var document = JsonDocument.Parse(json);
            var groups = document.RootElement.GetProperty("command").GetProperty("data").GetProperty("groups");
            foreach (var group in groups.EnumerateArray())
            {
                if (!string.Equals(group.GetProperty("name").GetString(), "Gemini Models", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                UsageBucket? session = null;
                UsageBucket? weekly = null;
                foreach (var bucket in group.GetProperty("buckets").EnumerateArray())
                {
                    if (!bucket.TryGetProperty("remaining_fraction", out var fraction)
                        || fraction.ValueKind != JsonValueKind.Number || !fraction.TryGetDouble(out var value)
                        || value is < 0 or > 1)
                    {
                        continue;
                    }

                    DateTimeOffset? reset = bucket.TryGetProperty("reset_time", out var time)
                        && time.ValueKind == JsonValueKind.String && time.TryGetDateTimeOffset(out var date) ? date : null;
                    var usage = new UsageBucket(100 - value * 100, reset);
                    switch (bucket.GetProperty("window").GetString())
                    {
                        case "5h":
                            session = usage;
                            break;
                        case "weekly":
                            weekly = usage;
                            break;
                    }
                }

                return new UsageSnapshot("Gemini Models", session, weekly, session is null ? "5시간 한도 정보 없음" : null);
            }

            return UsageSnapshot.Unavailable("Gemini Models", "Gemini 한도 정보 없음");
        }
        catch (OperationCanceledException)
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                }
            }
            catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
            {
            }
            return UsageSnapshot.Unavailable("Gemini Models", "조회 시간 초과");
        }
        catch (Exception ex) when (ex is Win32Exception or IOException)
        {
            return UsageSnapshot.Unavailable("Gemini Models", "CLI 설치·실행 확인");
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return UsageSnapshot.Unavailable("Gemini Models", "CLI 응답 확인 필요");
        }
    }
}
