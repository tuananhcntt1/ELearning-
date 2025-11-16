using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Net.Sockets;
using System.Text;
using WebApp.Controllers;
using WebApp.Interfaces;

namespace ELearningUI.UnitTest.Controllers.CourseControllerTests;

public class CoursesController_OnGetDownloadFileTests
{
    private int GetFreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private async Task<(HttpListener listener, string url, byte[] data, string contentType)> StartServerAsync(
        byte[] data,
        string contentType,
        HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        var port = GetFreePort();
        var prefix = $"http://127.0.0.1:{port}/";
        var listener = new HttpListener();
        listener.Prefixes.Add(prefix);
        listener.Start();

        _ = Task.Run(async () =>
        {
            var ctx = await listener.GetContextAsync();
            ctx.Response.StatusCode = (int)statusCode;
            if (statusCode == HttpStatusCode.OK)
            {
                if (contentType != null)
                    ctx.Response.ContentType = contentType;
                await ctx.Response.OutputStream.WriteAsync(data, 0, data.Length);
            }
            ctx.Response.Close();
        });

        var url = prefix + "testfile.dat";
        return (listener, url, data, contentType);
    }

    [Fact]
    public async Task OnGetDownloadFile_ReturnsFileContentResult_WithCorrectContent()
    {
        // Arrange
        var payload = Encoding.UTF8.GetBytes("Hello Unit Test");
        var mime = "text/plain";
        var (listener, url, expectedData, expectedMime) = await StartServerAsync(payload, mime);

        var controller = new CoursesController(
            new Mock<IELearningApiClient>().Object,
            new Mock<IMapper>().Object);

        // Act
        var result = await controller.OnGetDownloadFile(url);

        // Assert
        var fileResult = Assert.IsType<FileContentResult>(result);
        Assert.Equal(expectedData, fileResult.FileContents);
        Assert.Equal(expectedMime, fileResult.ContentType);
        Assert.Equal("testfile.dat", fileResult.FileDownloadName);

        listener.Stop();
    }

    [Fact]
    public async Task OnGetDownloadFile_WhenStatusNotOK_ThrowsHttpRequestException()
    {
        // Arrange
        var (listener, url, _, _) = await StartServerAsync(
            data: Array.Empty<byte>(),
            contentType: "application/octet-stream",
            statusCode: HttpStatusCode.NotFound);

        var controller = new CoursesController(
            new Mock<IELearningApiClient>().Object,
            new Mock<IMapper>().Object);

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(
            () => controller.OnGetDownloadFile(url));

        listener.Stop();
    }

    [Fact]
    public async Task OnGetDownloadFile_WithoutContentTypeHeader_UsesOctetStreamFallback()
    {
        // Arrange: server returns content without a Content-Type header
        var data = Encoding.ASCII.GetBytes("XYZ123");
        var port = GetFreePort();
        var prefix = $"http://127.0.0.1:{port}/";
        var listener = new HttpListener();
        listener.Prefixes.Add(prefix);
        listener.Start();

        _ = Task.Run(async () =>
        {
            var ctx = await listener.GetContextAsync();
            ctx.Response.StatusCode = (int)HttpStatusCode.OK;
            // DO NOT set ContentType header to simulate null ContentType
            await ctx.Response.OutputStream.WriteAsync(data, 0, data.Length);
            ctx.Response.Close();
        });

        var url = prefix + "noctet.bin";
        var controller = new CoursesController(
            new Mock<IELearningApiClient>().Object,
            new Mock<IMapper>().Object);

        // Act
        var result = await controller.OnGetDownloadFile(url);

        // Assert
        var fileResult = Assert.IsType<FileContentResult>(result);
        Assert.Equal(data, fileResult.FileContents);
        Assert.Equal("application/octet-stream", fileResult.ContentType);
        Assert.Equal("noctet.bin", fileResult.FileDownloadName);

        listener.Stop();
    }
}
