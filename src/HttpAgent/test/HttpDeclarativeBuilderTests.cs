// 版权归百小僧及百签科技（广东）有限公司所有。
// 
// 此源代码遵循位于源代码树根目录中的 LICENSE 文件的许可证。

namespace HttpAgent.Tests;

[Collection("FileDownloadManagerTests")]
public class HttpDeclarativeBuilderTests
{
    public HttpDeclarativeBuilderTests() => HttpDeclarativeBuilder._hasLoadedExtractors = 0;

    [Fact]
    public void New_Invalid_Parameters()
    {
        Assert.Throws<ArgumentNullException>(() => new HttpDeclarativeBuilder(null!, null!));

        var method = typeof(IHttpDeclarativeTest).GetMethod(nameof(IHttpDeclarativeTest.Method1));
        Assert.Throws<ArgumentNullException>(() => new HttpDeclarativeBuilder(method!, null!));
    }

    [Fact]
    public void New_ReturnOK()
    {
        var method = typeof(IHttpDeclarativeTest).GetMethod(nameof(IHttpDeclarativeTest.Method1));
        var builder = new HttpDeclarativeBuilder(method!, []);

        Assert.NotNull(builder.Method);
        Assert.NotNull(builder.Args);
        Assert.NotNull(builder.InterfaceType);
        Assert.Equal(typeof(IHttpDeclarativeTest), builder.InterfaceType);
        Assert.Equal(0, HttpDeclarativeBuilder._hasLoadedExtractors);
        Assert.NotNull(HttpDeclarativeBuilder._lazyExtractors);
        Assert.NotEmpty(HttpDeclarativeBuilder._lazyExtractors.Value);

        Dictionary<Type, IHttpDeclarativeExtractor> extractors = new()
        {
            { typeof(BaseAddressDeclarativeExtractor), new BaseAddressDeclarativeExtractor() },
            { typeof(ValidationDeclarativeExtractor), new ValidationDeclarativeExtractor() },
            {
                typeof(StandardRequestHeadersDeclarativeExtractor), new StandardRequestHeadersDeclarativeExtractor()
            },
            { typeof(AutoSetHostHeaderDeclarativeExtractor), new AutoSetHostHeaderDeclarativeExtractor() },
            { typeof(HttpClientNameDeclarativeExtractor), new HttpClientNameDeclarativeExtractor() },
            { typeof(TraceIdentifierDeclarativeExtractor), new TraceIdentifierDeclarativeExtractor() },
            { typeof(ProfilerDeclarativeExtractor), new ProfilerDeclarativeExtractor() },
            { typeof(SimulateBrowserDeclarativeExtractor), new SimulateBrowserDeclarativeExtractor() },
            { typeof(AcceptLanguageDeclarativeExtractor), new AcceptLanguageDeclarativeExtractor() },
            { typeof(DisableCacheDeclarativeExtractor), new DisableCacheDeclarativeExtractor() },
            {
                typeof(EnsureSuccessStatusCodeDeclarativeExtractor),
                new EnsureSuccessStatusCodeDeclarativeExtractor()
            },
            { typeof(RetryDeclarativeExtractor), new RetryDeclarativeExtractor() },
            { typeof(TimeoutDeclarativeExtractor), new TimeoutDeclarativeExtractor() },
            { typeof(PathSegmentDeclarativeExtractor), new PathSegmentDeclarativeExtractor() },
            { typeof(QueryParamDeclarativeExtractor), new QueryParamDeclarativeExtractor() },
            { typeof(PathDeclarativeExtractor), new PathDeclarativeExtractor() },
            { typeof(CookieDeclarativeExtractor), new CookieDeclarativeExtractor() },
            { typeof(RefererDeclarativeExtractor), new RefererDeclarativeExtractor() },
            { typeof(HeaderDeclarativeExtractor), new HeaderDeclarativeExtractor() },
            { typeof(PropertyDeclarativeExtractor), new PropertyDeclarativeExtractor() },
            { typeof(HttpVersionDeclarativeExtractor), new HttpVersionDeclarativeExtractor() },
            { typeof(SuppressExceptionsDeclarativeExtractor), new SuppressExceptionsDeclarativeExtractor() },
            { typeof(RequestEventHandlerDeclarativeExtractor), new RequestEventHandlerDeclarativeExtractor() },
            { typeof(JsonResponseWrapperDeclarativeExtractor), new JsonResponseWrapperDeclarativeExtractor() },
            {
                typeof(JsonResponseStringUnwrapDeclarativeExtractor),
                new JsonResponseStringUnwrapDeclarativeExtractor()
            },
            {
                typeof(SuppressTokenManagementDeclarativeExtractor),
                new SuppressTokenManagementDeclarativeExtractor()
            },
            { typeof(RemoveTrailingSlashDeclarativeExtractor), new RemoveTrailingSlashDeclarativeExtractor() },
            { typeof(QuotaKeyDeclarativeExtractor), new QuotaKeyDeclarativeExtractor() },
            { typeof(UseETagDeclarativeExtractor), new UseETagDeclarativeExtractor() },
            { typeof(BodyDeclarativeExtractor), new BodyDeclarativeExtractor() }
        };

        Assert.True(extractors.Keys.ToHashSet().SetEquals(HttpDeclarativeBuilder._extractors.Keys));

        Dictionary<Type, IHttpDeclarativeExtractor> freezeExtractors = new()
        {
            { typeof(HttpRequestMessageDeclarativeExtractor), new HttpRequestMessageDeclarativeExtractor() },
            { typeof(MultipartDeclarativeExtractor), new MultipartDeclarativeExtractor() },
            {
                typeof(HttpMultipartFormDataBuilderDeclarativeExtractor),
                new HttpMultipartFormDataBuilderDeclarativeExtractor()
            },
            { typeof(HttpRequestBuilderDeclarativeExtractor), new HttpRequestBuilderDeclarativeExtractor() }
        };

        Assert.True(freezeExtractors.Keys.ToHashSet().SetEquals(HttpDeclarativeBuilder._frozenExtractors.Keys));

        var method2 = typeof(IHttpDeclarativeTest).GetMethod(nameof(IHttpDeclarativeTest.Method1));
        var builder2 = new HttpDeclarativeBuilder(method2!, [], typeof(IHttpDeclarativeTest1));

        Assert.NotNull(builder2.Method);
        Assert.NotNull(builder2.Args);
        Assert.NotNull(builder2.InterfaceType);
        Assert.Equal(typeof(IHttpDeclarativeTest1), builder2.InterfaceType);
    }

