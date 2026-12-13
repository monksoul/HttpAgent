// 版权归百小僧及百签科技（广东）有限公司所有。
// 
// 此源代码遵循位于源代码树根目录中的 LICENSE 文件的许可证。

namespace HttpAgent.Tests;

public class HttpRemoteOptionsTests
{
    [Fact]
    public void New_ReturnOK()
    {
        var httpRemoteOptions = new HttpRemoteOptions();
        Assert.Equal("text/plain", httpRemoteOptions.DefaultContentType);
        Assert.Null(httpRemoteOptions.DefaultFileDownloadDirectory);
        Assert.Null(httpRemoteOptions.DeclarativeExtractors);
        Assert.Equal(LogLevel.Warning, httpRemoteOptions.ProfilerLogLevel);
        Assert.True(httpRemoteOptions.AllowAutoRedirect);
        Assert.Equal(50, httpRemoteOptions.MaximumAutomaticRedirections);
        Assert.Null(httpRemoteOptions.FallbackBaseAddress);
        Assert.Null(httpRemoteOptions.Configuration);
        Assert.NotNull(httpRemoteOptions.UrlParameterFormatter);
        Assert.Null(httpRemoteOptions.RequestBuilderConfigurator);
        Assert.NotNull(httpRemoteOptions.FallbackLogger);

#if NET11_0_OR_GREATER
        Assert.False(HttpRemoteOptions._logColorEnabled);
        Assert.False(httpRemoteOptions.LogColorEnabled);
#else
        Assert.True(HttpRemoteOptions._logColorEnabled);
        Assert.True(httpRemoteOptions.LogColorEnabled);
#endif

        Assert.True(HttpRemoteOptions.JsonSerializerOptionsDefault.PropertyNameCaseInsensitive);
        Assert.Equal(JsonNamingPolicy.CamelCase, HttpRemoteOptions.JsonSerializerOptionsDefault.PropertyNamingPolicy);
        Assert.Equal(JsonNumberHandling.AllowReadingFromString,
            HttpRemoteOptions.JsonSerializerOptionsDefault.NumberHandling);
        Assert.Equal(JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            HttpRemoteOptions.JsonSerializerOptionsDefault.Encoder);
        Assert.True(HttpRemoteOptions.JsonSerializerOptionsDefault.AllowTrailingCommas);
        Assert.Equal(6, HttpRemoteOptions.JsonSerializerOptionsDefault.Converters.Count);
        Assert.True(
            HttpRemoteOptions.JsonSerializerOptionsDefault.Converters[0] is
                FlexibleDateTimeConverter);
        Assert.True(
            HttpRemoteOptions.JsonSerializerOptionsDefault.Converters[1] is
                FlexibleDateTimeOffsetConverter);
        Assert.True(HttpRemoteOptions.JsonSerializerOptionsDefault.Converters[2] is StringJsonConverter);
        Assert.True(HttpRemoteOptions.JsonSerializerOptionsDefault.Converters[3] is FlexibleLongConverter);
        Assert.True(HttpRemoteOptions.JsonSerializerOptionsDefault.Converters[4] is FlexibleNullableLongConverter);
        Assert.True(HttpRemoteOptions.JsonSerializerOptionsDefault.Converters[5] is EnumJsonConverter);
        Assert.NotNull(HttpRemoteOptions.JsonSerializerOptionsDefault.TypeInfoResolver);

        Assert.NotNull(httpRemoteOptions.JsonSerializerOptions);
        Assert.NotEqual(HttpRemoteOptions.JsonSerializerOptionsDefault, httpRemoteOptions.JsonSerializerOptions);

        Assert.NotNull(httpRemoteOptions.PipelineHandlerTypes);
        Assert.Empty(httpRemoteOptions.PipelineHandlerTypes);
    }

    [Fact]
    public void SetLogColorEnabled_ReturnOK()
    {
        var httpRemoteOptions = new HttpRemoteOptions();
#if NET11_0_OR_GREATER
        Assert.False(HttpRemoteOptions._logColorEnabled);
        Assert.False(httpRemoteOptions.LogColorEnabled);
#else
        Assert.True(HttpRemoteOptions._logColorEnabled);
        Assert.True(httpRemoteOptions.LogColorEnabled);
#endif

        httpRemoteOptions.LogColorEnabled = false;
        Assert.False(HttpRemoteOptions._logColorEnabled);
        Assert.False(httpRemoteOptions.LogColorEnabled);
    }
}