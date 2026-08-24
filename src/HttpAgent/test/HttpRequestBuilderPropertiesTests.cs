// 版权归百小僧及百签科技（广东）有限公司所有。
// 
// 此源代码遵循位于源代码树根目录中的 LICENSE 文件的许可证。

namespace HttpAgent.Tests;

public class HttpRequestBuilderPropertiesTests
{
    [Fact]
    public void New_Invalid_Parameters() =>
        Assert.Throws<ArgumentNullException>(() =>
        {
            _ = new HttpRequestBuilder(null!, null!);
        });

    [Fact]
    public void New_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, null!);
        Assert.Equal(HttpMethod.Get, httpRequestBuilder.HttpMethod);
        Assert.Null(httpRequestBuilder.RequestUri);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.NotNull(httpRequestBuilder2.RequestUri);
        Assert.Equal("http://localhost/", httpRequestBuilder2.RequestUri!.ToString());
        Assert.Equal(HttpMethod.Get, httpRequestBuilder2.HttpMethod);
        Assert.Null(httpRequestBuilder2.TraceIdentifier);
        Assert.Null(httpRequestBuilder2.ContentType);
        Assert.Null(httpRequestBuilder2.ContentEncoding);
        Assert.Null(httpRequestBuilder2.RawContent);
        Assert.Null(httpRequestBuilder2.Headers);
        Assert.Null(httpRequestBuilder2.ContentHeaders);
        Assert.Null(httpRequestBuilder2.HeadersToRemove);
        Assert.Null(httpRequestBuilder2.PathSegments);
        Assert.Null(httpRequestBuilder2.PathSegmentsToRemove);
        Assert.Null(httpRequestBuilder2.Fragment);
        Assert.Null(httpRequestBuilder2.QueryParameters);
        Assert.Null(httpRequestBuilder2.QueryParametersSorter);
        Assert.Null(httpRequestBuilder2.QueryParametersToRemove);
        Assert.Null(httpRequestBuilder2.ReplacedQueryParameterKeys);
        Assert.Null(httpRequestBuilder2.PathParameters);
        Assert.Null(httpRequestBuilder2.ObjectPathParameters);
        Assert.Null(httpRequestBuilder2.Cookies);
        Assert.Null(httpRequestBuilder2.CookiesToRemove);
        Assert.Null(httpRequestBuilder2.HttpClientName);
        Assert.Null(httpRequestBuilder2.MaxResponseContentBufferSize);
        Assert.Null(httpRequestBuilder2.HttpClientProvider);
        Assert.Null(httpRequestBuilder2.HttpContentProcessorProviders);
        Assert.Null(httpRequestBuilder2.HttpContentConverterProviders);
        Assert.Null(httpRequestBuilder2.OnPreSetContent);
        Assert.Null(httpRequestBuilder2.OnPreSendRequest);
        Assert.Null(httpRequestBuilder2.OnPostReceiveResponse);
        Assert.Null(httpRequestBuilder2.OnRequestFailed);
        Assert.Null(httpRequestBuilder2.AuthenticationHeader);
        Assert.Null(httpRequestBuilder2.MultipartFormDataBuilder);
        Assert.False(httpRequestBuilder2.OmitContentType);
        Assert.Null(httpRequestBuilder2.CompletionOption);
        Assert.Null(httpRequestBuilder2.RetryOptions);
        Assert.Null(httpRequestBuilder2.TimeoutOptions);
        Assert.Null(httpRequestBuilder2.AccessTokenData);
        Assert.Null(httpRequestBuilder2.QuotaKey);
        Assert.Null(httpRequestBuilder2.Items);
        Assert.False(httpRequestBuilder2.EnsureSuccessStatusCodeEnabled);
        Assert.False(httpRequestBuilder2.DisableCacheEnabled);
        Assert.Null(httpRequestBuilder2.RequestEventHandlerType);
        Assert.Null(httpRequestBuilder2.Disposables);
        Assert.Null(httpRequestBuilder2.HttpClientPooling);
        Assert.False(httpRequestBuilder2.HttpClientPoolingEnabled);
        Assert.Null(httpRequestBuilder2.StatusCodeHandlers);
        Assert.False(httpRequestBuilder2.ProfilerEnabled);
        Assert.False(httpRequestBuilder2.ProfilerDisabled);
        Assert.NotNull(httpRequestBuilder2.Properties);
        Assert.Empty(httpRequestBuilder2.Properties);
        Assert.False(httpRequestBuilder2.StandardRequestHeadersEnabled);
        Assert.False(httpRequestBuilder2.AutoSetHostHeaderEnabled);
        Assert.Null(httpRequestBuilder2.BaseAddress);
        Assert.Null(httpRequestBuilder2.Version);
        Assert.Null(httpRequestBuilder2.SuppressExceptionTypes);
        Assert.False(httpRequestBuilder2.AssertionsEnabled);
        Assert.Null(httpRequestBuilder2.RequestAssertions);
        Assert.Null(httpRequestBuilder2.ResponseAssertions);
        Assert.Null(httpRequestBuilder2.OnPreSetContent);
        Assert.Null(httpRequestBuilder2.JsonResponseWrapperEnabled);
        Assert.Null(httpRequestBuilder2.JsonResponseStringUnwrapEnabled);
        Assert.False(httpRequestBuilder2.SuppressTokenManagement);
        Assert.False(httpRequestBuilder2.RemoveTrailingSlashEnabled);
        Assert.False(httpRequestBuilder2.ETagEnabled);
        Assert.Null(httpRequestBuilder2.OnUriBuilding);
        Assert.Null(httpRequestBuilder2.OnRedirect);
        Assert.Null(httpRequestBuilder2.MockedResponse);
        Assert.Null(httpRequestBuilder2.MockedException);

        Assert.NotNull(HttpRequestBuilder.CachedProperties);
        Assert.Equal(66, HttpRequestBuilder.CachedProperties.Value.Length);

        Assert.Equal(
            "RequestUri|HttpMethod|TraceIdentifier|ContentType|ContentEncoding|RawContent|Headers|ContentHeaders|HeadersToRemove|Fragment|PathSegments|PathSegmentsToRemove|QueryParameters|QueryParametersSorter|QueryParametersToRemove|ReplacedQueryParameterKeys|PathParameters|ObjectPathParameters|Cookies|CookiesToRemove|HttpClientName|MaxResponseContentBufferSize|AuthenticationHeader|Properties|BaseAddress|Version|HttpClientProvider|HttpContentProcessorProviders|HttpContentConverterProviders|OnPreSetContent|OnPreSendRequest|OnPostReceiveResponse|OnRequestFailed|MultipartFormDataBuilder|OmitContentType|CompletionOption|RetryOptions|TimeoutOptions|AccessTokenData|QuotaKey|Items|EnsureSuccessStatusCodeEnabled|DisableCacheEnabled|RequestEventHandlerType|Disposables|HttpClientPooling|HttpClientPoolingEnabled|ProfilerEnabled|ProfilerPredicate|StandardRequestHeadersEnabled|AutoSetHostHeaderEnabled|ProfilerDisabled|StatusCodeHandlers|SuppressExceptionTypes|AssertionsEnabled|RequestAssertions|ResponseAssertions|OnUriBuilding|OnRedirect|JsonResponseWrapperEnabled|JsonResponseStringUnwrapEnabled|SuppressTokenManagement|RemoveTrailingSlashEnabled|ETagEnabled|MockedResponse|MockedException",
            string.Join('|', HttpRequestBuilder.CachedProperties.Value.Select(u => u.Name)));

        Assert.Equal([
            "Content-Type",
            "Content-Encoding",
            "Content-Language",
            "Content-Disposition",
            "Content-MD5",
            "Content-Range",
            "Content-Location"
        ], HttpRequestBuilder.KnownContentHeaders);

        Assert.Equal(0, HttpRequestBuilder._globalRequestId);
    }
}