    [Fact]
    public void Build_Invalid_Parameters()
    {
        var method = typeof(IHttpDeclarativeTest).GetMethod(nameof(IHttpDeclarativeTest.InvalidMethod));
        var builder = new HttpDeclarativeBuilder(method!, []);
        using var serviceProvider = new ServiceCollection().BuildServiceProvider();

        Assert.Throws<ArgumentNullException>(() => builder.Build(null!, serviceProvider));

        var exception =
            Assert.Throws<InvalidOperationException>(() => builder.Build(new HttpRemoteOptions(), serviceProvider));
        Assert.Equal(
            $"No `[HttpMethod]` annotation was found in method `System.Threading.Tasks.Task InvalidMethod()` of type `{typeof(IHttpDeclarativeTest).ToFriendlyString()}`.",
            exception.Message);
    }

    [Fact]
    public void Build_ReturnOK()
    {
#if NET11_0_OR_GREATER
        HttpRemoteOptions._logColorEnabled = true;
#endif
        var method = typeof(IHttpDeclarativeTest).GetMethod(nameof(IHttpDeclarativeTest.Method1))!;
        var builder = new HttpDeclarativeBuilder(method, []);
        using var serviceProvider = new ServiceCollection().BuildServiceProvider();

        var httpRequestBuilder = builder.Build(new HttpRemoteOptions(), serviceProvider);
        Assert.Equal(HttpMethod.Get, httpRequestBuilder.HttpMethod);
        Assert.Equal("https://furion.net/", httpRequestBuilder.RequestUri?.ToString());
        Assert.Equal(1, HttpDeclarativeBuilder._hasLoadedExtractors);
        Assert.NotNull(HttpDeclarativeBuilder._lazyExtractors);
        Assert.NotEmpty(HttpDeclarativeBuilder._lazyExtractors.Value);

        Assert.Equal(
            "[36m[3mSystem.Threading.Tasks.Task<System.String> Method1() | HttpAgent.Tests.IHttpDeclarativeTest[0m",
            httpRequestBuilder.Properties["__DECLARATIVE_METHOD__"]);
    }

