using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace OpenSim.Framework.Servers.HttpServer
{
    public sealed class KestrelTestServer : IAsyncDisposable
    {
        private readonly string _url;
        private readonly CancellationTokenSource _cts = new();
        private WebApplication _app;
        private Task _runTask;

        public KestrelTestServer(string url = "http://127.0.0.1:9876")
        {
            _url = url;
        }

        public void Start()
        {
            if (_runTask != null)
                return;

            WebApplicationBuilder builder = WebApplication.CreateSlimBuilder();
            builder.WebHost.UseKestrel();
            builder.WebHost.UseUrls(_url);
            builder.Logging.ClearProviders();

            _app = builder.Build();
            _app.MapGet("/hello", () => Results.Text("hello world from kestrel\n", "text/plain"));

            _runTask = _app.RunAsync();
        }

        public async ValueTask DisposeAsync()
        {
            _cts.Cancel();

            if (_app != null)
            {
                try
                {
                    await _app.StopAsync(CancellationToken.None).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                }
            }

            if (_app != null)
                await _app.DisposeAsync().ConfigureAwait(false);

            _cts.Dispose();
        }
    }
}
