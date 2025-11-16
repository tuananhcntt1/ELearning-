using Microsoft.AspNetCore.Hosting.Server;
using WireMock.Handlers;
using WireMock.Logging;
using WireMock.Server;
using WireMock.Settings;
using Xunit;

namespace ELearningUI.UnitTest.TestUtils
{
    public class WireMockFixture : IAsyncLifetime
    {
        public WireMockServer? Server { get; private set; }

        public Task InitializeAsync()
        {
            var root = Path.Combine(AppContext.BaseDirectory, "Tests"); 

            Server = WireMockServer.Start(new WireMockServerSettings
            {
                Port = 1025,
                //UseSSL = true,
                StartAdminInterface = true,
                ReadStaticMappings = true,
                WatchStaticMappings = true,
                WatchStaticMappingsInSubdirectories = true,
                FileSystemHandler = new LocalFileSystemHandler(root),
                //Logger = new WireMockConsoleLogger()
            });

            return Task.CompletedTask;
        }

        public Task DisposeAsync()
        {
            Server?.ResetScenarios();
            Server?.Stop();
            Server?.Dispose();
            return Task.CompletedTask;
        }
    }
}