    [Fact]
    public void Build_WithExtractors_ReturnOK()
    {
        var method = typeof(IHttpDeclarativeTest).GetMethod(nameof(IHttpDeclarativeTest.Method1));
        var builder = new HttpDeclarativeBuilder(method!, []);
        using var serviceProvider = new ServiceCollection().BuildServiceProvider();

        var httpRequestBuilder =
            builder.Build(
                new HttpRemoteOptions { DeclarativeExtractors = [() => [new CustomHttpDeclarativeExtractor()]] },
                serviceProvider);
        Assert.Equal(HttpMethod.Get, httpRequestBuilder.HttpMethod);
        Assert.Equal("https://furion.net/", httpRequestBuilder.RequestUri?.ToString());
        Assert.Equal(1, HttpDeclarativeBuilder._hasLoadedExtractors);
        Assert.NotNull(HttpDeclarativeBuilder._lazyExtractors);
        Assert.NotEmpty(HttpDeclarativeBuilder._lazyExtractors.Value);

        Dictionary<Type, IHttpDeclarativeExtractor> extractors = new()
        {
            { typeof(BaseAddressDeclarativeExtractor), new BaseAddressDeclarativeExtractor() },
            { typeof(ValidationDeclarativeExtractor), new ValidationDeclarativeExtractor() },
            {
                typeof(StandardRequestHeadersDeclarativeExtractor), new StandardRequestHeadersDeclarativeExtractor()
            },
            { typeof(AutoSetHostHeaderDeclarativeExtractor), new AutoSetHostHeaderDeclarativeExtractor() },
            { typeof(HttpClientNameDeclarativeExtractor), new HttpClientNameDeclarativeExtractor() },
            { typeof(TraceIdentifierDeclarativeExtractor), new TraceIdentifierDeclarativeExtractor() },
            { typeof(ProfilerDeclarativeExtractor), new ProfilerDeclarativeExtractor() },
            { typeof(SimulateBrowserDeclarativeExtractor), new SimulateBrowserDeclarativeExtractor() },
            { typeof(AcceptLanguageDeclarativeExtractor), new AcceptLanguageDeclarativeExtractor() },
            { typeof(DisableCacheDeclarativeExtractor), new DisableCacheDeclarativeExtractor() },
            {
                typeof(EnsureSuccessStatusCodeDeclarativeExtractor),
                new EnsureSuccessStatusCodeDeclarativeExtractor()
            },
            { typeof(RetryDeclarativeExtractor), new RetryDeclarativeExtractor() },
            { typeof(TimeoutDeclarativeExtractor), new TimeoutDeclarativeExtractor() },
            { typeof(PathSegmentDeclarativeExtractor), new PathSegmentDeclarativeExtractor() },
            { typeof(QueryParamDeclarativeExtractor), new QueryParamDeclarativeExtractor() },
            { typeof(PathDeclarativeExtractor), new PathDeclarativeExtractor() },
            { typeof(CookieDeclarativeExtractor), new CookieDeclarativeExtractor() },
            { typeof(RefererDeclarativeExtractor), new RefererDeclarativeExtractor() },
            { typeof(HeaderDeclarativeExtractor), new HeaderDeclarativeExtractor() },
            { typeof(PropertyDeclarativeExtractor), new PropertyDeclarativeExtractor() },
            { typeof(HttpVersionDeclarativeExtractor), new HttpVersionDeclarativeExtractor() },
            { typeof(SuppressExceptionsDeclarativeExtractor), new SuppressExceptionsDeclarativeExtractor() },
            { typeof(RequestEventHandlerDeclarativeExtractor), new RequestEventHandlerDeclarativeExtractor() },
            { typeof(JsonResponseWrapperDeclarativeExtractor), new JsonResponseWrapperDeclarativeExtractor() },
            {
                typeof(JsonResponseStringUnwrapDeclarativeExtractor),
                new JsonResponseStringUnwrapDeclarativeExtractor()
            },
            {
                typeof(SuppressTokenManagementDeclarativeExtractor),
                new SuppressTokenManagementDeclarativeExtractor()
            },
            { typeof(RemoveTrailingSlashDeclarativeExtractor), new RemoveTrailingSlashDeclarativeExtractor() },
            { typeof(QuotaKeyDeclarativeExtractor), new QuotaKeyDeclarativeExtractor() },
            { typeof(UseETagDeclarativeExtractor), new UseETagDeclarativeExtractor() },
            { typeof(BodyDeclarativeExtractor), new BodyDeclarativeExtractor() },
            { typeof(CustomHttpDeclarativeExtractor), new CustomHttpDeclarativeExtractor() }
        };

        Assert.True(extractors.Keys.ToHashSet().SetEquals(HttpDeclarativeBuilder._extractors.Keys));

        Dictionary<Type, IHttpDeclarativeExtractor> freezeExtractors = new()
        {
            { typeof(HttpRequestMessageDeclarativeExtractor), new HttpRequestMessageDeclarativeExtractor() },
            { typeof(MultipartDeclarativeExtractor), new MultipartDeclarativeExtractor() },
            {
                typeof(HttpMultipartFormDataBuilderDeclarativeExtractor),
                new HttpMultipartFormDataBuilderDeclarativeExtractor()
            },
            { typeof(HttpRequestBuilderDeclarativeExtractor), new HttpRequestBuilderDeclarativeExtractor() }
        };

        Assert.True(freezeExtractors.Keys.ToHashSet().SetEquals(HttpDeclarativeBuilder._frozenExtractors.Keys));
    }
}