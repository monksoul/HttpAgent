// 版权归百小僧及百签科技（广东）有限公司所有。
// 
// 此源代码遵循位于源代码树根目录中的 LICENSE 文件的许可证。

namespace HttpAgent.Tests;

public class ConstantsTests
{
    [Fact]
    public void X_TRACE_ID_HEADER() =>
        Assert.Equal("X-Trace-ID", Constants.X_TRACE_ID_HEADER);

    [Fact]
    public void BASIC_AUTHENTICATION_SCHEME() => Assert.Equal("Basic", Constants.BASIC_AUTHENTICATION_SCHEME);

    [Fact]
    public void BEARER_AUTHENTICATION_SCHEME() =>
        Assert.Equal("Bearer", Constants.BEARER_AUTHENTICATION_SCHEME);

    [Fact]
    public void DIGEST_AUTHENTICATION_SCHEME() =>
        Assert.Equal("Digest", Constants.DIGEST_AUTHENTICATION_SCHEME);

    [Fact]
    public void X_END_OF_STREAM_HEADER() =>
        Assert.Equal("X-End-Of-Stream", Constants.X_END_OF_STREAM_HEADER);

    [Fact]
    public void X_ORIGINAL_URL_HEADER() =>
        Assert.Equal("X-Original-URL", Constants.X_ORIGINAL_URL_HEADER);

    [Fact]
    public void X_FORWARD_TO_HEADER() =>
        Assert.Equal("X-Forward-To", Constants.X_FORWARD_TO_HEADER);

    [Fact]
    public void X_STRESS_TEST_HEADER() =>
        Assert.Equal("X-Stress-Test", Constants.X_STRESS_TEST_HEADER);

    [Fact]
    public void X_STRESS_TEST_VALUE() =>
        Assert.Equal("Harness", Constants.X_STRESS_TEST_VALUE);

    [Fact]
    public void DISABLE_PROFILER_KEY() =>
        Assert.Equal("__DISABLE_PROFILER__", Constants.DISABLE_PROFILER_KEY);

    [Fact]
    public void PROFILER_PRINTED_KEY() =>
        Assert.Equal("__PROFILER_PRINTED__", Constants.PROFILER_PRINTED_KEY);

    [Fact]
    public void ENABLE_JSON_RESPONSE_WRAPPER_KEY() =>
        Assert.Equal("__ENABLE_JSON_RESPONSE_WRAPPER__", Constants.ENABLE_JSON_RESPONSE_WRAPPER_KEY);

    [Fact]
    public void ENABLE_JSON_RESPONSE_STRING_UNWRAP_KEY() =>
        Assert.Equal("__ENABLE_JSON_RESPONSE_STRING_UNWRAP__", Constants.ENABLE_JSON_RESPONSE_STRING_UNWRAP_KEY);

    [Fact]
    public void DECLARATIVE_METHOD_KEY() =>
        Assert.Equal("__DECLARATIVE_METHOD__", Constants.DECLARATIVE_METHOD_KEY);

    [Fact]
    public void HTTP_CLIENT_NAME() =>
        Assert.Equal("__HTTP_CLIENT_NAME__", Constants.HTTP_CLIENT_NAME);

    [Fact]
    public void REFERER_HEADER_BASE_ADDRESS_TEMPLATE() =>
        Assert.Equal("{BASE_ADDRESS}", Constants.REFERER_HEADER_BASE_ADDRESS_TEMPLATE);

    [Fact]
    public void PROFILER_ANALYZER_KEY() => Assert.Equal("ProfilerAnalyzer", Constants.PROFILER_ANALYZER_KEY);

    [Fact]
    public void REQUEST_EVENT_HANDLER_KEY() => Assert.Equal("RequestEventHandler", Constants.REQUEST_EVENT_HANDLER_KEY);

    [Fact]
    public void HTTP_COMPLETION_OPTION_KEY() =>
        Assert.Equal("__HTTP_COMPLETION_OPTION__", Constants.HTTP_COMPLETION_OPTION_KEY);

    [Fact]
    public void ETAG_CACHED_KEY() =>
        Assert.Equal("__ETAG_CACHED__", Constants.ETAG_CACHED_KEY);

    [Fact]
    public void CURL_COMMAND_KEY() =>
        Assert.Equal("CURL_COMMAND", Constants.CURL_COMMAND_KEY);

    [Fact]
    public void JSON_COMMAND_KEY() =>
        Assert.Equal("JSON_COMMAND", Constants.JSON_COMMAND_KEY);

    [Fact]
    public void INTERNAL_AUTH_SCHEME_KEY() =>
        Assert.Equal("__INTERNAL_AUTH_SCHEME__", Constants.INTERNAL_AUTH_SCHEME_KEY);

    [Fact]
    public void INTERNAL_AUTH_USERNAME_KEY() =>
        Assert.Equal("__INTERNAL_AUTH_USERNAME__", Constants.INTERNAL_AUTH_USERNAME_KEY);

    [Fact]
    public void INTERNAL_AUTH_PASSWORD_KEY() =>
        Assert.Equal("__INTERNAL_AUTH_PASSWORD__", Constants.INTERNAL_AUTH_PASSWORD_KEY);
}