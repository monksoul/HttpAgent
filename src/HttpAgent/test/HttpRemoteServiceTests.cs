// 版权归百小僧及百签科技（广东）有限公司所有。
// 
// 此源代码遵循位于源代码树根目录中的 LICENSE 文件的许可证。

namespace HttpAgent.Tests;

public class HttpRemoteServiceTests
{
    [Fact]
    public void New_Invalid_Parameters()
    {
        var services = new ServiceCollection();
        services.AddHttpClient();
        services.AddHttpClient("test", client =>
        {
            client.BaseAddress = new Uri("http://localhost/test/");
        });

        var isLoggingRegistered = services.Any(u => u.ServiceType == typeof(ILoggerProvider));
        services.TryAddSingleton<IHttpRemoteLogger>(provider =>
            ActivatorUtilities.CreateInstance<HttpRemoteLogger>(provider, isLoggingRegistered));

        var serviceProvider = services.BuildServiceProvider();
        var logger = serviceProvider.GetRequiredService<IHttpRemoteLogger>();
        var httpClientFactory = serviceProvider.GetRequiredService<IHttpClientFactory>();

        var httpContentProcessorFactory = new HttpContentProcessorFactory(serviceProvider, null!);
        var httpContentConverterFactory = new HttpContentConverterFactory(serviceProvider, logger, null!, null!);

        Assert.Throws<ArgumentNullException>(() => new HttpRemoteService(null!, null!, null!, null!, null!, null!));
        Assert.Throws<ArgumentNullException>(() =>
            new HttpRemoteService(serviceProvider, null!, null!, null!, null!, null!));
        Assert.Throws<ArgumentNullException>(() =>
            new HttpRemoteService(serviceProvider, logger, null!, null!, null!, null!));
        Assert.Throws<ArgumentNullException>(() =>
            new HttpRemoteService(serviceProvider, logger, httpClientFactory, null!, null!, null!));
        Assert.Throws<ArgumentNullException>(() =>
            new HttpRemoteService(serviceProvider, logger, httpClientFactory, httpContentProcessorFactory, null!,
                null!));
        Assert.Throws<ArgumentNullException>(() =>
            new HttpRemoteService(serviceProvider, logger, httpClientFactory, httpContentProcessorFactory,
                httpContentConverterFactory, null!));
    }

    [Fact]
    public void New_ReturnOK()
    {
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();

        Assert.NotNull(httpRemoteService);
        Assert.NotNull(httpRemoteService.ServiceProvider);
        Assert.NotNull(httpRemoteService._httpRemoteOptions);
        Assert.NotNull(httpRemoteService._logger);
        Assert.NotNull(httpRemoteService._httpClientFactory);
        Assert.NotNull(httpRemoteService._httpContentProcessorFactory);
        Assert.NotNull(httpRemoteService._httpContentConverterFactory);
        Assert.NotNull(httpRemoteService._requestPipelineDelegate);

        serviceProvider.Dispose();
    }

    [Fact]
    public void CreateHttpClientWithDefaults_Invalid_Parameters()
    {
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();

        Assert.Throws<ArgumentNullException>(() =>
        {
            _ = httpRemoteService.CreateHttpClientWithDefaults(null!);
        });

        var httpRequestBuilder =
            new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost/")).SetHttpClientProvider(() =>
                (null!, null));

        Assert.Throws<ArgumentNullException>(() =>
        {
            _ = httpRemoteService.CreateHttpClientWithDefaults(httpRequestBuilder);
        });

