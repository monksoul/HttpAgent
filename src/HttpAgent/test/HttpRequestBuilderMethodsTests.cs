// 版权归百小僧及百签科技（广东）有限公司所有。
// 
// 此源代码遵循位于源代码树根目录中的 LICENSE 文件的许可证。

using Microsoft.Net.Http.Headers;

namespace HttpAgent.Tests;

public class HttpRequestBuilderMethodsTests
{
    [Fact]
    public void SetTraceIdentifier_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.SetTraceIdentifier(null!); });

        Assert.Throws<ArgumentException>(() => { httpRequestBuilder.SetTraceIdentifier(string.Empty); });

        Assert.Throws<ArgumentException>(() => { httpRequestBuilder.SetTraceIdentifier(" "); });
    }

    [Fact]
    public void SetTraceIdentifier_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SetTraceIdentifier("furion");
        Assert.Equal("furion", httpRequestBuilder.TraceIdentifier);

        httpRequestBuilder.SetTraceIdentifier("furi on");
        Assert.Equal("furi on", httpRequestBuilder.TraceIdentifier);
    }

    [Fact]
    public void SetContentType_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.SetContentType(null!); });

        Assert.Throws<ArgumentException>(() => { httpRequestBuilder.SetContentType(string.Empty); });

        Assert.Throws<ArgumentException>(() => { httpRequestBuilder.SetContentType(" "); });

        Assert.Throws<FormatException>(() => { httpRequestBuilder.SetContentType("unknown"); });
    }

    [Fact]
    public void SetContentType_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SetContentType("text/plain");
        Assert.Equal("text/plain", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetContentType("text/html;charset=utf-8");
        Assert.Equal("text/html", httpRequestBuilder.ContentType);
        Assert.Equal(Encoding.UTF8, httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetContentType("text/html; charset=unicode");
        Assert.Equal("text/html", httpRequestBuilder.ContentType);
        Assert.Equal(Encoding.Unicode, httpRequestBuilder.ContentEncoding);
    }

    [Fact]
    public void SetContentEncoding_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.SetContentEncoding((Encoding)null!); });

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.SetContentEncoding((string)null!); });

        Assert.Throws<ArgumentException>(() => { httpRequestBuilder.SetContentEncoding(string.Empty); });

        Assert.Throws<ArgumentException>(() => { httpRequestBuilder.SetContentEncoding(" "); });

        Assert.Throws<ArgumentException>(() => { httpRequestBuilder.SetContentEncoding("gbk"); });
    }

    [Fact]
    public void SetContentEncoding_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SetContentEncoding(Encoding.UTF32);
        Assert.Equal(Encoding.UTF32, httpRequestBuilder.ContentEncoding);

        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        httpRequestBuilder.SetContentEncoding("gbk");
        Assert.Equal("gb2312", httpRequestBuilder.ContentEncoding?.WebName);

        httpRequestBuilder.SetContentEncoding("gb2312");
        Assert.Equal("gb2312", httpRequestBuilder.ContentEncoding?.WebName);
    }

    [Fact]
    public void SetJsonContent_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        try
        {
            httpRequestBuilder.SetJsonContent("{\"id\":1,\"name\":\"furion\"");
        }
        catch (Exception e)
        {
            Assert.Equal("JsonReaderException", e.GetType().Name);
        }
    }

    [Fact]
    public void SetJsonContent_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetJsonContent(null);
        Assert.Null(httpRequestBuilder.RawContent);
        Assert.Equal("application/json", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetJsonContent(new { id = 1, name = "furion" });
        Assert.NotNull(httpRequestBuilder.RawContent);
        Assert.Equal("application/json", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetJsonContent("{\"id\":1,\"name\":\"furion\"}");
        Assert.NotNull(httpRequestBuilder.RawContent);
        Assert.Equal("application/json", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);
        Assert.True(httpRequestBuilder.RawContent is JsonElement);
        Assert.Null(httpRequestBuilder.Disposables);

        httpRequestBuilder.SetJsonContent(new { Id = 1, Name = "furion" },
            jsonSerializerOptions: new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        Assert.NotNull(httpRequestBuilder.RawContent);
        Assert.Equal("{\"id\":1,\"name\":\"furion\"}", httpRequestBuilder.RawContent);
        Assert.Equal("application/json", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);
    }

    [Fact]
    public void SetJsonContentWithoutValidation_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetJsonContentWithoutValidation(null);
        Assert.Null(httpRequestBuilder.RawContent);
        Assert.Equal("application/json", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetJsonContentWithoutValidation("eyJpZCI6MSwibmFtZSI6IkZ1cmlvbiJ9");
        Assert.Equal("eyJpZCI6MSwibmFtZSI6IkZ1cmlvbiJ9", httpRequestBuilder.RawContent);
        Assert.Equal("application/json", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetJsonContentWithoutValidation("eyJpZCI6MSwibmFtZSI6IkZ1cmlvbiJ9",
            contentType: "application/json-patch+json");
        Assert.Equal("eyJpZCI6MSwibmFtZSI6IkZ1cmlvbiJ9", httpRequestBuilder.RawContent);
        Assert.Equal("application/json-patch+json", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);
    }

    [Fact]
    public void SetHtmlContent_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetHtmlContent(null);
        Assert.Null(httpRequestBuilder.RawContent);
        Assert.Equal("text/html", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetHtmlContent("<html><head></head><body></body></html>");
        Assert.Equal("<html><head></head><body></body></html>", httpRequestBuilder.RawContent);
        Assert.Equal("text/html", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetHtmlContent("<?xml version=\"1.0\" encoding=\"UTF-8\"?>",
            contentType: "application/soap+xml");
        Assert.Equal("<?xml version=\"1.0\" encoding=\"UTF-8\"?>", httpRequestBuilder.RawContent);
        Assert.Equal("application/soap+xml", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);
    }

    [Fact]
    public void SetXmlContent_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetXmlContent(null);
        Assert.Null(httpRequestBuilder.RawContent);
        Assert.Equal("text/xml", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetXmlContent("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        Assert.Equal("<?xml version=\"1.0\" encoding=\"UTF-8\"?>", httpRequestBuilder.RawContent);
        Assert.Equal("text/xml", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetXmlContent("<?xml version=\"1.0\" encoding=\"UTF-8\"?>",
            contentType: "application/soap+xml");
        Assert.Equal("<?xml version=\"1.0\" encoding=\"UTF-8\"?>", httpRequestBuilder.RawContent);
        Assert.Equal("application/soap+xml", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);
    }

    [Fact]
    public void SetTextContent_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetTextContent(null);
        Assert.Null(httpRequestBuilder.RawContent);
        Assert.Equal("text/plain", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetTextContent("furion");
        Assert.Equal("furion", httpRequestBuilder.RawContent);
        Assert.Equal("text/plain", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetTextContent("{\"id\":1,\"name\":\"Furion\"}",
            contentType: "application/json");
        Assert.Equal("{\"id\":1,\"name\":\"Furion\"}", httpRequestBuilder.RawContent);
        Assert.Equal("application/json", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);
    }

    [Fact]
    public void SetRawStringContent_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Post, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.SetRawStringContent(null!));
    }

    [Fact]
    public void SetRawStringContent_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Post, new Uri("http://localhost"));

        httpRequestBuilder.SetRawStringContent("furion");
        Assert.Equal("\"furion\"", httpRequestBuilder.RawContent);
        Assert.Null(httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetRawStringContent(string.Empty, "application/json");
        Assert.Equal("\"\"", httpRequestBuilder.RawContent);
        Assert.Equal("application/json", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetRawStringContent("furion", "text/plain");
        Assert.Equal("\"furion\"", httpRequestBuilder.RawContent);
        Assert.Equal("text/plain", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);
    }

    [Fact]
    public void SetFormUrlEncodedContent_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetFormUrlEncodedContent(null);
        Assert.Null(httpRequestBuilder.RawContent);
        Assert.Equal("application/x-www-form-urlencoded", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetFormUrlEncodedContent(new { id = 1, name = "furion" });
        Assert.NotNull(httpRequestBuilder.RawContent);
        Assert.Equal("application/x-www-form-urlencoded", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);
        Assert.Null(httpRequestBuilder.HttpContentProcessorProviders);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder2.SetFormUrlEncodedContent(new { id = 1, name = "furion" }, useStringContent: true);
        Assert.NotNull(httpRequestBuilder2.HttpContentProcessorProviders);
        Assert.Single(httpRequestBuilder2.HttpContentProcessorProviders);
        var stringContentForFormUrlEncodedContentProcessor =
            httpRequestBuilder2.HttpContentProcessorProviders[0].Invoke().First() as
                StringContentForFormUrlEncodedContentProcessor;
        Assert.NotNull(stringContentForFormUrlEncodedContentProcessor);
        Assert.True(stringContentForFormUrlEncodedContentProcessor.UrlEncode);

        var httpRequestBuilder3 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder3.SetFormUrlEncodedContent(new { id = 1, name = "中文" }, urlEncode: false);
        Assert.NotNull(httpRequestBuilder3.HttpContentProcessorProviders);
        Assert.Single(httpRequestBuilder3.HttpContentProcessorProviders);
        var stringContentForFormUrlEncodedContentProcessor2 =
            httpRequestBuilder3.HttpContentProcessorProviders[0].Invoke().First() as
                StringContentForFormUrlEncodedContentProcessor;
        Assert.NotNull(stringContentForFormUrlEncodedContentProcessor2);
        Assert.False(stringContentForFormUrlEncodedContentProcessor2.UrlEncode);

        var httpRequestBuilder4 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder4.SetFormUrlEncodedContent(new { id = 1, name = "中文" }, useStringContent: true,
            urlEncode: false);
        Assert.NotNull(httpRequestBuilder4.HttpContentProcessorProviders);
        Assert.Single(httpRequestBuilder4.HttpContentProcessorProviders);
        var stringContentForFormUrlEncodedContentProcessor3 =
            httpRequestBuilder3.HttpContentProcessorProviders[0].Invoke().First() as
                StringContentForFormUrlEncodedContentProcessor;
        Assert.NotNull(stringContentForFormUrlEncodedContentProcessor3);
        Assert.False(stringContentForFormUrlEncodedContentProcessor3.UrlEncode);
    }

    [Fact]
    public void SetFileContent_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.SetFileContent(null!));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.SetFileContent(string.Empty));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.SetFileContent(" "));
    }

    [Fact]
    public void SetFileContent_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        var filePath = Path.Combine(AppContext.BaseDirectory, "test.txt");
        httpRequestBuilder.SetFileContent(filePath);

        Assert.NotNull(httpRequestBuilder.RawContent);
        Assert.Equal("text/plain", httpRequestBuilder.ContentType);
        Assert.True(httpRequestBuilder.RawContent is FileStream);
        Assert.NotNull(httpRequestBuilder.Disposables);
        Assert.Single(httpRequestBuilder.Disposables);
        Assert.Same(httpRequestBuilder.Disposables.First(), httpRequestBuilder.RawContent);
        Assert.NotNull(httpRequestBuilder.ContentHeaders);
        Assert.Equal("attachment; filename=\"test.txt\"",
            httpRequestBuilder.ContentHeaders[HeaderNames.ContentDisposition].FirstOrDefault());

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder2.SetFileContent("https://furion.net/img/logo.png");

        Assert.NotNull(httpRequestBuilder2.RawContent);
        Assert.Equal("image/png", httpRequestBuilder2.ContentType);
        Assert.Contains("ContentLengthReadStream", httpRequestBuilder2.RawContent.GetType().FullName);
        Assert.NotNull(httpRequestBuilder2.Disposables);
        Assert.Single(httpRequestBuilder2.Disposables);
        Assert.Same(httpRequestBuilder2.Disposables.First(), httpRequestBuilder2.RawContent);
        Assert.NotNull(httpRequestBuilder2.ContentHeaders);
        Assert.Equal("attachment; filename=\"logo.png\"",
            httpRequestBuilder2.ContentHeaders[HeaderNames.ContentDisposition].FirstOrDefault());
    }

    [Fact]
    public void SetStreamContent_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.SetStreamContent(null!));
    }

    [Fact]
    public void SetStreamContent_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SetStreamContent(File.OpenRead(Path.Combine(AppContext.BaseDirectory, "test.txt")),
            "test.txt");

        Assert.NotNull(httpRequestBuilder.RawContent);
        Assert.Equal("text/plain", httpRequestBuilder.ContentType);
        Assert.True(httpRequestBuilder.RawContent is FileStream);
        Assert.NotNull(httpRequestBuilder.Disposables);
        Assert.Single(httpRequestBuilder.Disposables);
        Assert.Same(httpRequestBuilder.Disposables.First(), httpRequestBuilder.RawContent);
        Assert.NotNull(httpRequestBuilder.ContentHeaders);
        Assert.Equal("attachment; filename=\"test.txt\"",
            httpRequestBuilder.ContentHeaders[HeaderNames.ContentDisposition].FirstOrDefault());
    }

    [Fact]
    public void SetMcpContent_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.SetMcpContent(null!, null!));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.SetMcpContent(string.Empty, null!));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.SetMcpContent(" ", null!));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.SetMcpContent("mcptools", null!));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.SetMcpContent("mcptools", new McpMessageData()));
        Assert.Throws<ArgumentNullException>(() =>
            httpRequestBuilder.SetMcpContent("mcptools", new McpMessageData(null!)));
        Assert.Throws<ArgumentException>(() =>
            httpRequestBuilder.SetMcpContent("mcptools", new McpMessageData(string.Empty)));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.SetMcpContent("mcptools", new McpMessageData(" ")));
    }

    [Fact]
    public void SetMcpContent_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SetMcpContent("mcptools", new McpMessageData("list"));

        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Equal(4, httpRequestBuilder.Headers.Count);
        Assert.Equal("mcptools", httpRequestBuilder.Headers["Mcp-Name"].FirstOrDefault());
        Assert.Equal("2026-07-28", httpRequestBuilder.Headers["MCP-Protocol-Version"].FirstOrDefault());
        Assert.Equal("list", httpRequestBuilder.Headers["Mcp-Method"].FirstOrDefault());
        Assert.Equal("application/json, text/event-stream", httpRequestBuilder.Headers["Accept"].FirstOrDefault());
        Assert.NotNull(httpRequestBuilder.RawContent);
        Assert.Equal("{\"jsonrpc\":\"2.0\",\"id\":1,\"method\":\"list\",\"params\":null}",
            httpRequestBuilder.RawContent.ToJsonString());
        Assert.Equal("application/json", httpRequestBuilder.ContentType);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder2.SetMcpContent("mcptools", new McpMessageData("list", new { data = "furion" }));
        Assert.NotNull(httpRequestBuilder2.RawContent);
        Assert.Equal("{\"jsonrpc\":\"2.0\",\"id\":2,\"method\":\"list\",\"params\":{\"data\":\"furion\"}}",
            httpRequestBuilder2.RawContent.ToJsonString());

        var httpRequestBuilder3 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder3.SetMcpContent("mcptools", "list", new { data = "furion" });
        Assert.NotNull(httpRequestBuilder3.RawContent);
        Assert.Equal("{\"jsonrpc\":\"2.0\",\"id\":3,\"method\":\"list\",\"params\":{\"data\":\"furion\"}}",
            httpRequestBuilder3.RawContent.ToJsonString());
    }

    [Fact]
    public void SetContent_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<FormatException>(() => { httpRequestBuilder.SetContent(null, "unknown"); });

        var exception =
            Assert.Throws<NotSupportedException>(() =>
                httpRequestBuilder.SetContent(new { }, "multipart/form-data"));
        Assert.Equal(
            "The method does not support setting the request content type to `multipart/form-data`. Please use the `SetMultipartContent` method instead. If you are using an HTTP declarative requests, define the parameter with the `Action<HttpMultipartFormDataBuilder>` type or annotate the parameter with the `MultipartAttribute`.",
            exception.Message);
    }

    [Fact]
    public void SetContent_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetContent(null);
        Assert.Null(httpRequestBuilder.RawContent);
        Assert.Null(httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetContent("furion", "text/plain");
        Assert.Equal("furion", httpRequestBuilder.RawContent);
        Assert.Equal("text/plain", httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetContent("furion", "text/plain", Encoding.UTF32);
        Assert.Equal("furion", httpRequestBuilder.RawContent);
        Assert.Equal("text/plain", httpRequestBuilder.ContentType);
        Assert.Equal(Encoding.UTF32, httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetContent("furion", "text/plain;charset=unicode");
        Assert.Equal("furion", httpRequestBuilder.RawContent);
        Assert.Equal("text/plain", httpRequestBuilder.ContentType);
        Assert.Equal(Encoding.Unicode, httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetContent(new MultipartContent(), "multipart/form-data");
        Assert.True(httpRequestBuilder.RawContent is MultipartContent);
        Assert.Equal("multipart/form-data", httpRequestBuilder.ContentType);
        Assert.Equal(Encoding.Unicode, httpRequestBuilder.ContentEncoding);

        httpRequestBuilder.SetContent(new MemoryStream());
        Assert.Null(httpRequestBuilder.Disposables);

        httpRequestBuilder.SetContent(new MemoryStream(), disposeResourcesOnRequestCompletion: true);
        Assert.NotNull(httpRequestBuilder.Disposables);
        Assert.Single(httpRequestBuilder.Disposables);
    }

    [Fact]
    public void AppendContent_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.AppendContent(null);
        Assert.Null(httpRequestBuilder.RawContent);

        httpRequestBuilder.AppendContent(new { });
        Assert.Null(httpRequestBuilder.RawContent);

        httpRequestBuilder.SetContent("id=1");
        httpRequestBuilder.AppendContent("name=furion");
        Assert.Equal("id=1&name=furion", httpRequestBuilder.RawContent);

        httpRequestBuilder.SetContent(new Dictionary<string, object?> { { "id", 1 } });
        httpRequestBuilder.AppendContent(new Dictionary<string, object?> { { "name", "furion" } });
        var dic = httpRequestBuilder.RawContent as Dictionary<string, object?>;
        Assert.NotNull(dic);
        Assert.Equal(2, dic.Count);
        Assert.Equal("furion", dic["name"]);
    }

    [Fact]
    public void RemoveContent_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.RemoveContent();

        Assert.Null(httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);
        Assert.Null(httpRequestBuilder.RawContent);
        Assert.Null(httpRequestBuilder.MultipartFormDataBuilder);
        Assert.False(httpRequestBuilder.OmitContentType);
        Assert.Null(httpRequestBuilder.Disposables);

        httpRequestBuilder.SetContent(new MemoryStream(), MediaTypeNames.Application.Octet, Encoding.UTF8, true);
        httpRequestBuilder.RemoveContent();
        Assert.Null(httpRequestBuilder.ContentType);
        Assert.Null(httpRequestBuilder.ContentEncoding);
        Assert.Null(httpRequestBuilder.RawContent);
        Assert.Null(httpRequestBuilder.MultipartFormDataBuilder);
        Assert.False(httpRequestBuilder.OmitContentType);
        Assert.NotNull(httpRequestBuilder.Disposables);
        Assert.Empty(httpRequestBuilder.Disposables);
    }

    [Fact]
    public void SetMultipartContent_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() =>
        {
            httpRequestBuilder.SetMultipartContent((Action<HttpMultipartFormDataBuilder>)null!);
        });

        Assert.Throws<ArgumentNullException>(() =>
        {
            httpRequestBuilder.SetMultipartContent((HttpMultipartFormDataBuilder)null!);
        });
    }

    [Fact]
    public void SetMultipartContent_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetMultipartContent(builder => { builder.AddFormItem(new { }, "name"); });
        Assert.NotNull(httpRequestBuilder.MultipartFormDataBuilder);
        Assert.True(httpRequestBuilder.MultipartFormDataBuilder.OmitContentType);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder2.SetMultipartContent(
            new HttpMultipartFormDataBuilder(httpRequestBuilder2).AddFormItem(new { }, "name"));
        Assert.NotNull(httpRequestBuilder2.MultipartFormDataBuilder);
        Assert.True(httpRequestBuilder2.MultipartFormDataBuilder.OmitContentType);

        var httpRequestBuilder3 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder3.SetMultipartContent(builder => { builder.AddFormItem(new { }, "name"); }, false);
        Assert.NotNull(httpRequestBuilder3.MultipartFormDataBuilder);
        Assert.False(httpRequestBuilder3.MultipartFormDataBuilder.OmitContentType);
    }

    [Fact]
    public void WithMultipart_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithMultipart(null!));
    }

    [Fact]
    public void WithMultipart_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.WithMultipart(_ => { });
        Assert.Null(httpRequestBuilder.MultipartFormDataBuilder);

        httpRequestBuilder.SetMultipartContent(_ => { }).WithMultipart(u => u.AddJson("{}", "name"));
        Assert.NotNull(httpRequestBuilder.MultipartFormDataBuilder);
        Assert.Single(httpRequestBuilder.MultipartFormDataBuilder._partContents);

        httpRequestBuilder.WithMultipart(u => u.AddText("furion", "txt"));
        Assert.Equal(2, httpRequestBuilder.MultipartFormDataBuilder._partContents.Count);
    }

    [Fact]
    public void WithHeader_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithHeader(null!, null));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.WithHeader(string.Empty, null));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.WithHeader(" ", null));
    }

    [Fact]
    public void WithHeader_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.WithHeader("id", 10).WithHeader("name", "furion");
        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Equal(2, httpRequestBuilder.Headers.Count);
        Assert.Equal("10", httpRequestBuilder.Headers["id"].First());
        Assert.Equal("furion", httpRequestBuilder.Headers["name"].First());

        httpRequestBuilder.Headers.Clear();

        httpRequestBuilder.WithHeader("name", "furi on");
        Assert.Equal("furi on", httpRequestBuilder.Headers["name"].First());

        httpRequestBuilder.Headers.Clear();

        httpRequestBuilder.WithHeader("name", "furi on", true);
        Assert.Equal("furi%20on", httpRequestBuilder.Headers["name"].First());

        httpRequestBuilder.Headers.Clear();

        httpRequestBuilder.WithHeader("name", new[] { "furion", "age" });
        Assert.Equal(["furion", "age"], httpRequestBuilder.Headers["name"]);

        httpRequestBuilder.WithHeader("date", DateTime.Parse("2026-07-01 12:30:00"), format: "yyyy-MM-dd");
        Assert.Equal("2026-07-01", httpRequestBuilder.Headers["date"].First());

        httpRequestBuilder.WithHeader("framework: Furion");
        Assert.Equal("Furion", httpRequestBuilder.Headers["framework"].First());
    }

    [Fact]
    public void WithHeaders_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.WithHeaders(null!); });

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.WithHeaders((object)null!); });
    }

    [Fact]
    public void WithHeaders_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.WithHeaders(new Dictionary<string, object?> { ["id"] = 10, ["name"] = "furion" });
        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Equal(2, httpRequestBuilder.Headers.Count);
        Assert.Equal("10", httpRequestBuilder.Headers["id"].First());
        Assert.Equal("furion", httpRequestBuilder.Headers["name"].First());

        httpRequestBuilder.Headers.Clear();

        httpRequestBuilder.WithHeaders(new { id = 10, name = "furion" });
        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Equal(2, httpRequestBuilder.Headers.Count);
        Assert.Equal("10", httpRequestBuilder.Headers["id"].First());
        Assert.Equal("furion", httpRequestBuilder.Headers["name"].First());

        httpRequestBuilder.WithHeaders(new { age = 30 });
        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Equal(3, httpRequestBuilder.Headers.Count);
        Assert.Equal("10", httpRequestBuilder.Headers["id"].First());
        Assert.Equal("furion", httpRequestBuilder.Headers["name"].First());
        Assert.Equal("30", httpRequestBuilder.Headers["age"].First());

        httpRequestBuilder.Headers.Clear();

        httpRequestBuilder.WithHeaders(new { name = "furi on" });
        Assert.Equal("furi on", httpRequestBuilder.Headers["name"].First());

        httpRequestBuilder.Headers.Clear();

        httpRequestBuilder.WithHeaders(new { name = "furi on" }, true);
        Assert.Equal("furi%20on", httpRequestBuilder.Headers["name"].First());

        httpRequestBuilder.Headers.Clear();

        var dateNow = new DateTime(2024, 08, 30, 23, 59, 59, 999, DateTimeKind.Local);
        httpRequestBuilder.WithHeaders(new { date = dateNow });
        Assert.Equal("2024-08-30T23:59:59.9990000+08:00", httpRequestBuilder.Headers["date"].First());

        httpRequestBuilder.Headers.Clear();

        httpRequestBuilder.WithHeaders(new Dictionary<string, object?> { { "name", new[] { "furion", "age" } } });
        Assert.Equal(["furion", "age"], httpRequestBuilder.Headers["name"]);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder2.WithHeaders(new { name = "furion" });
        Assert.Equal("furion", httpRequestBuilder2.Headers!["name"].First());
        Assert.Equal("furion", httpRequestBuilder2.Headers!["Name"].First());

        var httpRequestBuilder3 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder3.WithHeaders(new { name = "furion" }).WithHeaders(new { id = 10, name = "furion2" });
        Assert.Equal("10", httpRequestBuilder3.Headers!["id"].First());
        Assert.Equal(2, httpRequestBuilder3.Headers!["name"].Count);
        Assert.Equal("furion", httpRequestBuilder3.Headers!["name"].First());
        Assert.Equal("furion2", httpRequestBuilder3.Headers!["name"].Last());

        var httpRequestBuilder4 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder4.WithHeaders(new { name = "furion" }).WithHeader("Content-Type", "application/json");
        Assert.NotNull(httpRequestBuilder4.Headers);
        Assert.Single(httpRequestBuilder4.Headers);
        Assert.NotNull(httpRequestBuilder4.ContentHeaders);
        Assert.Single(httpRequestBuilder4.ContentHeaders);
        Assert.Equal("furion", httpRequestBuilder4.Headers["name"].First());
        Assert.Equal("application/json", httpRequestBuilder4.ContentHeaders["Content-Type"].Last());
    }

    [Fact]
    public void RemoveHeaders_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.RemoveHeaders((string[])null!));
    }

    [Fact]
    public void RemoveHeaders_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.RemoveHeaders(null!, string.Empty, " ");

        Assert.NotNull(httpRequestBuilder.HeadersToRemove);
        Assert.Empty(httpRequestBuilder.HeadersToRemove);

        httpRequestBuilder.RemoveHeaders("Set-Cookie");
        httpRequestBuilder.RemoveHeaders("set-cookie");
        Assert.Single(httpRequestBuilder.HeadersToRemove);
    }

    [Fact]
    public void SetFragment_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.SetFragment(null!); });

        Assert.Throws<ArgumentException>(() => { httpRequestBuilder.SetFragment(string.Empty); });

        Assert.Throws<ArgumentException>(() => { httpRequestBuilder.SetFragment(" "); });
    }

    [Fact]
    public void SetFragment_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetFragment("furion");
        Assert.Equal("furion", httpRequestBuilder.Fragment);

        httpRequestBuilder.SetFragment("furi on");
        Assert.Equal("furi on", httpRequestBuilder.Fragment);
    }

    [Fact]
    public void WithPathSegment_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Null(httpRequestBuilder.PathParameters);

        httpRequestBuilder.WithPathSegment("furion").WithPathSegment("dotnet");
        Assert.NotNull(httpRequestBuilder.PathSegments);
        Assert.Equal(["furion", "dotnet"], httpRequestBuilder.PathSegments);

        httpRequestBuilder.WithPathSegment("fur ion");
        Assert.Equal(["furion", "dotnet", "fur ion"], httpRequestBuilder.PathSegments);
    }

    [Fact]
    public void WithPathSegments_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithPathSegments(null!));
    }

    [Fact]
    public void WithPathSegments_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Null(httpRequestBuilder.PathParameters);

        httpRequestBuilder.WithPathSegments(["furion", "dotnet"]);
        Assert.NotNull(httpRequestBuilder.PathSegments);
        Assert.Equal(["furion", "dotnet"], httpRequestBuilder.PathSegments);

        httpRequestBuilder.WithPathSegments(["fur ion", "dot net"]);
        Assert.Equal(["furion", "dotnet", "fur ion", "dot net"], httpRequestBuilder.PathSegments);
    }

    [Fact]
    public void RemovePathSegments_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.RemovePathSegments(null!));
    }

    [Fact]
    public void RemovePathSegments_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.RemovePathSegments(null!, string.Empty, " ");

        Assert.NotNull(httpRequestBuilder.PathSegmentsToRemove);
        Assert.Empty(httpRequestBuilder.PathSegmentsToRemove);

        httpRequestBuilder.RemovePathSegments("name");
        httpRequestBuilder.RemovePathSegments("name");
        Assert.Single(httpRequestBuilder.PathSegmentsToRemove);
    }

    [Fact]
    public void WithQueryParameter_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithQueryParameter(null!, (object?)null));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.WithQueryParameter(string.Empty, (object?)null));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.WithQueryParameter(" ", (object?)null));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithQueryParameter(null!, (Func<object?>)null!));
        Assert.Throws<ArgumentNullException>(() =>
            httpRequestBuilder.WithQueryParameter(null!, (Func<UrlFormattingContext, object?>)null!));
    }

    [Fact]
    public void WithQueryParameter_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.WithQueryParameter("id", 10).WithQueryParameter("name", "furion");
        Assert.NotNull(httpRequestBuilder.QueryParameters);
        Assert.Equal(2, httpRequestBuilder.QueryParameters.Count);
        Assert.Equal(10, httpRequestBuilder.QueryParameters["id"].First());
        Assert.Equal("furion", httpRequestBuilder.QueryParameters["name"].First());

        httpRequestBuilder.QueryParameters.Clear();

        httpRequestBuilder.WithQueryParameter("name", "furi on");
        Assert.Equal("furi on", httpRequestBuilder.QueryParameters["name"].First());

        httpRequestBuilder.QueryParameters.Clear();

        httpRequestBuilder.WithQueryParameter("name", "furi on", true);
        Assert.Equal("furi on", httpRequestBuilder.QueryParameters["name"].First());

        httpRequestBuilder.QueryParameters.Clear();

        httpRequestBuilder.WithQueryParameter("name", new[] { "furion", "age" });
        Assert.Equal(["furion", "age"], httpRequestBuilder.QueryParameters["name"]);

        httpRequestBuilder.QueryParameters.Clear();

        httpRequestBuilder.WithQueryParameter("name", () => "furion");
        Assert.Single(httpRequestBuilder.QueryParameters);
        var valueProvider = httpRequestBuilder.QueryParameters["name"].First() as Func<object?>;
        Assert.NotNull(valueProvider);
        Assert.Equal("furion", valueProvider());

        httpRequestBuilder.QueryParameters.Clear();

        httpRequestBuilder.WithQueryParameter("name", context => "furion_" + context.Key);
        Assert.Single(httpRequestBuilder.QueryParameters);
        var valueProvider2 = httpRequestBuilder.QueryParameters["name"].First() as Func<UrlFormattingContext, object?>;
        Assert.NotNull(valueProvider2);
        Assert.Equal("furion_name", valueProvider2(new UrlFormattingContext("name", null)));

        httpRequestBuilder.QueryParameters.Clear();

        httpRequestBuilder.WithQueryParameter("name", (object?)null);
        Assert.Null(httpRequestBuilder.QueryParameters["name"].First());

        httpRequestBuilder.WithQueryParameter("date", DateTime.Parse("2026-07-01 12:30:00"), format: "yyyy-MM-dd");
        Assert.Equal("2026-07-01", httpRequestBuilder.QueryParameters["date"].First());
    }

    [Fact]
    public void WithQueryParameters_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.WithQueryParameters(null!); });

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.WithQueryParameters((object)null!); });
    }

    [Fact]
    public void WithQueryParameters_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.WithQueryParameters(new Dictionary<string, object?> { ["id"] = 10, ["name"] = "furion" });
        Assert.NotNull(httpRequestBuilder.QueryParameters);
        Assert.Equal(2, httpRequestBuilder.QueryParameters.Count);
        Assert.Equal(10, httpRequestBuilder.QueryParameters["id"].First());
        Assert.Equal("furion", httpRequestBuilder.QueryParameters["name"].First());

        httpRequestBuilder.QueryParameters.Clear();

        httpRequestBuilder.WithQueryParameters(new { id = 10, name = "furion" });
        Assert.NotNull(httpRequestBuilder.QueryParameters);
        Assert.Equal(2, httpRequestBuilder.QueryParameters.Count);
        Assert.Equal(10, httpRequestBuilder.QueryParameters["id"].First());
        Assert.Equal("furion", httpRequestBuilder.QueryParameters["name"].First());

        httpRequestBuilder.WithQueryParameters(new { age = 30 });
        Assert.NotNull(httpRequestBuilder.QueryParameters);
        Assert.Equal(3, httpRequestBuilder.QueryParameters.Count);
        Assert.Equal(10, httpRequestBuilder.QueryParameters["id"].First());
        Assert.Equal("furion", httpRequestBuilder.QueryParameters["name"].First());
        Assert.Equal(30, httpRequestBuilder.QueryParameters["age"].First());

        httpRequestBuilder.QueryParameters.Clear();

        httpRequestBuilder.WithQueryParameters(new { name = "furi on" });
        Assert.Equal("furi on", httpRequestBuilder.QueryParameters["name"].First());

        httpRequestBuilder.QueryParameters.Clear();

        var dateNow = new DateTime(2024, 08, 30, 23, 59, 59, 999, DateTimeKind.Local);
        httpRequestBuilder.WithQueryParameters(new { date = dateNow });
        Assert.Equal("2024-08-30T23:59:59.9990000+08:00",
            httpRequestBuilder.QueryParameters["date"].First()?.ToInvariantCultureString());

        httpRequestBuilder.QueryParameters.Clear();

        httpRequestBuilder.WithQueryParameters(
            new Dictionary<string, object?> { { "name", new[] { "furion", "age" } } });
        Assert.Equal(["furion", "age"], httpRequestBuilder.QueryParameters["name"]);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder2.WithQueryParameters(new { name = "furion" });
        Assert.Equal("furion", httpRequestBuilder2.QueryParameters!["name"].First());
        Assert.Equal("furion", httpRequestBuilder2.QueryParameters!["Name"].First());

        var httpRequestBuilder3 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder3.WithQueryParameters(new { name = "furion" })
            .WithQueryParameters(new { id = 10, name = "furion2" });
        Assert.Equal(10, httpRequestBuilder3.QueryParameters!["id"].First());
        Assert.Equal(2, httpRequestBuilder3.QueryParameters!["name"].Count);
        Assert.Equal("furion", httpRequestBuilder3.QueryParameters!["name"].First());
        Assert.Equal("furion2", httpRequestBuilder3.QueryParameters!["name"].Last());

        var httpRequestBuilder4 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder4.WithQueryParameters(new { name = "furion" })
            .WithQueryParameters(new { id = 10, name = "furion2" }, "user");
        Assert.Equal(10, httpRequestBuilder4.QueryParameters!["user.id"].First());
        Assert.Equal("furion2", httpRequestBuilder4.QueryParameters!["user.name"].First());
        Assert.Single(httpRequestBuilder4.QueryParameters!["name"]);
        Assert.Equal("furion", httpRequestBuilder4.QueryParameters!["name"].First());

        httpRequestBuilder4.WithQueryParameters(new Dictionary<string, object?> { { "expired", null } },
            ignoreNullValues: true);
        Assert.DoesNotContain(httpRequestBuilder4.QueryParameters, p => p.Key == "expired");

        httpRequestBuilder4.WithQueryParameters(new Dictionary<string, object?> { { "expired", null } },
            ignoreNullValues: false);
        Assert.Contains(httpRequestBuilder4.QueryParameters, p => p.Key == "expired");

        httpRequestBuilder4.WithQueryParameters(new Dictionary<string, object?> { { "replaceKey", "key" } },
            true);
        Assert.NotNull(httpRequestBuilder4.ReplacedQueryParameterKeys);
        Assert.Contains(httpRequestBuilder4.ReplacedQueryParameterKeys, p => p == "replaceKey");
    }

    [Fact]
    public void SetQueryParametersSorter_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Null(httpRequestBuilder.QueryParametersSorter);

        httpRequestBuilder.SetQueryParametersSorter(arr => arr);
        Assert.NotNull(httpRequestBuilder.QueryParametersSorter);

        httpRequestBuilder.SetQueryParametersSorter(null);
        Assert.Null(httpRequestBuilder.QueryParametersSorter);
    }

    [Fact]
    public void RemoveQueryParameters_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.RemoveQueryParameters(null!));
    }

    [Fact]
    public void RemoveQueryParameters_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.RemoveQueryParameters(null!, string.Empty, " ");

        Assert.NotNull(httpRequestBuilder.QueryParametersToRemove);
        Assert.Empty(httpRequestBuilder.QueryParametersToRemove);

        httpRequestBuilder.RemoveQueryParameters("name");
        httpRequestBuilder.RemoveQueryParameters("name");
        Assert.Single(httpRequestBuilder.QueryParametersToRemove);
    }

    [Fact]
    public void WithPathParameter_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithPathParameter(null!, null));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.WithPathParameter(string.Empty, null));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.WithPathParameter(" ", null));
    }

    [Fact]
    public void WithPathParameter_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.WithPathParameter("id", 10).WithPathParameter("name", "furion");
        Assert.NotNull(httpRequestBuilder.PathParameters);
        Assert.Equal(2, httpRequestBuilder.PathParameters.Count);
        Assert.Equal("10", httpRequestBuilder.PathParameters["id"]);
        Assert.Equal("furion", httpRequestBuilder.PathParameters["name"]);

        httpRequestBuilder.PathParameters.Clear();

        httpRequestBuilder.WithPathParameter("name", "furi on");
        Assert.Equal("furi on", httpRequestBuilder.PathParameters["name"]);
    }

    [Fact]
    public void WithPathParameters_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.WithPathParameters(null!); });

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.WithPathParameters((object)null!); });
    }

    [Fact]
    public void WithPathParameters_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.WithPathParameters(new Dictionary<string, object?> { ["id"] = 10, ["name"] = "furion" });
        Assert.NotNull(httpRequestBuilder.PathParameters);
        Assert.Equal(2, httpRequestBuilder.PathParameters.Count);
        Assert.Equal("10", httpRequestBuilder.PathParameters["id"]);
        Assert.Equal("furion", httpRequestBuilder.PathParameters["name"]);

        httpRequestBuilder.PathParameters.Clear();

        httpRequestBuilder.WithPathParameters(new { id = 10, name = "furion" });
        Assert.NotNull(httpRequestBuilder.PathParameters);
        Assert.Equal(2, httpRequestBuilder.PathParameters.Count);
        Assert.Equal("10", httpRequestBuilder.PathParameters["id"]);
        Assert.Equal("furion", httpRequestBuilder.PathParameters["name"]);

        httpRequestBuilder.WithPathParameters(new { age = 30 });
        Assert.NotNull(httpRequestBuilder.PathParameters);
        Assert.Equal(3, httpRequestBuilder.PathParameters.Count);
        Assert.Equal("10", httpRequestBuilder.PathParameters["id"]);
        Assert.Equal("furion", httpRequestBuilder.PathParameters["name"]);
        Assert.Equal("30", httpRequestBuilder.PathParameters["age"]);

        httpRequestBuilder.PathParameters.Clear();

        httpRequestBuilder.WithPathParameters(new { name = "furi on" });
        Assert.Equal("furi on", httpRequestBuilder.PathParameters["name"]);

        httpRequestBuilder.PathParameters.Clear();

        var dateNow = new DateTime(2024, 08, 30, 23, 59, 59, 999, DateTimeKind.Local);
        httpRequestBuilder.WithPathParameters(new { date = dateNow });
        Assert.Equal("2024-08-30T23:59:59.9990000+08:00", httpRequestBuilder.PathParameters["date"]);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder2.WithPathParameters(new { name = "furion" });
        Assert.Equal("furion", httpRequestBuilder2.PathParameters!["name"]);
        Assert.Equal("furion", httpRequestBuilder2.PathParameters!["Name"]);

        var httpRequestBuilder3 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder3.WithPathParameters(new { name = "furion" })
            .WithPathParameters(new { id = 10, name = "furion2" });
        Assert.Equal("10", httpRequestBuilder3.PathParameters!["id"]);
        Assert.Equal(2, httpRequestBuilder3.PathParameters.Count);
        Assert.Equal("furion2", httpRequestBuilder3.PathParameters!["name"]);

        var httpRequestBuilder4 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder4.WithPathParameters(null!, "model");
        Assert.NotNull(httpRequestBuilder4.ObjectPathParameters);
        Assert.Single(httpRequestBuilder4.ObjectPathParameters);
        Assert.Null(httpRequestBuilder4.ObjectPathParameters["model"]);
    }

    [Fact]
    public void WithObjectPathParameter_WithModelName_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.WithPathParameters(new ObjectModel(), "model");
        httpRequestBuilder.WithPathParameters(new ObjectModel(), "model");
        httpRequestBuilder.WithPathParameters(new ObjectModel(), "Model");

        Assert.NotNull(httpRequestBuilder.ObjectPathParameters);
        Assert.Single(httpRequestBuilder.ObjectPathParameters);
    }

    [Fact]
    public void WithCookie_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithCookie(null!));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.WithCookie(string.Empty));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.WithCookie(" "));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithCookie(null!, null));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.WithCookie(string.Empty, null));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.WithCookie(" ", null));
    }

    [Fact]
    public void WithCookie_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.WithCookie("id", 10).WithCookie("name", "furion");
        Assert.NotNull(httpRequestBuilder.Cookies);
        Assert.Equal(2, httpRequestBuilder.Cookies.Count);
        Assert.Equal("10", httpRequestBuilder.Cookies["id"]);
        Assert.Equal("furion", httpRequestBuilder.Cookies["name"]);

        httpRequestBuilder.Cookies.Clear();

        httpRequestBuilder.WithCookie("name", "furi on");
        Assert.Equal("furi on", httpRequestBuilder.Cookies["name"]);

        httpRequestBuilder.WithCookie("name", new[] { "monksoul", "furion" });
        Assert.Equal("monksoul,furion", httpRequestBuilder.Cookies["name"]);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder2.WithCookie("DeviceId=; ASP.NET_SessionId=dr1kcfupurtqpk42dzhwvsvq; CookieLastUName=sh");
        Assert.NotNull(httpRequestBuilder2.Cookies);
        Assert.Equal(3, httpRequestBuilder2.Cookies.Count);
        Assert.Equal(["DeviceId", "ASP.NET_SessionId", "CookieLastUName"], httpRequestBuilder2.Cookies.Keys);

        httpRequestBuilder.WithCookie("date", DateTime.Parse("2026-07-01 12:30:00"), "yyyy-MM-dd");
        Assert.Equal("2026-07-01", httpRequestBuilder.Cookies["date"]);
    }

    [Fact]
    public void WithCookies_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() =>
        {
            httpRequestBuilder.WithCookies((IDictionary<string, object?>?)null!);
        });

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.WithCookies((object)null!); });

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.WithCookies((string?)null!); });
    }

    [Fact]
    public void WithCookies_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.WithCookies(new Dictionary<string, object?> { ["id"] = 10, ["name"] = "furion" });
        Assert.NotNull(httpRequestBuilder.Cookies);
        Assert.Equal(2, httpRequestBuilder.Cookies.Count);
        Assert.Equal("10", httpRequestBuilder.Cookies["id"]);
        Assert.Equal("furion", httpRequestBuilder.Cookies["name"]);

        httpRequestBuilder.Cookies.Clear();

        httpRequestBuilder.WithCookies(new { id = 10, name = "furion" });
        Assert.NotNull(httpRequestBuilder.Cookies);
        Assert.Equal(2, httpRequestBuilder.Cookies.Count);
        Assert.Equal("10", httpRequestBuilder.Cookies["id"]);
        Assert.Equal("furion", httpRequestBuilder.Cookies["name"]);

        httpRequestBuilder.WithCookies(new { age = 30 });
        Assert.NotNull(httpRequestBuilder.Cookies);
        Assert.Equal(3, httpRequestBuilder.Cookies.Count);
        Assert.Equal("10", httpRequestBuilder.Cookies["id"]);
        Assert.Equal("furion", httpRequestBuilder.Cookies["name"]);
        Assert.Equal("30", httpRequestBuilder.Cookies["age"]);

        httpRequestBuilder.Cookies.Clear();

        httpRequestBuilder.WithCookies(new { name = "furi on" });
        Assert.Equal("furi on", httpRequestBuilder.Cookies["name"]);

        httpRequestBuilder.Cookies.Clear();

        var dateNow = new DateTime(2024, 08, 30, 23, 59, 59, 999, DateTimeKind.Local);
        httpRequestBuilder.WithCookies(new { date = dateNow });
        Assert.Equal("2024-08-30T23:59:59.9990000+08:00", httpRequestBuilder.Cookies["date"]);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder2.WithCookies(new { name = "furion" });
        Assert.Equal("furion", httpRequestBuilder2.Cookies!["name"]);
        Assert.Equal("furion", httpRequestBuilder2.Cookies!["Name"]);

        var httpRequestBuilder3 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder3.WithCookies(new { name = "furion" }).WithCookies(new { id = 10, name = "furion2" });
        Assert.Equal("10", httpRequestBuilder3.Cookies!["id"]);
        Assert.Equal(2, httpRequestBuilder3.Cookies.Count);
        Assert.Equal("furion2", httpRequestBuilder3.Cookies!["name"]);

        var httpRequestBuilder4 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder4.WithCookies(new KeyValuePair<string, object?>[]
        {
            new("name", "furion"), new("name", "monksoul"), new("id", "1")
        });
        Assert.Equal("1", httpRequestBuilder4.Cookies!["id"]);
        Assert.Equal("furion,monksoul", httpRequestBuilder4.Cookies!["name"]);

        var httpRequestBuilder5 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder5.WithCookies(new NameValueCollection
        {
            { "name", "furion" }, { "name", "monksoul" }, { "id", "1" }
        });
        Assert.Equal("1", httpRequestBuilder5.Cookies!["id"]);
        Assert.Equal("furion,monksoul", httpRequestBuilder5.Cookies!["name"]);

        var httpRequestBuilder6 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder6.WithCookies("DeviceId=; ASP.NET_SessionId=dr1kcfupurtqpk42dzhwvsvq; CookieLastUName=sh");
        Assert.NotNull(httpRequestBuilder6.Cookies);
        Assert.Equal(3, httpRequestBuilder6.Cookies.Count);
        Assert.Equal(["DeviceId", "ASP.NET_SessionId", "CookieLastUName"], httpRequestBuilder6.Cookies.Keys);
    }

    [Fact]
    public void RemoveCookies_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.RemoveCookies((string[])null!));
    }

    [Fact]
    public void RemoveCookies_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.RemoveCookies(null!, string.Empty, " ");

        Assert.NotNull(httpRequestBuilder.CookiesToRemove);
        Assert.Empty(httpRequestBuilder.CookiesToRemove);

        httpRequestBuilder.RemoveCookies("name");
        httpRequestBuilder.RemoveCookies("name");
        Assert.Single(httpRequestBuilder.CookiesToRemove);
    }

    [Fact]
    public void SetHttpClientName_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetHttpClientName("furion");
        Assert.Equal("furion", httpRequestBuilder.HttpClientName);

        httpRequestBuilder.SetHttpClientName(null);
        Assert.Null(httpRequestBuilder.HttpClientName);
    }

    [Fact]
    public void SetMaxResponseContentBufferSize_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        var exception = Assert.Throws<ArgumentException>(() => httpRequestBuilder.SetMaxResponseContentBufferSize(0));
        Assert.Equal(
            "Max response content buffer size must be greater than 0. (Parameter 'maxResponseContentBufferSize')",
            exception.Message);
    }

    [Fact]
    public void SetMaxResponseContentBufferSize_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetMaxResponseContentBufferSize(100);
        Assert.Equal(100, httpRequestBuilder.MaxResponseContentBufferSize);
    }

    [Fact]
    public void SetHttpClientProvider_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.SetHttpClientProvider(null!); });
    }

    [Fact]
    public void SetHttpClientProvider_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetHttpClientProvider(() => (new HttpClient(), null));
        Assert.NotNull(httpRequestBuilder.HttpClientProvider);

        httpRequestBuilder.SetHttpClientProvider(() => (new HttpClient(), _ => { }));
        Assert.NotNull(httpRequestBuilder.HttpClientProvider);

        httpRequestBuilder.SetHttpClientProvider(() => (null!, _ => { }));
        Assert.NotNull(httpRequestBuilder.HttpClientProvider);
    }

    [Fact]
    public void AddHttpContentProcessors_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.AddHttpContentProcessors(null!); });
    }

    [Fact]
    public void AddHttpContentProcessors_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.AddHttpContentProcessors(() => []);
        Assert.NotNull(httpRequestBuilder.HttpContentProcessorProviders);

        httpRequestBuilder.AddHttpContentProcessors(() => [new StringContentProcessor()]);
        Assert.NotNull(httpRequestBuilder.HttpContentProcessorProviders);

        httpRequestBuilder.AddHttpContentProcessors(() => [null!, new StringContentProcessor()]);
        Assert.NotNull(httpRequestBuilder.HttpContentProcessorProviders);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder2.AddHttpContentProcessors(() => [new StringContentProcessor()]);
        httpRequestBuilder2.AddHttpContentProcessors(() => [new StringContentProcessor()]);
        Assert.NotNull(httpRequestBuilder2.HttpContentProcessorProviders);
        Assert.Equal(2, httpRequestBuilder2.HttpContentProcessorProviders.Count);
    }

    [Fact]
    public void AddHttpContentConverters_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.AddHttpContentConverters(null!); });
    }

    [Fact]
    public void AddHttpContentConverters_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.AddHttpContentConverters(() => []);
        Assert.NotNull(httpRequestBuilder.HttpContentConverterProviders);

        httpRequestBuilder.AddHttpContentConverters(() =>
            [new StringContentConverter(), new ObjectContentConverter<int>()]);
        Assert.NotNull(httpRequestBuilder.HttpContentConverterProviders);

        httpRequestBuilder.AddHttpContentConverters(() => [null!, new StringContentConverter()]);
        Assert.NotNull(httpRequestBuilder.HttpContentConverterProviders);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder2.AddHttpContentConverters(() => [new StringContentConverter()]);
        httpRequestBuilder2.AddHttpContentConverters(() => [new StringContentConverter()]);
        Assert.NotNull(httpRequestBuilder2.HttpContentConverterProviders);
        Assert.Equal(2, httpRequestBuilder2.HttpContentConverterProviders.Count);
    }

    [Fact]
    public void SetOnPreSetContent_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.SetOnPreSetContent(null!); });
    }

    [Fact]
    public void SetOnPreSetContent_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetOnPreSetContent(_ => { });
        Assert.NotNull(httpRequestBuilder.OnPreSetContent);
    }

    [Fact]
    public void SetOnPreSetContent_Cascade_ReturnOK()
    {
        var i = 0;
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetOnPreSetContent(_ => { i++; }).SetOnPreSetContent(_ => { i++; });
        Assert.NotNull(httpRequestBuilder.OnPreSetContent);

        httpRequestBuilder.OnPreSetContent.Invoke(null!);
        Assert.Equal(2, i);
    }

    [Fact]
    public void SetOnPreSendRequest_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.SetOnPreSendRequest(null!); });
    }

    [Fact]
    public void SetOnPreSendRequest_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetOnPreSendRequest(_ => { });
        Assert.NotNull(httpRequestBuilder.OnPreSendRequest);
    }

    [Fact]
    public void SetOnPostReceiveResponse_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.SetOnPostReceiveResponse(null!); });
    }

    [Fact]
    public void SetOnPostReceiveResponse_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetOnPostReceiveResponse((_, _) => Task.CompletedTask);
        Assert.NotNull(httpRequestBuilder.OnPostReceiveResponse);
    }

    [Fact]
    public void SetOnRequestFailed_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => { httpRequestBuilder.SetOnRequestFailed(null!); });
    }

    [Fact]
    public void SetOnRequestFailed_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetOnRequestFailed((_, _) => { });
        Assert.NotNull(httpRequestBuilder.OnRequestFailed);
    }

    [Fact]
    public void EnsureSuccessStatusCode_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.False(httpRequestBuilder.EnsureSuccessStatusCodeEnabled);
        httpRequestBuilder.EnsureSuccessStatusCode();

        Assert.True(httpRequestBuilder.EnsureSuccessStatusCodeEnabled);

        httpRequestBuilder.EnsureSuccessStatusCode(false);
        Assert.False(httpRequestBuilder.EnsureSuccessStatusCodeEnabled);
        httpRequestBuilder.EnsureSuccessStatusCode(true);
        Assert.True(httpRequestBuilder.EnsureSuccessStatusCodeEnabled);
    }

    [Fact]
    public void AddBasicAuthentication_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.AddBasicAuthentication(null!, null!));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.AddBasicAuthentication(string.Empty, null!));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.AddBasicAuthentication(" ", null!));
    }

    [Fact]
    public void AddBasicAuthentication_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.AddBasicAuthentication("furion", "q1w2e3");
        var base64Credentials = Convert.ToBase64String("furion:q1w2e3"u8.ToArray());

        Assert.NotNull(httpRequestBuilder.AuthenticationHeader);
        Assert.Equal("Basic " + base64Credentials, httpRequestBuilder.AuthenticationHeader.ToString());
        Assert.Equal("Basic", httpRequestBuilder.AuthenticationHeader.Scheme);

        Assert.NotNull(httpRequestBuilder.Items);
        Assert.Equal("Basic", httpRequestBuilder.Items[Constants.INTERNAL_AUTH_SCHEME_KEY]);
        Assert.Equal("furion", httpRequestBuilder.Items[Constants.INTERNAL_AUTH_USERNAME_KEY]);
        Assert.Equal("q1w2e3", httpRequestBuilder.Items[Constants.INTERNAL_AUTH_PASSWORD_KEY]);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder2.AddBasicAuthentication("furion", null);
        var base64Credentials2 = Convert.ToBase64String("furion:"u8.ToArray());

        Assert.NotNull(httpRequestBuilder2.AuthenticationHeader);
        Assert.Equal("Basic " + base64Credentials2, httpRequestBuilder2.AuthenticationHeader.ToString());
        Assert.Equal("Basic", httpRequestBuilder2.AuthenticationHeader.Scheme);
    }

    [Fact]
    public void AddBearerAuthentication_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.AddBearerAuthentication(null!));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.AddBearerAuthentication(string.Empty));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.AddBearerAuthentication(" "));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.AddBearerAuthentication(null!, null!));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.AddBearerAuthentication(string.Empty, null!));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.AddBearerAuthentication(" ", null!));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.AddBearerAuthentication("x-token", null!));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.AddBearerAuthentication("x-token", string.Empty));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.AddBearerAuthentication("x-token", " "));
    }

    [Fact]
    public void AddBearerAuthentication_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.AddBearerAuthentication("token");

        Assert.NotNull(httpRequestBuilder.AuthenticationHeader);
        Assert.Equal("Bearer token", httpRequestBuilder.AuthenticationHeader.ToString());
        Assert.Equal("Bearer", httpRequestBuilder.AuthenticationHeader.Scheme);

        httpRequestBuilder.AddBearerAuthentication("x-token", "token");
        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.StartsWith("Bearer ", httpRequestBuilder.Headers["x-token"].First());
    }

    [Fact]
    public void AddDigestAuthentication_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.AddDigestAuthentication(null!, null!));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.AddDigestAuthentication(string.Empty, null!));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.AddDigestAuthentication(" ", null!));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.AddDigestAuthentication("furion", null!));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.AddDigestAuthentication("furion", string.Empty));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.AddDigestAuthentication("furion", " "));
    }

    [Fact]
    public void AddDigestAuthentication_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.AddDigestAuthentication("furion", "q1w2e3");

        Assert.Null(httpRequestBuilder.AuthenticationHeader);
        Assert.NotNull(httpRequestBuilder.Items);
        Assert.Equal("Digest", httpRequestBuilder.Items[Constants.INTERNAL_AUTH_SCHEME_KEY]);
        Assert.Equal("furion", httpRequestBuilder.Items[Constants.INTERNAL_AUTH_USERNAME_KEY]);
        Assert.Equal("q1w2e3", httpRequestBuilder.Items[Constants.INTERNAL_AUTH_PASSWORD_KEY]);
    }

    [Fact]
    public void AddAuthentication_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.AddAuthentication(null!));
    }

    [Fact]
    public void AddAuthentication_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.AddAuthentication(new AuthenticationHeaderValue("Bearer", "jwtbearer"));

        Assert.NotNull(httpRequestBuilder.AuthenticationHeader);
        Assert.Equal("Bearer jwtbearer", httpRequestBuilder.AuthenticationHeader.ToString());
        Assert.Equal("Bearer", httpRequestBuilder.AuthenticationHeader.Scheme);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder2.AddAuthentication("Bearer", "jwtbearer");

        Assert.NotNull(httpRequestBuilder2.AuthenticationHeader);
        Assert.Equal("Bearer jwtbearer", httpRequestBuilder2.AuthenticationHeader.ToString());
        Assert.Equal("Bearer", httpRequestBuilder2.AuthenticationHeader.Scheme);
    }

    [Fact]
    public void DisableCache_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.False(httpRequestBuilder.DisableCacheEnabled);
        httpRequestBuilder.DisableCache();

        Assert.True(httpRequestBuilder.DisableCacheEnabled);

        httpRequestBuilder.DisableCache(false);
        Assert.False(httpRequestBuilder.DisableCacheEnabled);
    }

    [Fact]
    public void UseHttpClientPool_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.False(httpRequestBuilder.HttpClientPoolingEnabled);
        httpRequestBuilder.UseHttpClientPool();

        Assert.True(httpRequestBuilder.HttpClientPoolingEnabled);
    }

    [Fact]
    public void SetEventHandler_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.SetEventHandler(null!));
        var exception = Assert.Throws<ArgumentException>(() =>
            httpRequestBuilder.SetEventHandler(typeof(NotImplementRequestEventHandler)));
        Assert.Equal(
            $"`{typeof(NotImplementRequestEventHandler)}` type is not assignable from `{typeof(IHttpRequestEventHandler)}`. (Parameter 'requestEventHandlerType')",
            exception.Message);
    }

    [Fact]
    public void SetEventHandler_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SetEventHandler(typeof(CustomRequestEventHandler));

        Assert.Equal(typeof(CustomRequestEventHandler), httpRequestBuilder.RequestEventHandlerType);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder2.SetEventHandler<CustomRequestEventHandler>();

        Assert.Equal(typeof(CustomRequestEventHandler), httpRequestBuilder2.RequestEventHandlerType);
    }

    [Fact]
    public void SetReferer_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SetReferer(null);

        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers);
        Assert.Null(httpRequestBuilder.Headers["Referer"].First());

        httpRequestBuilder.SetReferer("https://furion.net/");

        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers);
        Assert.Equal("https://furion.net/", httpRequestBuilder.Headers["Referer"].First());
    }

    [Fact]
    public void SetReferer_Duplicate_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SetReferer("https://furion.net/");
        httpRequestBuilder.SetReferer("https://baiqian.com/");

        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers["Referer"]);
        Assert.Equal("https://baiqian.com/", httpRequestBuilder.Headers["Referer"].First());
    }

    [Fact]
    public void SetUserAgent_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SetUserAgent(null);

        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers);
        Assert.Null(httpRequestBuilder.Headers["User-Agent"].First());

        httpRequestBuilder.SetUserAgent(UserAgents.Edge.PC);

        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers);
        Assert.Equal(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Safari/537.36 Edg/150.0.0.0",
            httpRequestBuilder.Headers["User-Agent"].First());

        httpRequestBuilder.SetUserAgent(UserAgents.Edge.Mobile);
        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers);
        Assert.Equal(
            "Mozilla/5.0 (Linux; Android 16; SM-S928B) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Mobile Safari/537.36 EdgA/150.0.0.0",
            httpRequestBuilder.Headers["User-Agent"].First());
    }

    [Fact]
    public void SetUserAgent_Duplicate_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SetUserAgent(UserAgents.Edge.PC);
        httpRequestBuilder.SetUserAgent(UserAgents.Edge.PC);

        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers["User-Agent"]);
        Assert.Equal(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Safari/537.36 Edg/150.0.0.0",
            httpRequestBuilder.Headers["User-Agent"].First());
    }

    [Fact]
    public void SimulateBrowser_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SimulateBrowser();

        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers);
        Assert.Equal(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Safari/537.36 Edg/150.0.0.0",
            httpRequestBuilder.Headers["User-Agent"].First());

        httpRequestBuilder.SimulateBrowser(true);

        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers);
        Assert.Equal(
            "Mozilla/5.0 (Linux; Android 16; SM-S928B) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Mobile Safari/537.36 EdgA/150.0.0.0",
            httpRequestBuilder.Headers["User-Agent"].First());
    }

    [Fact]
    public void SimulateBrowser_Duplicate_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SimulateBrowser();
        httpRequestBuilder.SimulateBrowser();

        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers["User-Agent"]);
        Assert.Equal(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/150.0.0.0 Safari/537.36 Edg/150.0.0.0",
            httpRequestBuilder.Headers["User-Agent"].First());
    }

    [Fact]
    public void ReleaseResources_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.ReleaseResources();
        Assert.Null(httpRequestBuilder.HttpClientPooling);

        var (httpRemoteService, serviceProvider) = Helpers.CreateHttpRemoteService();
        var i = 0;
        httpRequestBuilder.SetHttpClientProvider(() => (new HttpClient(), client =>
        {
            i++;
            client.Dispose();
        }));
        Assert.NotNull(httpRequestBuilder.HttpClientProvider);

        httpRequestBuilder.AddDisposable(File.OpenRead(Path.Combine(AppContext.BaseDirectory, "test.txt")));

        _ = httpRemoteService.CreateHttpClientWithDefaults(httpRequestBuilder);
        httpRequestBuilder.ReleaseResources();
        Assert.Null(httpRequestBuilder.HttpClientPooling);
        Assert.Equal(1, i);

        Assert.NotNull(httpRequestBuilder.Disposables);
        Assert.Empty(httpRequestBuilder.Disposables);

        serviceProvider.Dispose();
    }

    [Fact]
    public void AddDisposable_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.AddDisposable(null!));
    }

    [Fact]
    public void AddDisposable_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.AddDisposable(File.OpenRead(Path.Combine(AppContext.BaseDirectory, "test.txt")));
        Assert.NotNull(httpRequestBuilder.Disposables);
        Assert.Single(httpRequestBuilder.Disposables);
    }

    [Fact]
    public void AddDisposables_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.AddDisposables(null!));
    }

    [Fact]
    public void AddDisposables_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.AddDisposables(File.OpenRead(Path.Combine(AppContext.BaseDirectory, "test.txt")));
        Assert.NotNull(httpRequestBuilder.Disposables);
        Assert.Single(httpRequestBuilder.Disposables);
    }

    [Fact]
    public void WithStatusCodeHandler_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithStatusCodeHandler(null!, null!));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithStatusCodeHandler([], null!));

        var exception =
            Assert.Throws<ArgumentException>(() =>
                httpRequestBuilder.WithStatusCodeHandler([], (_, _) => Task.CompletedTask));

        Assert.Equal(
            "The status codes array cannot be empty. At least one status code must be provided. (Parameter 'statusCodes')",
            exception.Message);

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithStatusCodeHandler([200], null!));
    }

    [Fact]
    public void WithStatusCodeHandler_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.WithStatusCodeHandler([200], (_, _) => Task.CompletedTask);
        httpRequestBuilder.WithStatusCodeHandler([200], (_, _) => Task.CompletedTask);
        httpRequestBuilder.WithStatusCodeHandler([200, 204], (_, _) => Task.CompletedTask);
        httpRequestBuilder.WithStatusCodeHandler([200, 204], (_, _) => Task.CompletedTask);
        httpRequestBuilder.WithStatusCodeHandler([200, 209], (_, _) => Task.CompletedTask);
        httpRequestBuilder.WithStatusCodeHandler(["200", "500", HttpStatusCode.OK, "200-299"],
            (_, _) => Task.CompletedTask);
        httpRequestBuilder.WithAnyStatusCodeHandler((_, _) => Task.CompletedTask);
        Assert.NotNull(httpRequestBuilder.StatusCodeHandlers);
        Assert.Contains(httpRequestBuilder.StatusCodeHandlers.Keys, k => k.Contains("*"));

        Assert.NotNull(httpRequestBuilder.StatusCodeHandlers);
        Assert.Equal(7, httpRequestBuilder.StatusCodeHandlers.Count);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder2.WithSuccessStatusCodeHandler((_, _) => Task.CompletedTask);
        Assert.NotNull(httpRequestBuilder2.StatusCodeHandlers);
        Assert.Contains(httpRequestBuilder2.StatusCodeHandlers.Keys, k => k.Contains("200-299"));
    }

    [Fact]
    public void ReleaseDisposables_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.AddDisposable(File.OpenRead(Path.Combine(AppContext.BaseDirectory, "test.txt")));

        httpRequestBuilder.ReleaseDisposables();
        Assert.NotNull(httpRequestBuilder.Disposables);
        Assert.Empty(httpRequestBuilder.Disposables);
    }

    [Fact]
    public void Debugger_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.Debugger();

        Assert.True(httpRequestBuilder.ProfilerEnabled);
        Assert.False(httpRequestBuilder.ProfilerDisabled);

        httpRequestBuilder.Debugger(false);
        Assert.False(httpRequestBuilder.ProfilerEnabled);
        Assert.True(httpRequestBuilder.ProfilerDisabled);
    }

    [Fact]
    public void DisableDebugger_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.Debugger();

        Assert.True(httpRequestBuilder.ProfilerEnabled);
        Assert.False(httpRequestBuilder.ProfilerDisabled);

        httpRequestBuilder.DisableDebugger();
        Assert.False(httpRequestBuilder.ProfilerEnabled);
        Assert.True(httpRequestBuilder.ProfilerDisabled);
    }

    [Fact]
    public void Profiler_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.Profiler();

        Assert.True(httpRequestBuilder.ProfilerEnabled);
        Assert.False(httpRequestBuilder.ProfilerDisabled);

        httpRequestBuilder.Profiler(false);
        Assert.False(httpRequestBuilder.ProfilerEnabled);
        Assert.True(httpRequestBuilder.ProfilerDisabled);
    }

    [Fact]
    public void Profiler_WithAction_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.Profiler(null!));
    }

    [Fact]
    public void Profiler_WithAction_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.Profiler(_ => { });
        Assert.True(httpRequestBuilder.ProfilerEnabled);
        Assert.False(httpRequestBuilder.ProfilerDisabled);
        Assert.NotNull(httpRequestBuilder.ProfilerPredicate);

        httpRequestBuilder.Profiler(_ => { }, false);
        Assert.False(httpRequestBuilder.ProfilerEnabled);
        Assert.True(httpRequestBuilder.ProfilerDisabled);
        Assert.Null(httpRequestBuilder.ProfilerPredicate);
    }

    [Fact]
    public void DisableProfiler_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.Profiler();

        Assert.True(httpRequestBuilder.ProfilerEnabled);
        Assert.False(httpRequestBuilder.ProfilerDisabled);

        httpRequestBuilder.DisableProfiler();
        Assert.False(httpRequestBuilder.ProfilerEnabled);
        Assert.True(httpRequestBuilder.ProfilerDisabled);
    }

    [Fact]
    public void AcceptLanguage_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.AcceptLanguage("en-US");

        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers);
        Assert.Equal("en-US", httpRequestBuilder.Headers["Accept-Language"].First());
    }

    [Fact]
    public void AcceptLanguage_Duplicate_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.AcceptLanguage("en-US");
        httpRequestBuilder.AcceptLanguage("zh-CN");

        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers["Accept-Language"]);
        Assert.Equal("zh-CN", httpRequestBuilder.Headers["Accept-Language"].First());

        httpRequestBuilder.AcceptLanguage(null);

        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers);
        Assert.Single(httpRequestBuilder.Headers["Accept-Language"]);
        Assert.Null(httpRequestBuilder.Headers["Accept-Language"].First());
    }

    [Fact]
    public void WithProperty_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithProperty(null!, null));
    }

    [Fact]
    public void WithProperty_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.WithProperty("foo", "bar").WithProperty("foo", "bar1").WithProperty("foo2", "bar2");
        Assert.Equal(2, httpRequestBuilder.Properties.Count);
        Assert.Equal("bar1", httpRequestBuilder.Properties["foo"]);
        Assert.Equal("bar2", httpRequestBuilder.Properties["foo2"]);
    }

    [Fact]
    public void WithProperties_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithProperties(null!));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithProperties((object)null!));
    }

    [Fact]
    public void WithProperties_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.WithProperties(new Dictionary<string, object?> { { "foo", "bar" }, { "foo2", "bar2" } });
        Assert.Equal(2, httpRequestBuilder.Properties.Count);
        Assert.Equal("bar", httpRequestBuilder.Properties["foo"]);
        Assert.Equal("bar2", httpRequestBuilder.Properties["foo2"]);

        var httpRequestBuilder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder2.WithProperties(new { foo = "bar", foo2 = "bar2" });
        Assert.Equal(2, httpRequestBuilder2.Properties.Count);
        Assert.Equal("bar", httpRequestBuilder2.Properties["foo"]);
        Assert.Equal("bar2", httpRequestBuilder2.Properties["foo2"]);
    }

    [Fact]
    public void UseStandardRequestHeaders_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.UseStandardRequestHeaders();

        Assert.True(httpRequestBuilder.StandardRequestHeadersEnabled);

        httpRequestBuilder.UseStandardRequestHeaders(false);
        Assert.False(httpRequestBuilder.StandardRequestHeadersEnabled);
    }

    [Fact]
    public void AutoSetHostHeader_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.AutoSetHostHeader();

        Assert.True(httpRequestBuilder.AutoSetHostHeaderEnabled);

        httpRequestBuilder.AutoSetHostHeader(false);
        Assert.False(httpRequestBuilder.AutoSetHostHeaderEnabled);
    }

    [Fact]
    public void AddStringContentForFormUrlEncodedContentProcessor_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.AddStringContentForFormUrlEncodedContentProcessor();
        httpRequestBuilder.AddStringContentForFormUrlEncodedContentProcessor();
        httpRequestBuilder.AddStringContentForFormUrlEncodedContentProcessor();

        Assert.NotNull(httpRequestBuilder.HttpContentProcessorProviders);
        Assert.Single(httpRequestBuilder.HttpContentProcessorProviders);
    }

    [Fact]
    public void SetBaseAddress_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        // var exception = Assert.Throws<ArgumentException>(() =>
        //     httpRequestBuilder.SetBaseAddress(new Uri("/api/test", UriKind.RelativeOrAbsolute)));
        // Assert.Equal("The base address must be absolute. (Parameter 'baseAddress')", exception.Message);
        //
        // var exception2 = Assert.Throws<ArgumentException>(() => httpRequestBuilder.SetBaseAddress("/api/test"));
        // Assert.Equal("The base address must be absolute. (Parameter 'baseAddress')", exception2.Message);
    }

    [Fact]
    public void SetBaseAddress_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SetBaseAddress((Uri?)null);
        httpRequestBuilder.SetBaseAddress((string?)null);

        Assert.Null(httpRequestBuilder.BaseAddress);

        httpRequestBuilder.SetBaseAddress("https://furion.net");
        Assert.NotNull(httpRequestBuilder.BaseAddress);
        Assert.Equal("https://furion.net/", httpRequestBuilder.BaseAddress.ToString());
    }

    [Fact]
    public void SetVersion_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SetVersion((string?)null);
        Assert.Null(httpRequestBuilder.Version);

        httpRequestBuilder.SetVersion("1.1");
        Assert.Equal("1.1", httpRequestBuilder.Version?.ToString());

        httpRequestBuilder.SetVersion((Version)null!);
        Assert.Null(httpRequestBuilder.Version);

        httpRequestBuilder.SetVersion(new Version("1.2"));
        Assert.Equal("1.2", httpRequestBuilder.Version?.ToString());

        httpRequestBuilder.SetVersion(HttpVersion.Version20);
        Assert.Equal("2.0", httpRequestBuilder.Version?.ToString());
    }

    [Fact]
    public void SuppressExceptions_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.SuppressExceptions(null!));

        var exception =
            Assert.Throws<ArgumentException>(() => httpRequestBuilder.SuppressExceptions([typeof(Exception), null!]));
        Assert.Equal("All elements in exceptionTypes must be non-null and assignable to System.Exception.",
            exception.Message);

        var exception2 =
            Assert.Throws<ArgumentException>(() =>
                httpRequestBuilder.SuppressExceptions([typeof(Exception), typeof(object)]));
        Assert.Equal("All elements in exceptionTypes must be non-null and assignable to System.Exception.",
            exception2.Message);
    }

    [Fact]
    public void SuppressExceptions_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SuppressExceptions();
        Assert.NotNull(httpRequestBuilder.SuppressExceptionTypes);
        Assert.Single(httpRequestBuilder.SuppressExceptionTypes);
        Assert.Equal(typeof(Exception), httpRequestBuilder.SuppressExceptionTypes.Single());

        httpRequestBuilder.SuppressExceptions();
        Assert.Single(httpRequestBuilder.SuppressExceptionTypes);
        Assert.Equal(typeof(Exception), httpRequestBuilder.SuppressExceptionTypes.Single());

        httpRequestBuilder.SuppressExceptions([typeof(TimeoutException), typeof(TaskCanceledException)]);
        Assert.Equal(2, httpRequestBuilder.SuppressExceptionTypes.Count);

        httpRequestBuilder.SuppressExceptions(false);
        Assert.Null(httpRequestBuilder.SuppressExceptionTypes);

        httpRequestBuilder.SuppressExceptions(true);
        Assert.NotNull(httpRequestBuilder.SuppressExceptionTypes);
        Assert.Single(httpRequestBuilder.SuppressExceptionTypes);
        Assert.Equal(typeof(Exception), httpRequestBuilder.SuppressExceptionTypes.Single());
    }

    [Fact]
    public void SetOmitContentType_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.False(httpRequestBuilder.OmitContentType);
        httpRequestBuilder.SetOmitContentType(true);
        Assert.True(httpRequestBuilder.OmitContentType);
        httpRequestBuilder.SetOmitContentType(false);
        Assert.False(httpRequestBuilder.OmitContentType);
    }

    [Fact]
    public void CreateRedirectBuilder_Invalid_Parameters()
    {
        var httpRequestBuilder =
            new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost")).WithQueryParameter("id", 1)
                .RemoveQueryParameters("name");
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.CreateRedirectBuilder(null, null!));
    }

    [Fact]
    public void CreateRedirectBuilder_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Post, new Uri("http://localhost"))
            .WithQueryParameter("id", 1).RemoveQueryParameters("name").SetJsonContent("{}").WithPathSegment("user")
            .RemovePathSegments("user");

        var redirectBuilder = httpRequestBuilder.CreateRedirectBuilder(null, HttpMethod.Get);

        Assert.Null(redirectBuilder.RequestUri);
        Assert.Equal(HttpMethod.Get, redirectBuilder.HttpMethod);
        Assert.Null(redirectBuilder.QueryParameters);
        Assert.Null(redirectBuilder.QueryParametersToRemove);
        Assert.Null(redirectBuilder.ReplacedQueryParameterKeys);
        Assert.Null(redirectBuilder.PathSegments);
        Assert.Null(redirectBuilder.PathSegmentsToRemove);
        Assert.Null(redirectBuilder.RawContent);
        Assert.Null(redirectBuilder.MultipartFormDataBuilder);
        Assert.Null(redirectBuilder.PathParameters);
        Assert.Null(redirectBuilder.ObjectPathParameters);
        Assert.Null(redirectBuilder.Disposables);
        Assert.Null(redirectBuilder.HttpClientPooling);

        Assert.Equal(HttpMethod.Post, httpRequestBuilder.HttpMethod);
        Assert.NotNull(httpRequestBuilder.QueryParameters);
        Assert.Single(httpRequestBuilder.QueryParameters);
        Assert.NotNull(httpRequestBuilder.RawContent);

        var builder2 = new HttpRequestBuilder(HttpMethod.Post, new Uri("http://localhost"))
            .SetMultipartContent(_ => { });
        var redirectBuilder2 = builder2.CreateRedirectBuilder(new Uri("https://furion.net/"), HttpMethod.Head);

        Assert.Equal("https://furion.net/", redirectBuilder2.RequestUri?.ToString());
        Assert.Equal(HttpMethod.Head, redirectBuilder2.HttpMethod);
        Assert.Null(redirectBuilder2.RawContent);
        Assert.Null(redirectBuilder2.MultipartFormDataBuilder);
        Assert.NotNull(builder2.MultipartFormDataBuilder);

        var builder3 = new HttpRequestBuilder(HttpMethod.Post, new Uri("http://localhost"))
            .SetJsonContent("{}");
        var redirectBuilder3 = builder3.CreateRedirectBuilder(new Uri("https://furion.net/"), HttpMethod.Post);

        Assert.Equal(HttpMethod.Post, redirectBuilder3.HttpMethod);
        Assert.NotNull(redirectBuilder3.RawContent);
    }

    [Fact]
    public void When_Invalid_Parameters() =>
        Assert.Throws<ArgumentNullException>(() =>
            new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost")).When(true, null!));

    [Fact]
    public void When_ReturnOK()
    {
        var builder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        builder.When(true, b => b.WithHeader("framework", "Furion"))
            .When(false, b => b.WithHeader("author", "MonkSoul"));

        Assert.NotNull(builder.Headers);
        Assert.Single(builder.Headers);
        Assert.Equal("Furion", builder.Headers["framework"].First());
    }

    [Fact]
    public void Clone_ReturnOK()
    {
        var builder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost")).SetFragment("User").Clone();
        Assert.NotNull(builder);
        Assert.Equal(HttpMethod.Get, builder.HttpMethod);
        Assert.Equal("http://localhost/", builder.RequestUri?.ToString());
        Assert.Equal("User", builder.Fragment);

        var builder2 = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost")).SetFragment("User")
            .Clone("Fragment");
        Assert.Null(builder2.Fragment);
    }

    [Fact]
    public void CopyTo_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.CopyTo(null!));
    }

    [Fact]
    public void CopyTo_ReturnOK()
    {
        var builder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost")).SetFragment("User");
        var emptyBuilder = new HttpRequestBuilder(HttpMethod.Get, null);
        builder.CopyTo(emptyBuilder);
        Assert.Equal(HttpMethod.Get, emptyBuilder.HttpMethod);
        Assert.Equal("http://localhost/", emptyBuilder.RequestUri?.ToString());
        Assert.Equal("User", emptyBuilder.Fragment);

        var emptyBuilder2 = new HttpRequestBuilder(HttpMethod.Get, null);
        builder.CopyTo(emptyBuilder2, "Fragment");
        Assert.Null(emptyBuilder2.Fragment);
    }

    [Fact]
    public void UseAssertions_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.UseAssertions();

        Assert.True(httpRequestBuilder.AssertionsEnabled);

        httpRequestBuilder.UseAssertions(false);
        Assert.False(httpRequestBuilder.AssertionsEnabled);
    }

    [Fact]
    public void Asserts_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.Asserts(null!));
    }

    [Fact]
    public void Asserts_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Null(httpRequestBuilder.RequestAssertions);
        Assert.Null(httpRequestBuilder.ResponseAssertions);

        httpRequestBuilder.Asserts(builder => builder.ResponseStatusCode(200).ResponseHeaderExists("framework"));
        Assert.Null(httpRequestBuilder.RequestAssertions);
        Assert.Null(httpRequestBuilder.ResponseAssertions);

        httpRequestBuilder
            .UseAssertions()
            .Asserts(builder => builder.ResponseStatusCode(200).ResponseHeaderExists("framework"));
        Assert.Null(httpRequestBuilder.RequestAssertions);
        Assert.NotNull(httpRequestBuilder.ResponseAssertions);
        Assert.Equal(2, httpRequestBuilder.ResponseAssertions.Count);

        httpRequestBuilder
            .Asserts(builder => builder.RequestMethod(HttpMethod.Post).RequestUri("https://furion.net/"));
        Assert.NotNull(httpRequestBuilder.RequestAssertions);
        Assert.Equal(2, httpRequestBuilder.RequestAssertions.Count);
        Assert.NotNull(httpRequestBuilder.ResponseAssertions);
        Assert.Equal(2, httpRequestBuilder.ResponseAssertions.Count);
    }

    [Fact]
    public void UseJsonResponseWrapper_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Null(httpRequestBuilder.JsonResponseWrapperEnabled);
        httpRequestBuilder.UseJsonResponseWrapper(true);
        Assert.True(httpRequestBuilder.JsonResponseWrapperEnabled);
        httpRequestBuilder.UseJsonResponseWrapper(false);
        Assert.False(httpRequestBuilder.JsonResponseWrapperEnabled);
    }

    [Fact]
    public void UseJsonResponseStringUnwrap_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Null(httpRequestBuilder.JsonResponseStringUnwrapEnabled);
        httpRequestBuilder.UseJsonResponseStringUnwrap(true);
        Assert.True(httpRequestBuilder.JsonResponseStringUnwrapEnabled);
        httpRequestBuilder.UseJsonResponseStringUnwrap(false);
        Assert.False(httpRequestBuilder.JsonResponseStringUnwrapEnabled);
    }

    [Fact]
    public void SetOnUriBuilding_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.SetOnUriBuilding(null!));
    }

    [Fact]
    public void SetOnUriBuilding_ReturnOK()
    {
        var i = 0;
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetOnUriBuilding(_ => { i++; }).SetOnUriBuilding(_ => { i++; });
        Assert.NotNull(httpRequestBuilder.OnUriBuilding);

        httpRequestBuilder.OnUriBuilding.Invoke(null!);
        Assert.Equal(2, i);
    }

    [Fact]
    public void SetOnRedirect_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.SetOnRedirect(null!));
    }

    [Fact]
    public void SetOnRedirect_ReturnOK()
    {
        var i = 0;
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.SetOnRedirect((_, _) => { i++; }).SetOnRedirect((_, _) => { i++; });
        Assert.NotNull(httpRequestBuilder.OnRedirect);

        httpRequestBuilder.OnRedirect.Invoke(null!, null!);
        Assert.Equal(2, i);
    }

    [Fact]
    public void WithoutTokenManagement_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.False(httpRequestBuilder.SuppressTokenManagement);

        httpRequestBuilder.WithoutTokenManagement();
        Assert.True(httpRequestBuilder.SuppressTokenManagement);
    }

    [Fact]
    public void WithAccessTokenData_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithAccessTokenData(null!, null));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.WithAccessTokenData(string.Empty, null));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.WithAccessTokenData(" ", null));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithAccessTokenData(null!));
    }

    [Fact]
    public void WithAccessTokenData_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Null(httpRequestBuilder.AccessTokenData);

        httpRequestBuilder.WithAccessTokenData("username", "Furion");
        Assert.NotNull(httpRequestBuilder.AccessTokenData);
        Assert.Single(httpRequestBuilder.AccessTokenData);
        Assert.Equal("Furion", httpRequestBuilder.AccessTokenData["username"]);
    }

    [Fact]
    public void SetCompletionOption_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Null(httpRequestBuilder.CompletionOption);

        httpRequestBuilder.SetCompletionOption(HttpCompletionOption.ResponseHeadersRead);
        Assert.Equal(HttpCompletionOption.ResponseHeadersRead, httpRequestBuilder.CompletionOption);

        httpRequestBuilder.SetCompletionOption(null);
        Assert.Null(httpRequestBuilder.CompletionOption);
    }

    [Fact]
    public void RemoveTrailingSlash_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.RemoveTrailingSlash();
        Assert.True(httpRequestBuilder.RemoveTrailingSlashEnabled);

        httpRequestBuilder.RemoveTrailingSlash(false);
        Assert.False(httpRequestBuilder.RemoveTrailingSlashEnabled);
    }

    [Fact]
    public void SetQuotaKey_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Null(httpRequestBuilder.QuotaKey);

        httpRequestBuilder.SetQuotaKey("weixin/login");
        Assert.Equal("weixin/login", httpRequestBuilder.QuotaKey);

        httpRequestBuilder.SetQuotaKey(null);
        Assert.Null(httpRequestBuilder.QuotaKey);
    }

    [Fact]
    public void UseETag_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        httpRequestBuilder.UseETag();
        Assert.True(httpRequestBuilder.ETagEnabled);

        httpRequestBuilder.UseETag(false);
        Assert.False(httpRequestBuilder.ETagEnabled);
    }

    [Fact]
    public void SetSOAPAction_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));

        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.SetSOAPAction(null!));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.SetSOAPAction(string.Empty));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.SetSOAPAction(" "));
    }

    [Fact]
    public void SetSOAPAction_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SetSOAPAction("http://localhost");

        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Equal("http://localhost", httpRequestBuilder.Headers["SOAPAction"].First());

        httpRequestBuilder.SetSOAPAction("http://localhost", true);

        Assert.NotNull(httpRequestBuilder.Headers);
        Assert.Equal("\"http://localhost\"", httpRequestBuilder.Headers["SOAPAction"].First());
    }

    [Fact]
    public void WithData_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithData(null!, null));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.WithData(string.Empty, null));
        Assert.Throws<ArgumentException>(() => httpRequestBuilder.WithData(" ", null));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.WithData(null!));
    }

    [Fact]
    public void WithData_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Null(httpRequestBuilder.AccessTokenData);

        httpRequestBuilder.WithData("username", "Furion");
        Assert.NotNull(httpRequestBuilder.Items);
        Assert.Single(httpRequestBuilder.Items);
        Assert.Equal("Furion", httpRequestBuilder.Items["username"]);
    }

    [Fact]
    public void MergeHeaders_Invalid_Parameters() =>
        Assert.Throws<ArgumentNullException>(() => HttpRequestBuilder.MergeHeaders(null, null!, false, false));

    [Fact]
    public void MergeHeaders_ReturnOK()
    {
        Assert.Null(HttpRequestBuilder.MergeHeaders(null, new Dictionary<string, object?>(), false, false));
        Assert.Empty(HttpRequestBuilder.MergeHeaders(new Dictionary<string, List<string?>>(),
            new Dictionary<string, object?>(), false, false)!);

        var headers = new Dictionary<string, List<string?>> { ["one"] = ["1"], ["two"] = ["2"] };

        var concatHeaders = HttpRequestBuilder.MergeHeaders(headers,
            new Dictionary<string, object?> { ["one"] = 2, ["three"] = 3 }, false, false);

        Assert.NotNull(concatHeaders);
        Assert.Equal(["one", "two", "three"], concatHeaders.Keys);
        Assert.Equal(["1", "2"], concatHeaders["one"]);
    }

    [Fact]
    public void MergeContent_ReturnOK()
    {
        Assert.Null(HttpRequestBuilder.MergeContent(null, null));

        Assert.Equal("id=1&name=furion", HttpRequestBuilder.MergeContent("id=1", "name=furion"));

        var sb = new StringBuilder("id=1");
        var resultSb = HttpRequestBuilder.MergeContent(sb, "&name=furion") as StringBuilder;
        Assert.NotNull(resultSb);
        Assert.Same(sb, resultSb);
        Assert.Equal("id=1&name=furion", sb.ToString());

        var nvc1 = new NameValueCollection { { "id", "1" } };
        var nvc2 = new NameValueCollection { { "name", "furion" }, { "name", "dotnet" } };
        var resultNvc = HttpRequestBuilder.MergeContent(nvc1, nvc2) as NameValueCollection;
        Assert.NotNull(resultNvc);
        Assert.Same(nvc1, resultNvc);
        Assert.Equal("1", resultNvc["id"]);
        var nameValues = resultNvc.GetValues("name");
        Assert.NotNull(nameValues);
        Assert.Equal(2, nameValues.Length);
        Assert.Contains("furion", nameValues);
        Assert.Contains("dotnet", nameValues);

        var nvc3 = new NameValueCollection { { "id", "1" } };
        var dict = new Dictionary<string, object?> { { "name", "furion" }, { "age", 30 } };
        var resultNvc2 = HttpRequestBuilder.MergeContent(nvc3, dict) as NameValueCollection;
        Assert.NotNull(resultNvc2);
        Assert.Same(nvc3, resultNvc2);
        Assert.Equal("1", resultNvc2["id"]);
        Assert.Equal("furion", resultNvc2["name"]);
        Assert.Equal("30", resultNvc2["age"]);

        var dic = new Dictionary<string, object?> { { "id", 1 } };
        var dic2 =
            HttpRequestBuilder.MergeContent(dic, new Dictionary<string, object?> { { "name", "furion" } }) as
                Dictionary<string, object?>;
        Assert.NotNull(dic2);
        Assert.Equal(2, dic2.Count);
        Assert.Equal("furion", dic2["name"]);

        var list = new List<object> { 1, "furion" };
        var list2 = HttpRequestBuilder.MergeContent(list, new List<string> { "age" }) as List<object>;
        Assert.NotNull(list2);
        Assert.Equal(3, list2.Count);
        Assert.Equal("age", list2.Last());

        var obj = new { };
        var obj2 = new { id = 1, name = "furion" };
        var obj3 = HttpRequestBuilder.MergeContent(obj, obj2);
        Assert.Same(obj2, obj3);
    }

    [Fact]
    public void SetHttpMethod_Invalid_Parameters()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        Assert.Throws<ArgumentNullException>(() => httpRequestBuilder.SetHttpMethod(null!));
    }

    [Fact]
    public void SetHttpMethod_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SetHttpMethod(HttpMethod.Post);
        Assert.Equal(HttpMethod.Post, httpRequestBuilder.HttpMethod);
    }

    [Fact]
    public void SetSetRequestUri_ReturnOK()
    {
        var httpRequestBuilder = new HttpRequestBuilder(HttpMethod.Get, new Uri("http://localhost"));
        httpRequestBuilder.SetRequestUri(null);
        Assert.Null(httpRequestBuilder.RequestUri);

        httpRequestBuilder.SetRequestUri(new Uri("https://furion.net"));
        Assert.Equal("https://furion.net/", httpRequestBuilder.RequestUri?.ToString());
    }
}