        serviceProvider.Dispose();
    }

    [Fact]
    public void CreateHttpClientWithDefaults_ReturnOK()
    {
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder =
            new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost/"));

        var httpClientPooling = httpRemoteService.CreateHttpClientWithDefaults(httpRequestBuilder);
        var httpClient = httpClientPooling.Instance;

        Assert.NotNull(httpClient);
        Assert.Null(httpClientPooling.Release);
        Assert.Equal(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Safari/537.36 Edg/150.0.0.0",
            httpClient.DefaultRequestHeaders.UserAgent.ToString());

        var httpRequestBuilder2 =
            new HttpRequestBuilder(HttpMethod.Get, new Uri("/api/test", UriKind.RelativeOrAbsolute))
                .SetHttpClientName("test");
        var httpClientPooling2 = httpRemoteService.CreateHttpClientWithDefaults(httpRequestBuilder2);
        var httpClient2 = httpClientPooling2.Instance;
        Assert.NotNull(httpClient2);
        Assert.NotNull(httpClient2.BaseAddress);
        Assert.Equal("http://localhost/test/", httpClient2.BaseAddress.ToString());
        Assert.Null(httpClientPooling2.Release);
        Assert.Equal(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Safari/537.36 Edg/150.0.0.0",
            httpClient2.DefaultRequestHeaders.UserAgent.ToString());

        var httpClient3 = new HttpClient { BaseAddress = new Uri("http://localhost/custom") };
        var httpRequestBuilder3 =
            new HttpRequestBuilder(HttpMethod.Get, new Uri("/api/test", UriKind.RelativeOrAbsolute))
                .SetHttpClientProvider(() => (httpClient3, client =>
                {
                    client.Dispose();
                }));

        var httpClientPooling3 = httpRemoteService.CreateHttpClientWithDefaults(httpRequestBuilder3);
        var httpClient4 = httpClientPooling3.Instance;
        Assert.Equal(httpClient3, httpClient4);
        Assert.Equal(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Safari/537.36 Edg/150.0.0.0",
            httpClient4.DefaultRequestHeaders.UserAgent.ToString());
        Assert.NotNull(httpClientPooling3.Release);
        httpClientPooling3.Release(httpClient3);

        serviceProvider.Dispose();
    }

    [Fact]
    public void CreateHttpClientPooling_Invalid_Parameters()
    {
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();

        Assert.Throws<ArgumentNullException>(() =>
        {
            _ = httpRemoteService.CreateHttpClientPooling(null!);
        });

        var httpRequestBuilder =
            new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost/")).SetHttpClientProvider(() =>
                (null!, null));

        Assert.Throws<ArgumentNullException>(() =>
        {
            _ = httpRemoteService.CreateHttpClientPooling(httpRequestBuilder);
        });

        serviceProvider.Dispose();
    }

    [Fact]
    public void CreateHttpClientPooling_ReturnOK()
    {
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder =
            new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost/"));

        var httpClientPooling = httpRemoteService.CreateHttpClientPooling(httpRequestBuilder);
        var httpClient = httpClientPooling.Instance;

        Assert.NotNull(httpClient);
        Assert.Null(httpClientPooling.Release);
        Assert.Equal(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Safari/537.36 Edg/150.0.0.0",
            httpClient.DefaultRequestHeaders.UserAgent.ToString());

        var httpRequestBuilder2 =
            new HttpRequestBuilder(HttpMethod.Get, new Uri("/api/test", UriKind.RelativeOrAbsolute))
                .SetHttpClientName("test");
        var httpClientPooling2 = httpRemoteService.CreateHttpClientPooling(httpRequestBuilder2);
        var httpClient2 = httpClientPooling2.Instance;
        Assert.NotNull(httpClient2);
        Assert.NotNull(httpClient2.BaseAddress);
        Assert.Equal("http://localhost/test/", httpClient2.BaseAddress.ToString());
        Assert.Null(httpClientPooling2.Release);
        Assert.Equal(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Safari/537.36 Edg/150.0.0.0",
            httpClient2.DefaultRequestHeaders.UserAgent.ToString());

        var httpClient3 = new HttpClient { BaseAddress = new Uri("http://localhost/custom") };
        var httpRequestBuilder3 =
            new HttpRequestBuilder(HttpMethod.Get, new Uri("/api/test", UriKind.RelativeOrAbsolute))
                .SetHttpClientProvider(() => (httpClient3, client =>
                {
                    client.Dispose();
                }));

        var httpClientPooling3 = httpRemoteService.CreateHttpClientPooling(httpRequestBuilder3);
        var httpClient4 = httpClientPooling3.Instance;
        Assert.Equal(httpClient3, httpClient4);
        Assert.Equal(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Safari/537.36 Edg/150.0.0.0",
            httpClient4.DefaultRequestHeaders.UserAgent.ToString());
        Assert.NotNull(httpClientPooling3.Release);
        httpClientPooling3.Release(httpClient3);

        serviceProvider.Dispose();
    }

    [Fact]
    public void AddDefaultUserAgentHeader_ReturnOK()
    {
        var httpRequestBuilder = HttpRequestBuilder.Get("https://furion.net");
        var httpClient = new HttpClient();
        HttpRemoteService.AddDefaultUserAgentHeader(httpClient, httpRequestBuilder);

        Assert.Equal(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Safari/537.36 Edg/150.0.0.0",
            httpClient.DefaultRequestHeaders.UserAgent.ToString());

        var httpClient2 = new HttpClient();
        httpClient2.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "furion");
        HttpRemoteService.AddDefaultUserAgentHeader(httpClient2, httpRequestBuilder);
        Assert.Equal("furion", httpClient2.DefaultRequestHeaders.UserAgent.ToString());

        var httpRequestBuilder2 = HttpRequestBuilder.Get("https://furion.net").RemoveHeaders("user-agent");
        var httpClient3 = new HttpClient();
        HttpRemoteService.AddDefaultUserAgentHeader(httpClient3, httpRequestBuilder2);
        Assert.Empty(httpClient3.DefaultRequestHeaders.UserAgent);

        var httpRequestBuilder3 = HttpRequestBuilder.Get("https://furion.net").WithHeader("user-agent", "furion");
        var httpClient4 = new HttpClient();
        HttpRemoteService.AddDefaultUserAgentHeader(httpClient4, httpRequestBuilder3);
        Assert.Empty(httpClient4.DefaultRequestHeaders.UserAgent);
    }

    [Fact]
    public async Task SendCoreAsync_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(50);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test"));
        var (httpResponseMessage, requestDuration) = await httpRemoteService.SendCoreAsync(httpRequestBuilder,
            HttpCompletionOption.ResponseContentRead, (httpClient, httpRequestMessage, option, token) =>
                httpClient.SendAsync(httpRequestMessage, option, token), null, TestContext.Current.CancellationToken);

        Assert.NotNull(httpResponseMessage);
        Assert.True(requestDuration > 0);
        Assert.True(httpResponseMessage.IsSuccessStatusCode);
        Assert.Equal(200, (int)httpResponseMessage.StatusCode);
        Assert.Equal("Hello World!",
            await httpResponseMessage.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        var (httpResponseMessage2, requestDuration2) = await httpRemoteService.SendCoreAsync(httpRequestBuilder,
            HttpCompletionOption.ResponseContentRead, null, (httpClient, httpRequestMessage, option, token) =>
                httpClient.Send(httpRequestMessage, option, token), TestContext.Current.CancellationToken);

        Assert.NotNull(httpResponseMessage2);
        Assert.True(requestDuration2 > 0);
        Assert.True(httpResponseMessage2.IsSuccessStatusCode);
        Assert.Equal(200, (int)httpResponseMessage2.StatusCode);
        Assert.Equal("Hello World!",
            await httpResponseMessage2.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_HttpError_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", () =>
        {
            throw new Exception("Test exception");
#pragma warning disable CS0162 // 检测到不可到达的代码
            return "Hello World!";
#pragma warning restore CS0162 // 检测到不可到达的代码
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test"));
        var (httpResponseMessage, requestDuration) = await httpRemoteService.SendCoreAsync(httpRequestBuilder,
            HttpCompletionOption.ResponseContentRead, (httpClient, httpRequestMessage, option, token) =>
                httpClient.SendAsync(httpRequestMessage, option, token), null, TestContext.Current.CancellationToken);

        Assert.NotNull(httpResponseMessage);
        Assert.True(requestDuration > 0);
        Assert.False(httpResponseMessage.IsSuccessStatusCode);
        Assert.Equal(500, (int)httpResponseMessage.StatusCode);
        Assert.StartsWith("System.Exception: Test exception",
            await httpResponseMessage.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_EnsureSuccessStatusCode_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", () =>
        {
            throw new Exception("Test exception");
#pragma warning disable CS0162 // 检测到不可到达的代码
            return "Hello World!";
#pragma warning restore CS0162 // 检测到不可到达的代码
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test"))
            .EnsureSuccessStatusCode();

        await Assert.ThrowsAsync<HttpRequestException>(async () =>
        {
            _ = await httpRemoteService.SendCoreAsync(httpRequestBuilder, HttpCompletionOption.ResponseContentRead,
                (httpClient, httpRequestMessage, option, token) =>
                    httpClient.SendAsync(httpRequestMessage, option, token), null,
                TestContext.Current.CancellationToken);
        });

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_Filter_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", () =>
        {
            throw new Exception("Test exception");
#pragma warning disable CS0162 // 检测到不可到达的代码
            return "Hello World!";
#pragma warning restore CS0162 // 检测到不可到达的代码
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var i = 0;
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test"))
            .SetOnPreSendRequest(_ =>
            {
                i += 1;
            })
            .SetOnPostReceiveResponse((_, _) =>
            {
                i += 1;
                return Task.CompletedTask;
            });

        _ = await httpRemoteService.SendCoreAsync(httpRequestBuilder, HttpCompletionOption.ResponseContentRead,
            (httpClient, httpRequestMessage, option, token) =>
                httpClient.SendAsync(httpRequestMessage, option, token), null, TestContext.Current.CancellationToken);

        Assert.Equal(2, i);

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_FilterException_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", () =>
        {
            throw new Exception("Test exception");
#pragma warning disable CS0162 // 检测到不可到达的代码
            return "Hello World!";
#pragma warning restore CS0162 // 检测到不可到达的代码
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var i = 0;
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test"))
            .SetOnPreSendRequest(_ =>
            {
                i += 1;
            })
            .SetOnRequestFailed((_, _) =>
            {
                i += 1;
            })
            .SetOnPostReceiveResponse((_, _) =>
            {
                i += 1;
                return Task.CompletedTask;
            }).EnsureSuccessStatusCode();

        try
        {
            _ = await httpRemoteService.SendCoreAsync(httpRequestBuilder, HttpCompletionOption.ResponseContentRead,
                (httpClient, httpRequestMessage, option, token) =>
                    httpClient.SendAsync(httpRequestMessage, option, token), null,
                TestContext.Current.CancellationToken);
        }
        catch
        {
            // ...
        }

        Assert.Equal(3, i);

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_EventHandler_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", () =>
        {
            throw new Exception("Test exception");
#pragma warning disable CS0162 // 检测到不可到达的代码
            return "Hello World!";
#pragma warning restore CS0162 // 检测到不可到达的代码
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var i = 0;
        var customRequestEventHandler = new CustomRequestEventHandler();
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService(customRequestEventHandler);
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test"))
            .SetOnPreSendRequest(_ =>
            {
                i += 1;
            })
            .SetOnRequestFailed((_, _) =>
            {
                i += 1;
            })
            .SetOnPostReceiveResponse((_, _) =>
            {
                i += 1;
                return Task.CompletedTask;
            }).SetEventHandler<CustomRequestEventHandler>().EnsureSuccessStatusCode();

        try
        {
            _ = await httpRemoteService.SendCoreAsync(httpRequestBuilder, HttpCompletionOption.ResponseContentRead,
                (httpClient, httpRequestMessage, option, token) =>
                    httpClient.SendAsync(httpRequestMessage, option, token), null,
                TestContext.Current.CancellationToken);
        }
        catch
        {
            // ...
        }

        Assert.Equal(3, i);
        Assert.Equal(3, customRequestEventHandler.counter);

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_HttpClientRelease_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", () =>
        {
            throw new Exception("Test exception");
#pragma warning disable CS0162 // 检测到不可到达的代码
            return "Hello World!";
#pragma warning restore CS0162 // 检测到不可到达的代码
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var i = 0;
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test"))
            .SetHttpClientProvider(() => (new HttpClient(), client =>
            {
                i += 1;
                client.Dispose();
            }));

        _ = await httpRemoteService.SendCoreAsync(httpRequestBuilder, HttpCompletionOption.ResponseContentRead,
            (httpClient, httpRequestMessage, option, token) =>
                httpClient.SendAsync(httpRequestMessage, option, token), null, TestContext.Current.CancellationToken);

        Assert.Equal(1, i);

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_HttpClientRelease_HttpClientPoolingEnabled_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", () =>
        {
            throw new Exception("Test exception");
#pragma warning disable CS0162 // 检测到不可到达的代码
            return "Hello World!";
#pragma warning restore CS0162 // 检测到不可到达的代码
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var i = 0;
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test"))
            .SetHttpClientProvider(() => (new HttpClient(), client =>
            {
                i += 1;
                client.Dispose();
            })).UseHttpClientPool();

        _ = await httpRemoteService.SendCoreAsync(httpRequestBuilder, HttpCompletionOption.ResponseContentRead,
            (httpClient, httpRequestMessage, option, token) =>
                httpClient.SendAsync(httpRequestMessage, option, token), null, TestContext.Current.CancellationToken);

        Assert.Equal(0, i);

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_Timeout_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(500);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var callTimeoutActionTimes = 0;
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder =
            new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test")).SetTimeout(200,
                () => callTimeoutActionTimes++);

        var exception = await Assert.ThrowsAsync<TaskCanceledException>(async () =>
        {
            _ = await httpRemoteService.SendCoreAsync(httpRequestBuilder, HttpCompletionOption.ResponseContentRead,
                (httpClient, httpRequestMessage, option, token) =>
                    httpClient.SendAsync(httpRequestMessage, option, token), null,
                TestContext.Current.CancellationToken);
        });
        Assert.Equal(1, callTimeoutActionTimes);
        Assert.Equal(
            "The request was canceled due to the configured HttpRequestBuilder.Timeout of 0.2 seconds elapsing.",
            exception.Message);
        Assert.True(exception.InnerException is TimeoutException);
        Assert.Equal("The operation was canceled.", exception.InnerException.Message);

        // 超时为 0
        var callTimeoutActionTimes2 = 0;
        var httpRequestBuilder2 =
            new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test")).SetTimeout(0,
                () => callTimeoutActionTimes2++);

        var exception2 = await Assert.ThrowsAsync<TaskCanceledException>(async () =>
        {
            _ = await httpRemoteService.SendCoreAsync(httpRequestBuilder2, HttpCompletionOption.ResponseContentRead,
                (httpClient, httpRequestMessage, option, token) =>
                    httpClient.SendAsync(httpRequestMessage, option, token), null,
                TestContext.Current.CancellationToken);
        });
        Assert.Equal(1, callTimeoutActionTimes2);
        Assert.Equal(
            "The request was canceled due to the configured HttpRequestBuilder.Timeout of 0 seconds elapsing.",
            exception2.Message);
        Assert.True(exception2.InnerException is TimeoutException);
        Assert.Equal("The operation was canceled.", exception2.InnerException.Message);

        var callTimeoutActionTimes3 = 0;
        var httpRequestBuilder3 =
            new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test")).SetTimeout(600,
                () => callTimeoutActionTimes3++);
        _ = await httpRemoteService.SendCoreAsync(httpRequestBuilder3, HttpCompletionOption.ResponseContentRead,
            (httpClient, httpRequestMessage, option, token) =>
                httpClient.SendAsync(httpRequestMessage, option, token), null, TestContext.Current.CancellationToken);
        Assert.Equal(0, callTimeoutActionTimes3);

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_UnknownServer_ReturnOK()
    {
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder =
            new HttpRequestBuilder(HttpMethod.Get, new Uri("https://test-unknown-server.com/test"));

        await Assert.ThrowsAsync<HttpRequestException>(async () =>
        {
            var (httpResponseMessage, _) = await httpRemoteService.SendCoreAsync(httpRequestBuilder,
                HttpCompletionOption.ResponseContentRead, (httpClient, httpRequestMessage, option, token) =>
                    httpClient.SendAsync(httpRequestMessage, option, token), null,
                TestContext.Current.CancellationToken);
            Assert.Null(httpResponseMessage);
        });

        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_UnknownServer_EnsureSuccessStatusCode_ReturnOK()
    {
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder =
            new HttpRequestBuilder(HttpMethod.Get, new Uri("https://test-unknown-server.com/test"))
                .EnsureSuccessStatusCode();

        await Assert.ThrowsAsync<HttpRequestException>(async () =>
        {
            var (httpResponseMessage, _) = await httpRemoteService.SendCoreAsync(httpRequestBuilder,
                HttpCompletionOption.ResponseContentRead, (httpClient, httpRequestMessage, option, token) =>
                    httpClient.SendAsync(httpRequestMessage, option, token), null,
                TestContext.Current.CancellationToken);
            Assert.Null(httpResponseMessage);
        });

        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_WithCancellationToken_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(500);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.CancelAfter(200);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder =
            new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test"));

        await Assert.ThrowsAsync<TaskCanceledException>(async () =>
        {
            _ = await httpRemoteService.SendCoreAsync(httpRequestBuilder,
                HttpCompletionOption.ResponseContentRead, (httpClient, httpRequestMessage, option, token) =>
                    httpClient.SendAsync(httpRequestMessage, option, token), null, cancellationTokenSource.Token);
        });

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_HandleDisposables_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapPost("/test", async (IFormFile file) =>
        {
            await Task.Delay(50);
            return file.FileName;
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var filePath = Path.Combine(AppContext.BaseDirectory, "test.txt");
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();

        var httpRequestBuilder =
            new HttpRequestBuilder(HttpMethod.Post, new Uri($"http://localhost:{port}/test"))
                .SetMultipartContent(mBuilder =>
                {
                    mBuilder.AddFileAsStream(filePath);
                });

        _ = await httpRemoteService.SendCoreAsync(httpRequestBuilder, HttpCompletionOption.ResponseContentRead,
            (httpClient, httpRequestMessage, option, token) =>
                httpClient.SendAsync(httpRequestMessage, option, token), null, TestContext.Current.CancellationToken);

        Assert.NotNull(httpRequestBuilder.Disposables);
        Assert.Empty(httpRequestBuilder.Disposables);

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_MessagePack_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();
        app.Use(async (ctx, next) =>
        {
            ctx.Request.EnableBuffering();
            ctx.Request.Body.Position = 0;

            await next.Invoke();
        });

        app.MapPost("/test", async context =>
        {
            // 获取请求内容中的内容
            context.Request.Body.Position = 0;

            using var memoryStream = new MemoryStream();

            await context.Request.Body.CopyToAsync(memoryStream);
            var bytes = memoryStream.ToArray();

            // 反序列化为 MyClass 对象
            var obj = MessagePackSerializer.Deserialize<MessagePackModel1>(bytes);

            await context.Response.WriteAsync($"{obj.Id} {obj.Name}");
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();

        var httpRequestBuilder =
            new HttpRequestBuilder(HttpMethod.Post, new Uri($"http://localhost:{port}/test")).SetContent(
                    new MessagePackModel1 { Id = 1, Name = "Furion" }, "application/msgpack")
                .AddHttpContentProcessors(() => [new MessagePackContentProcessor()]).EnsureSuccessStatusCode();

        var result = await httpRemoteService.SendCoreAsync(httpRequestBuilder, HttpCompletionOption.ResponseContentRead,
            (httpClient, httpRequestMessage, option, token) =>
                httpClient.SendAsync(httpRequestMessage, option, token), null, TestContext.Current.CancellationToken);

        var str = await result.ResponseMessage!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Equal("1 Furion", str);

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_WithStatusCodeHandlers_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(50);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();

        var i = 0;
        var httpRequestBuilder =
            new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test")).WithStatusCodeHandler(200,
                (_, _) =>
                {
                    i++;
                    return Task.CompletedTask;
                });

        _ = await httpRemoteService.SendCoreAsync(httpRequestBuilder, HttpCompletionOption.ResponseContentRead,
            (httpClient, httpRequestMessage, option, token) =>
                httpClient.SendAsync(httpRequestMessage, option, token), null, TestContext.Current.CancellationToken);

        Assert.Equal(1, i);

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_WithStatusCodeHandlers2_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(50);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();

        var i = 0;
        var httpRequestBuilder =
            new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test")).WithStatusCodeHandler(200,
                (_, _) =>
                {
                    i++;
                    return Task.CompletedTask;
                });

        _ = await httpRemoteService.SendCoreAsync(httpRequestBuilder, HttpCompletionOption.ResponseContentRead, null,
            (httpClient, httpRequestMessage, option, token) =>
                httpClient.Send(httpRequestMessage, option, token), TestContext.Current.CancellationToken);

        Assert.Equal(1, i);

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_WithRedirect_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", () => Results.Redirect("/redirect"));

        app.MapGet("/redirect", async () =>
        {
            await Task.Delay(50);
            return "Redirect!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService(allowAutoRedirect: false);
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test"));
        var (httpResponseMessage, requestDuration) = await httpRemoteService.SendCoreAsync(httpRequestBuilder,
            HttpCompletionOption.ResponseContentRead, (httpClient, httpRequestMessage, option, token) =>
                httpClient.SendAsync(httpRequestMessage, option, token), null, TestContext.Current.CancellationToken);

        Assert.NotNull(httpResponseMessage);
        Assert.True(requestDuration > 0);
        Assert.True(httpResponseMessage.IsSuccessStatusCode);
        Assert.Equal(200, (int)httpResponseMessage.StatusCode);
        Assert.Equal("Redirect!",
            await httpResponseMessage.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        var (httpResponseMessage2, requestDuration2) = await httpRemoteService.SendCoreAsync(httpRequestBuilder,
            HttpCompletionOption.ResponseContentRead, null, (httpClient, httpRequestMessage, option, token) =>
                httpClient.Send(httpRequestMessage, option, token), TestContext.Current.CancellationToken);

        Assert.NotNull(httpResponseMessage2);
        Assert.True(requestDuration2 > 0);
        Assert.True(httpResponseMessage2.IsSuccessStatusCode);
        Assert.Equal(200, (int)httpResponseMessage2.StatusCode);
        Assert.Equal("Redirect!",
            await httpResponseMessage2.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_WithNoRedirect_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", () => Results.Redirect("/redirect"));

        app.MapGet("/redirect", async () =>
        {
            await Task.Delay(50);
            return "Redirect!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) =
            Helpers.CreateHttpRemoteService(allowAutoRedirect: false, frameworkAllowAutoRedirect: false);
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test"));
        var (httpResponseMessage, _) = await httpRemoteService.SendCoreAsync(httpRequestBuilder,
            HttpCompletionOption.ResponseContentRead, (httpClient, httpRequestMessage, option, token) =>
                httpClient.SendAsync(httpRequestMessage, option, token), null, TestContext.Current.CancellationToken);

        Assert.NotNull(httpResponseMessage);
        Assert.False(httpResponseMessage.IsSuccessStatusCode);
        Assert.Equal(302, (int)httpResponseMessage.StatusCode);

        var (httpResponseMessage2, _) = await httpRemoteService.SendCoreAsync(httpRequestBuilder,
            HttpCompletionOption.ResponseContentRead, null, (httpClient, httpRequestMessage, option, token) =>
                httpClient.Send(httpRequestMessage, option, token), TestContext.Current.CancellationToken);

        Assert.NotNull(httpResponseMessage2);
        Assert.False(httpResponseMessage2.IsSuccessStatusCode);
        Assert.Equal(302, (int)httpResponseMessage2.StatusCode);

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_UnknownServer_WithSuppressExceptions_ReturnOK()
    {
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder =
            new HttpRequestBuilder(HttpMethod.Get, new Uri("https://test-unknown-server.com/test"));

        await Assert.ThrowsAsync<HttpRequestException>(async () =>
        {
            var (httpResponseMessage, _) = await httpRemoteService.SendCoreAsync(httpRequestBuilder,
                HttpCompletionOption.ResponseContentRead, (httpClient, httpRequestMessage, option, token) =>
                    httpClient.SendAsync(httpRequestMessage, option, token), null,
                TestContext.Current.CancellationToken);
            Assert.Null(httpResponseMessage);
        });

        httpRequestBuilder.SuppressExceptions();
        var (httpResponseMessage2, _) = await httpRemoteService.SendCoreAsync(httpRequestBuilder,
            HttpCompletionOption.ResponseContentRead, (httpClient, httpRequestMessage, option, token) =>
                httpClient.SendAsync(httpRequestMessage, option, token), null, TestContext.Current.CancellationToken);
        Assert.Null(httpResponseMessage2);

        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_EnsureSuccessStatusCode_WithSuppressExceptions_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", () =>
        {
            throw new Exception("Test exception");
#pragma warning disable CS0162 // 检测到不可到达的代码
            return "Hello World!";
#pragma warning restore CS0162 // 检测到不可到达的代码
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test"))
            .EnsureSuccessStatusCode();

        await Assert.ThrowsAsync<HttpRequestException>(async () =>
        {
            _ = await httpRemoteService.SendCoreAsync(httpRequestBuilder, HttpCompletionOption.ResponseContentRead,
                (httpClient, httpRequestMessage, option, token) =>
                    httpClient.SendAsync(httpRequestMessage, option, token), null,
                TestContext.Current.CancellationToken);
        });

        httpRequestBuilder.SuppressExceptions();
        var (httpResponseMessage, _) = await httpRemoteService.SendCoreAsync(httpRequestBuilder,
            HttpCompletionOption.ResponseContentRead, (httpClient, httpRequestMessage, option, token) =>
                httpClient.SendAsync(httpRequestMessage, option, token), null, TestContext.Current.CancellationToken);
        Assert.NotNull(httpResponseMessage); // 可能为 null

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendAsString_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(50);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();

        // ReSharper disable once MethodHasAsyncOverload
        var str = httpRemoteService.SendAsString(HttpRequestBuilder.Get($"http://localhost:{port}/test"),
            TestContext.Current.CancellationToken);

        // ReSharper disable once MethodHasAsyncOverload
        var str2 = httpRemoteService.SendAsString(HttpRequestBuilder.Get($"http://localhost:{port}/test"),
            HttpCompletionOption.ResponseContentRead, TestContext.Current.CancellationToken);

        Assert.Equal("Hello World!", str);
        Assert.Equal("Hello World!", str2);

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendAsStream_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(50);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();

        // ReSharper disable once MethodHasAsyncOverload
        await using var stream =
            httpRemoteService.SendAsStream(HttpRequestBuilder.Get($"http://localhost:{port}/test"),
                TestContext.Current.CancellationToken);
        using var streamReader = new StreamReader(stream!);

        // ReSharper disable once MethodHasAsyncOverload
        await using var stream2 = httpRemoteService.SendAsStream(
            HttpRequestBuilder.Get($"http://localhost:{port}/test"), HttpCompletionOption.ResponseContentRead,
            TestContext.Current.CancellationToken);
        using var streamReader2 = new StreamReader(stream2!);

        Assert.Equal("Hello World!", await streamReader.ReadToEndAsync(TestContext.Current.CancellationToken));
        Assert.Equal("Hello World!", await streamReader2.ReadToEndAsync(TestContext.Current.CancellationToken));

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendAsByteArray_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(50);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();

        // ReSharper disable once MethodHasAsyncOverload
        var bytes = httpRemoteService.SendAsByteArray(HttpRequestBuilder.Get($"http://localhost:{port}/test"),
            TestContext.Current.CancellationToken);

        // ReSharper disable once MethodHasAsyncOverload
        var bytes2 = httpRemoteService.SendAsByteArray(HttpRequestBuilder.Get($"http://localhost:{port}/test"),
            HttpCompletionOption.ResponseContentRead, TestContext.Current.CancellationToken);

        Assert.Equal("Hello World!", Encoding.UTF8.GetString(bytes!));
        Assert.Equal("Hello World!", Encoding.UTF8.GetString(bytes2!));

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendAsStringAsync_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(50);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();

        var str = await httpRemoteService.SendAsStringAsync(HttpRequestBuilder.Get($"http://localhost:{port}/test"),
            TestContext.Current.CancellationToken);
        var str2 = await httpRemoteService.SendAsStringAsync(HttpRequestBuilder.Get($"http://localhost:{port}/test"),
            HttpCompletionOption.ResponseContentRead, TestContext.Current.CancellationToken);

        Assert.Equal("Hello World!", str);
        Assert.Equal("Hello World!", str2);

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendAsStreamAsync_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(50);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();

        await using var stream =
            await httpRemoteService.SendAsStreamAsync(HttpRequestBuilder.Get($"http://localhost:{port}/test"),
                TestContext.Current.CancellationToken);
        using var streamReader = new StreamReader(stream!);

        await using var stream2 = await httpRemoteService.SendAsStreamAsync(
            HttpRequestBuilder.Get($"http://localhost:{port}/test"), HttpCompletionOption.ResponseContentRead,
            TestContext.Current.CancellationToken);
        using var streamReader2 = new StreamReader(stream2!);

        Assert.Equal("Hello World!", await streamReader.ReadToEndAsync(TestContext.Current.CancellationToken));
        Assert.Equal("Hello World!", await streamReader2.ReadToEndAsync(TestContext.Current.CancellationToken));

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendAsByteArrayAsync_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(50);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();

        var bytes = await httpRemoteService.SendAsByteArrayAsync(
            HttpRequestBuilder.Get($"http://localhost:{port}/test"), TestContext.Current.CancellationToken);
        var bytes2 = await httpRemoteService.SendAsByteArrayAsync(
            HttpRequestBuilder.Get($"http://localhost:{port}/test"), HttpCompletionOption.ResponseContentRead,
            TestContext.Current.CancellationToken);

        Assert.Equal("Hello World!", Encoding.UTF8.GetString(bytes!));
        Assert.Equal("Hello World!", Encoding.UTF8.GetString(bytes2!));

        await app.StopAsync(TestContext.Current.CancellationToken);
        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_WithFallbackBaseAddress_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpRemote().ConfigureOptions(options =>
        {
            options.FallbackBaseAddress = new Uri($"http://localhost:{port}");
        });
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(50);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("/test", UriKind.RelativeOrAbsolute));
        var httpResponseMessage =
            await httpRemoteService.SendAsync(httpRequestBuilder, TestContext.Current.CancellationToken);

        Assert.NotNull(httpResponseMessage);
        Assert.True(httpResponseMessage.IsSuccessStatusCode);
        Assert.Equal(200, (int)httpResponseMessage.StatusCode);
        Assert.Equal("Hello World!",
            await httpResponseMessage.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendCoreAsync_WithProfilerAction_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpRemote().ConfigureOptions(options =>
        {
            options.FallbackBaseAddress = new Uri($"http://localhost:{port}");
        });
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(50);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        string? profilerData = null;
        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get,
            new Uri($"http://localhost:{port}/test", UriKind.RelativeOrAbsolute)).Profiler(analyzer =>
        {
            profilerData = analyzer.Data;
        });
        var httpResponseMessage =
            await httpRemoteService.SendAsync(httpRequestBuilder, TestContext.Current.CancellationToken);

        Assert.NotNull(httpResponseMessage);
        Assert.True(httpResponseMessage.IsSuccessStatusCode);
        Assert.Equal(200, (int)httpResponseMessage.StatusCode);
        Assert.Equal("Hello World!",
            await httpResponseMessage.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.NotNull(profilerData);

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendAsync_WithNoISO8601TimeClass_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpRemote();

        await using var app = builder.Build();

        app.MapGet("/test", async httpContext =>
        {
            await Task.Delay(50);
            httpContext.Response.ContentType = "application/json";
            await httpContext.Response.WriteAsync("""
                                                  {
                                                      "id": 1,
                                                      "name": "furion",
                                                      "time": "2025-03-13 14:20:30"
                                                  }
                                                  """);
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();

        var result = await httpRemoteService.SendAsync<NoISO8601TimeClass>(
            HttpRequestBuilder.Get($"http://localhost:{port}/test"), TestContext.Current.CancellationToken);

        Assert.NotNull(result?.Result);
        Assert.Equal("2025-03-13T14:20:30", result.Result.Time.ToString("s"));

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendAsync_WithStringClass_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpRemote();

        await using var app = builder.Build();

        app.MapGet("/test", async httpContext =>
        {
            await Task.Delay(50);
            httpContext.Response.ContentType = "application/json";
            await httpContext.Response.WriteAsync("""
                                                  {
                                                    "String1": 601139524199,
                                                    "String2": true,
                                                    "String3": false
                                                  }
                                                  """);
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();

        var result = await httpRemoteService.SendAsync<StringClassTest>(
            HttpRequestBuilder.Get($"http://localhost:{port}/test"), TestContext.Current.CancellationToken);

        Assert.NotNull(result?.Result);
        Assert.Equal("601139524199", result.Result.String1);
        Assert.Equal("True", result.Result.String2);
        Assert.Equal("False", result.Result.String3);

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendAsync_WithUnixEpoch_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpRemote();

        await using var app = builder.Build();

        app.MapGet("/test", async httpContext =>
        {
            await Task.Delay(50);
            httpContext.Response.ContentType = "application/json";
            await httpContext.Response.WriteAsync(
                """{"DateTime":"/Date(1590863400000)/","DateTimeOffset":"/Date(1590863400000-0700)/"}""");
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();

        var result = await httpRemoteService.SendAsync<UnixEpochDateClass>(
            HttpRequestBuilder.Get($"http://localhost:{port}/test"), TestContext.Current.CancellationToken);

        Assert.NotNull(result?.Result);
        Assert.Equal("2020-05-30T18:30:00.0000000", result.Result.DateTime.ToString("O", CultureInfo.CurrentCulture));
        Assert.Equal("2020-05-30T11:30:00.0000000-07:00",
            result.Result.DateTimeOffset.ToString("O", CultureInfo.CurrentCulture));

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendAsync_WithScientificNotation_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpRemote();

        await using var app = builder.Build();

        app.MapGet("/test", async httpContext =>
        {
            await Task.Delay(50);
            httpContext.Response.ContentType = "application/json";
            await httpContext.Response.WriteAsync("""{"Timestamp":1.7828352E12}""");
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();

        var result = await httpRemoteService.SendAsync<ScientificNotationClass>(
            HttpRequestBuilder.Get($"http://localhost:{port}/test"), TestContext.Current.CancellationToken);

        Assert.NotNull(result?.Result);
        Assert.Equal(1782835200000L, result.Result.Timestamp);

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendAsync_WithEnumConverter_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpRemote();

        await using var app = builder.Build();

        app.MapGet("/enum-number", async httpContext =>
        {
            httpContext.Response.ContentType = "application/json";
            await httpContext.Response.WriteAsync("""{"Day":1}""");
        });

        app.MapGet("/enum-string-number", async httpContext =>
        {
            httpContext.Response.ContentType = "application/json";
            await httpContext.Response.WriteAsync("""{"Day":"1"}""");
        });

        app.MapGet("/enum-name", async httpContext =>
        {
            httpContext.Response.ContentType = "application/json";
            await httpContext.Response.WriteAsync("""{"Day":"Monday"}""");
        });

        app.MapGet("/enum-name-lower", async httpContext =>
        {
            httpContext.Response.ContentType = "application/json";
            await httpContext.Response.WriteAsync("""{"Day":"monday"}""");
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();

        var result1 = await httpRemoteService.SendAsync<EnumTestClass>(
            HttpRequestBuilder.Get($"http://localhost:{port}/enum-number"), TestContext.Current.CancellationToken);
        Assert.NotNull(result1?.Result);
        Assert.Equal(DayOfWeek.Monday, result1.Result.Day);

        var result2 = await httpRemoteService.SendAsync<EnumTestClass>(
            HttpRequestBuilder.Get($"http://localhost:{port}/enum-string-number"),
            TestContext.Current.CancellationToken);
        Assert.NotNull(result2?.Result);
        Assert.Equal(DayOfWeek.Monday, result2.Result.Day);

        var result3 = await httpRemoteService.SendAsync<EnumTestClass>(
            HttpRequestBuilder.Get($"http://localhost:{port}/enum-name"), TestContext.Current.CancellationToken);
        Assert.NotNull(result3?.Result);
        Assert.Equal(DayOfWeek.Monday, result3.Result.Day);

        var result4 = await httpRemoteService.SendAsync<EnumTestClass>(
            HttpRequestBuilder.Get($"http://localhost:{port}/enum-name-lower"), TestContext.Current.CancellationToken);
        Assert.NotNull(result4?.Result);
        Assert.Equal(DayOfWeek.Monday, result4.Result.Day);

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendAsync_WithResponseAsserts_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpRemote();

        await using var app = builder.Build();

        app.MapGet("/test", async _ =>
        {
            await Task.Delay(50);
            throw new Exception("出错了");
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();

        var exception = await Assert.ThrowsAsync<HttpAssertionException>(async () => await httpRemoteService.SendAsync(
            HttpRequestBuilder.Get($"http://localhost:{port}/test").UseAssertions()
                .Asserts(u => u.ResponseStatusCode(200)), TestContext.Current.CancellationToken));
        Assert.Equal("Expected response status code to be 200, but found 500.", exception.Message);

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendAsync_WithRequestAsserts_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpRemote();

        await using var app = builder.Build();

        app.MapGet("/test", () => Results.Ok("Hello"));

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();

        var exception = await Assert.ThrowsAsync<HttpAssertionException>(async () => await httpRemoteService.SendAsync(
            HttpRequestBuilder.Get($"http://localhost:{port}/test").UseAssertions()
                .Asserts(u => u.RequestMethod(HttpMethod.Post)), TestContext.Current.CancellationToken));
        Assert.Contains("Expected request method to be POST, but found GET.", exception.Message);

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendAsync_WithFixInvalidCharset_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpRemote();

        await using var app = builder.Build();

        app.MapGet("/test", async httpContext =>
        {
            httpContext.Response.ContentType = "application/json; charset=utf8";
            await httpContext.Response.WriteAsync("""{"id":1,"name":"Furion"}""");
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();

        var httpResponseMessage =
            await httpRemoteService.SendAsync(HttpRequestBuilder.Get($"http://localhost:{port}/test"),
                TestContext.Current.CancellationToken);

        Assert.Equal("application/json; charset=utf-8", httpResponseMessage?.Content.Headers.ContentType?.ToString());

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendCoreAsync_WithAccessToken_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpClient(string.Empty).ConfigureOptions(options =>
        {
            options.HttpAccessTokenProvider = new HttpAccessTokenProvider();
        });
        builder.Services.AddHttpRemote();
        await using var app = builder.Build();

        app.MapGet("/test", async httpContext =>
        {
            var accessToken = httpContext.Request.Headers.Authorization.FirstOrDefault();
            Assert.Equal("accessToken", accessToken);
            await Task.CompletedTask;
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get,
            new Uri($"http://localhost:{port}/test", UriKind.RelativeOrAbsolute));
        var httpResponseMessage =
            await httpRemoteService.SendAsync(httpRequestBuilder, TestContext.Current.CancellationToken);

        Assert.NotNull(httpResponseMessage);
        Assert.True(httpResponseMessage.IsSuccessStatusCode);
        Assert.Equal(200, (int)httpResponseMessage.StatusCode);

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendCoreAsync_WithAccessToken_With401Unauthorized_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpClient(string.Empty).ConfigureOptions(options =>
        {
            options.HttpAccessTokenProvider = new HttpAccessTokenProvider();
        });
        builder.Services.AddHttpRemote();
        await using var app = builder.Build();

        var i = 0;

        app.MapGet("/test", async httpContext =>
        {
            if (i == 0)
            {
                httpContext.Response.StatusCode = 401;
                i++;
                return;
            }

            var accessToken = httpContext.Request.Headers.Authorization.FirstOrDefault();
            Assert.Equal("accessToken", accessToken);
            await Task.CompletedTask;
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get,
            new Uri($"http://localhost:{port}/test", UriKind.RelativeOrAbsolute));
        var httpResponseMessage =
            await httpRemoteService.SendAsync(httpRequestBuilder, TestContext.Current.CancellationToken);

        Assert.NotNull(httpResponseMessage);
        Assert.True(httpResponseMessage.IsSuccessStatusCode);
        Assert.Equal(200, (int)httpResponseMessage.StatusCode);
        Assert.Equal(1, i);

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendCoreAsync_WithRetry_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpClient(string.Empty).ConfigureOptions(options =>
        {
            options.HttpAccessTokenProvider = new HttpAccessTokenProvider();
        });
        builder.Services.AddHttpRemote();
        await using var app = builder.Build();

        app.MapGet("/test", () =>
        {
            throw new Exception("出错了");
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var i = 0;
        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get,
            new Uri($"http://localhost:{port}/test", UriKind.RelativeOrAbsolute)).SetRetry(3, _ =>
        {
            i++;
        }).EnsureSuccessStatusCode();
        await Assert.ThrowsAsync<HttpRequestException>(() =>
            httpRemoteService.SendAsync(httpRequestBuilder, TestContext.Current.CancellationToken));
        Assert.Equal(3, i);

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendCoreAsync_WithRetryAndTimeout_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpClient(string.Empty).ConfigureOptions(options =>
        {
            options.HttpAccessTokenProvider = new HttpAccessTokenProvider();
        });
        builder.Services.AddHttpRemote();
        await using var app = builder.Build();

        app.MapGet("/slow", async () =>
        {
            await Task.Delay(2000);
            return "OK";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var retryCount = 0;
        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();

        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get,
                new Uri($"http://localhost:{port}/slow", UriKind.RelativeOrAbsolute))
            .SetTimeout(500)
            .SetRetry(2, TimeSpan.FromSeconds(1), _ =>
            {
                retryCount++;
            });

        var stopwatch = Stopwatch.StartNew();

        var ex = await Assert.ThrowsAsync<TaskCanceledException>(() =>
            httpRemoteService.SendAsync(httpRequestBuilder, TestContext.Current.CancellationToken));

        stopwatch.Stop();

        Assert.IsType<TimeoutException>(ex.InnerException);
        Assert.Equal(2, retryCount);
        Assert.True(stopwatch.ElapsedMilliseconds >= 3000);
        Assert.True(stopwatch.ElapsedMilliseconds < 5000);

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendCoreAsync_WithGlobalTimeout_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpClient(string.Empty).ConfigureOptions(options =>
        {
            options.HttpAccessTokenProvider = new HttpAccessTokenProvider();
        });
        builder.Services.AddHttpRemote();
        await using var app = builder.Build();

        app.MapGet("/slow", async () =>
        {
            await Task.Delay(2000);
            return "OK";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var retryCount = 0;
        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();

        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get,
                new Uri($"http://localhost:{port}/slow", UriKind.RelativeOrAbsolute))
            .SetTimeout(500)
            .SetRetry(2, TimeSpan.FromSeconds(1), _ =>
            {
                retryCount++;
            });

        using var globalCts = new CancellationTokenSource(TimeSpan.FromMilliseconds(1200));

        var stopwatch = Stopwatch.StartNew();

        var ex = await Assert.ThrowsAsync<TaskCanceledException>(() =>
            httpRemoteService.SendAsync(httpRequestBuilder, globalCts.Token));

        stopwatch.Stop();

        Assert.Equal(1, retryCount);
        Assert.True(stopwatch.ElapsedMilliseconds >= 1000);
        Assert.True(stopwatch.ElapsedMilliseconds < 2000);
        Assert.Null(ex.InnerException as TimeoutException);

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendCoreAsync_NoSendMethod_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(50);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test"));
        var (httpResponseMessage, requestDuration) =
            await httpRemoteService.SendCoreAsync(httpRequestBuilder, HttpCompletionOption.ResponseContentRead,
                TestContext.Current.CancellationToken);

        Assert.NotNull(httpResponseMessage);
        Assert.True(requestDuration > 0);
        Assert.True(httpResponseMessage.IsSuccessStatusCode);
        Assert.Equal(200, (int)httpResponseMessage.StatusCode);
        Assert.Equal("Hello World!",
            await httpResponseMessage.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCore_NoSendMethod_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(50);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test"));
        var (httpResponseMessage, requestDuration) =
            httpRemoteService.SendCore(httpRequestBuilder, HttpCompletionOption.ResponseContentRead,
                TestContext.Current.CancellationToken);

        Assert.NotNull(httpResponseMessage);
        Assert.True(requestDuration > 0);
        Assert.True(httpResponseMessage.IsSuccessStatusCode);
        Assert.Equal(200, (int)httpResponseMessage.StatusCode);
        Assert.Equal("Hello World!",
            await httpResponseMessage.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task For_Invalid_Parameters()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpRemote();
        await using var app = builder.Build();

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();
        Assert.Throws<InvalidOperationException>(httpRemoteService.For<IHttpDeclarativeTest>);
    }

    [Fact]
    public async Task For_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpRemote(options =>
        {
            options.AddHttpDeclarative<IHttpDeclarativeTest>();
        });
        await using var app = builder.Build();

        app.MapGet("/test", async context =>
        {
            await Task.Delay(50);

            await context.Response.WriteAsync("Hello World!");
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();
        var result = await httpRemoteService.For<IHttpDeclarativeTest>()
            .GetUrlAsync($"http://localhost:{port}/test", CancellationToken.None);
        Assert.Equal("Hello World!", result);

        Assert.Null(httpRemoteService.For<INonHttpTest>(false));
        Assert.Null(httpRemoteService.For(typeof(INonHttpTest)));

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendCore_WithExceptionData_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(50);
            throw new Exception("出错了");
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri($"http://localhost:{port}/test"))
            .EnsureSuccessStatusCode();

        try
        {
            _ = await httpRemoteService.SendCoreAsync(httpRequestBuilder, HttpCompletionOption.ResponseContentRead,
                TestContext.Current.CancellationToken);
        }
        catch (Exception e)
        {
            Assert.NotNull(e.GetResponseMessage());
            Assert.Equal(HttpStatusCode.InternalServerError, e.GetResponseMessage()?.StatusCode);
            Assert.NotNull(e.GetRequestDuration());
        }

        await serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task SendCoreAsync_WithQuotaLimit_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpClient(string.Empty).ConfigureOptions(options =>
        {
            options.QuotaLimits = new Dictionary<string, HttpQuotaLimit>
            {
                { "test/quota", new HttpQuotaLimit("daily", 2) }
            };
        });
        builder.Services.AddHttpRemote(options => options.AddDefaultQuotaStrategies());
        await using var app = builder.Build();

        app.MapGet("/test", async () =>
        {
            await Task.Delay(50);
            return "Hello World!";
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get,
            new Uri($"http://localhost:{port}/test", UriKind.RelativeOrAbsolute)).SetQuotaKey("test/quota");

        await httpRemoteService.SendAsync(httpRequestBuilder, TestContext.Current.CancellationToken);
        await httpRemoteService.SendAsync(httpRequestBuilder, TestContext.Current.CancellationToken);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            httpRemoteService.SendAsync(httpRequestBuilder, TestContext.Current.CancellationToken));

        Assert.Equal("Request aborted due to quota limit. Key: 'test/quota', Strategy: 'daily', Max: 2, Attempted: 3.",
            exception.Message);

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendCoreAsync_UseETag_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);
        builder.Services.AddHttpRemote();
        await using var app = builder.Build();

        var actualRequests = 0;

        app.MapGet("/test", async httpContext =>
        {
            var count = Interlocked.Increment(ref actualRequests);
            await Task.Delay(50);

            httpContext.Response.Headers.ETag = "\"abc123\"";

            var ifNoneMatch = httpContext.Request.Headers.IfNoneMatch;
            if (ifNoneMatch.Count > 0 && ifNoneMatch[0] == "\"abc123\"")
            {
                httpContext.Response.StatusCode = 304;
                return;
            }

            var content = count == 1 ? "Hello World! (first)" : "Hello World! (should not be seen)";
            await httpContext.Response.WriteAsync(content);
        });

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();

        var request1 = new HttpRequestBuilder(HttpMethod.Get,
            new Uri($"http://localhost:{port}/test")).UseETag();
        var response1 = await httpRemoteService.SendAsync(request1, TestContext.Current.CancellationToken);
        Assert.NotNull(response1);
        Assert.Equal(HttpStatusCode.OK, response1.StatusCode);
        Assert.Equal("Hello World! (first)",
            await response1.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Equal("\"abc123\"", response1.Headers.ETag?.Tag);

        var request2 = new HttpRequestBuilder(HttpMethod.Get,
            new Uri($"http://localhost:{port}/test")).UseETag();
        var response2 = await httpRemoteService.SendAsync(request2, TestContext.Current.CancellationToken);
        Assert.NotNull(response2);
        Assert.Equal(HttpStatusCode.OK, response2.StatusCode);
        Assert.Equal("Hello World! (first)",
            await response2.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Equal("\"abc123\"", response2.Headers.ETag?.Tag);

        Assert.Equal(2, actualRequests);

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendCoreAsync_WithMockResponse_ReturnOK()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);

        builder.Services.AddHttpRemote();

        await using var app = builder.Build();

        app.MapGet("/test", () => "Real Response");

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();

        var mockData = new { Message = "Mocked Response", Status = "OK" };
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get,
                new Uri($"http://localhost:{port}/test", UriKind.RelativeOrAbsolute))
            .MockResponse(mockData);

        var response = await httpRemoteService.SendAsync(httpRequestBuilder, TestContext.Current.CancellationToken);
        var content = await response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Mocked Response", content);
        Assert.Contains("OK", content);

        Assert.True(httpRequestBuilder.IsMocked());

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task SendCoreAsync_WithMockException_ThrowsException()
    {
        var port = NetworkUtility.FindAvailableTcpPort();
        var urls = new[] { "--urls", $"http://localhost:{port}" };
        var builder = WebApplication.CreateBuilder(urls);

        builder.Services.AddHttpRemote();

        await using var app = builder.Build();

        app.MapGet("/test", () => "Real Response");

        await app.StartAsync(TestContext.Current.CancellationToken);

        var httpRemoteService = app.Services.GetRequiredService<IHttpRemoteService>();

        var expectedException = new InvalidOperationException("Simulated network failure.");
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get,
                new Uri($"http://localhost:{port}/test", UriKind.RelativeOrAbsolute))
            .MockException(expectedException);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            httpRemoteService.SendAsync(httpRequestBuilder, TestContext.Current.CancellationToken));

        Assert.Equal("Simulated network failure.", ex.Message);
        Assert.True(httpRequestBuilder.IsMocked());

        await app.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public void TryHandleSuppressSend_Invalid_Parameters()
    {
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();

        Assert.Throws<ArgumentNullException>(() => httpRemoteService.TryHandleSuppressSend(null!, null!, out _));
        Assert.Throws<ArgumentNullException>(() =>
            httpRemoteService.TryHandleSuppressSend(typeof(ObjectModel), null!, out _));

        serviceProvider.Dispose();
    }

    [Fact]
    public void TryHandleSuppressSend_ReturnOK()
    {
        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var httpRequestBuilder =
            new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost/"));

        Assert.True(httpRemoteService.TryHandleSuppressSend(typeof(HttpRequestBuilder), httpRequestBuilder,
            out var result));
        Assert.Same(httpRequestBuilder, result);

        Assert.True(httpRemoteService.TryHandleSuppressSend(typeof(HttpRequestMessage), httpRequestBuilder,
            out var result2));
        var httpRequestMessage = result2 as HttpRequestMessage;
        Assert.NotNull(httpRequestMessage);
        Assert.Equal("GET", httpRequestMessage.Method.Method);
        Assert.Equal("http://localhost/", httpRequestMessage.RequestUri?.ToString());

        Assert.True(httpRemoteService.TryHandleSuppressSend<HttpRequestBuilder>(httpRequestBuilder,
            out var genericResult));
        Assert.Same(httpRequestBuilder, genericResult);

        Assert.True(httpRemoteService.TryHandleSuppressSend<HttpRequestMessage>(httpRequestBuilder,
            out var genericResult2));
        Assert.NotNull(genericResult2);

        Assert.False(httpRemoteService.TryHandleSuppressSend(typeof(string), httpRequestBuilder,
            out var nonMatchResult));
        Assert.Null(nonMatchResult);

        Assert.False(httpRemoteService.TryHandleSuppressSend<int>(httpRequestBuilder,
            out var genericNonMatchResult));
        Assert.Equal(0, genericNonMatchResult);

        var customBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost/"));
        var released = false;
        var customClient = new HttpClient();
        customBuilder.SetHttpClientProvider(() => (customClient, _ => released = true));
        Assert.True(httpRemoteService.TryHandleSuppressSend(typeof(HttpRequestMessage), customBuilder,
            out var customResult));
        Assert.NotNull(customResult);
        Assert.True(released);

        serviceProvider.Dispose();
    }

    private sealed class HttpAccessTokenProvider : IHttpAccessTokenProvider
    {
        /// <inheritdoc />
        public Task<HttpAccessToken?> GetAsync(HttpAccessTokenContext context, CancellationToken cancellationToken) =>
            Task.FromResult<HttpAccessToken?>(new HttpAccessToken("accessToken", DateTimeOffset.Now.AddMinutes(10)));
    }
}

public class NoISO8601TimeClass
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public DateTime Time { get; set; }
}

public class StringClassTest
{
    public string? String1 { get; set; }
    public string? String2 { get; set; }
    public string? String3 { get; set; }
}

public class UnixEpochDateClass
{
    public DateTime DateTime { get; set; }
    public DateTimeOffset DateTimeOffset { get; set; }
}

public class ScientificNotationClass
{
    public long Timestamp { get; set; }
}

public class EnumTestClass
{
    public DayOfWeek Day { get; set; }
}