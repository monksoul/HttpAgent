// 版权归百小僧及百签科技（广东）有限公司所有。
//
// 此源代码遵循位于源代码树根目录中的 LICENSE 文件的许可证。

namespace HttpAgent;

/// <summary>
///     HTTP 远程请求模块常量配置
/// </summary>
internal static class Constants
{
    /// <summary>
    ///     请求跟踪标识标头
    /// </summary>
    internal const string X_TRACE_ID_HEADER = "X-Trace-ID";

    /// <summary>
    ///     Basic 授权标识
    /// </summary>
    internal const string BASIC_AUTHENTICATION_SCHEME = "Basic";

    /// <summary>
    ///     Bearer 授权标识
    /// </summary>
    internal const string BEARER_AUTHENTICATION_SCHEME = "Bearer";

    /// <summary>
    ///     Digest 授权标识
    /// </summary>
    internal const string DIGEST_AUTHENTICATION_SCHEME = "Digest";

    /// <summary>
    ///     响应结束符标头
    /// </summary>
    internal const string X_END_OF_STREAM_HEADER = "X-End-Of-Stream";

    /// <summary>
    ///     请求原始地址标头
    /// </summary>
    internal const string X_ORIGINAL_URL_HEADER = "X-Original-URL";

    /// <summary>
    ///     请求转发目标地址标头
    /// </summary>
    internal const string X_FORWARD_TO_HEADER = "X-Forward-To";

    /// <summary>
    ///     压力测试标头
    /// </summary>
    internal const string X_STRESS_TEST_HEADER = "X-Stress-Test";

    /// <summary>
    ///     压力测试标头值
    /// </summary>
    internal const string X_STRESS_TEST_VALUE = "Harness";

    /// <summary>
    ///     禁用请求分析工具键
    /// </summary>
    /// <remarks>用于从 <see cref="HttpRequestMessage" /> 的 <c>Options</c> 属性中读取。</remarks>
    internal const string DISABLE_PROFILER_KEY = "__DISABLE_PROFILER__";

    /// <summary>
    ///     请求分析工具打印标识键
    /// </summary>
    /// <remarks>解决重复打印问题。用于从 <see cref="HttpRequestMessage" /> 的 <c>Options</c> 属性中读取。</remarks>
    internal const string PROFILER_PRINTED_KEY = "__PROFILER_PRINTED__";

    /// <summary>
    ///     启用 JSON 响应反序列化包装器键
    /// </summary>
    /// <remarks>用于从 <see cref="HttpRequestMessage" /> 的 <c>Options</c> 属性中读取。</remarks>
    internal const string ENABLE_JSON_RESPONSE_WRAPPER_KEY = "__ENABLE_JSON_RESPONSE_WRAPPER__";

    /// <summary>
    ///     启用 JSON 响应内容字符串的解包处理（双重序列化）
    /// </summary>
    /// <remarks>用于从 <see cref="HttpRequestMessage" /> 的 <c>Options</c> 属性中读取。</remarks>
    internal const string ENABLE_JSON_RESPONSE_STRING_UNWRAP_KEY = "__ENABLE_JSON_RESPONSE_STRING_UNWRAP__";

    /// <summary>
    ///     HTTP 声明式请求方法签名键
    /// </summary>
    /// <remarks>用于从 <see cref="HttpRequestMessage" /> 的 <c>Options</c> 属性中读取。</remarks>
    internal const string DECLARATIVE_METHOD_KEY = "__DECLARATIVE_METHOD__";

    /// <summary>
    ///     HTTP 请求 <see cref="HttpClient" /> 实例的配置名称键
    /// </summary>
    /// <remarks>用于从 <see cref="HttpRequestMessage" /> 的 <c>Options</c> 属性中读取。</remarks>
    internal const string HTTP_CLIENT_NAME = "__HTTP_CLIENT_NAME__";

    /// <summary>
    ///     <c>Referer</c> 标头请求基地址模板
    /// </summary>
    internal const string REFERER_HEADER_BASE_ADDRESS_TEMPLATE = "{BASE_ADDRESS}";

    /// <summary>
    ///     请求管道上下文中请求分析工具的键
    /// </summary>
    /// <remarks>用于在 <see cref="HttpRequestPipelineContext.Items" /> 中存储或获取 <see cref="HttpRemoteAnalyzer" /> 实例。</remarks>
    internal const string PROFILER_ANALYZER_KEY = "ProfilerAnalyzer";

    /// <summary>
    ///     请求管道上下文中请求事件处理程序的键
    /// </summary>
    /// <remarks>用于在 <see cref="HttpRequestPipelineContext.Items" /> 中存储或获取 <see cref="IHttpRequestEventHandler" /> 实例。</remarks>
    internal const string REQUEST_EVENT_HANDLER_KEY = "RequestEventHandler";

    /// <summary>
    ///     请求 <see cref="HttpCompletionOption" /> 选项键
    /// </summary>
    /// <remarks>用于从 <see cref="HttpRequestMessage" /> 的 <c>Options</c> 属性中读取。</remarks>
    internal const string HTTP_COMPLETION_OPTION_KEY = "__HTTP_COMPLETION_OPTION__";

    /// <summary>
    ///     ETag 响应缓存标识键
    /// </summary>
    /// <remarks>
    ///     用于标记 <see cref="HttpResponseMessage" /> 是否从 ETag 缓存中重建。用于从 <see cref="HttpResponseMessage" /> 的
    ///     <c>Options</c> 属性中读取。
    /// </remarks>
    internal const string ETAG_CACHED_KEY = "__ETAG_CACHED__";

    /// <summary>
    ///     cURL 命令字符串键
    /// </summary>
    /// <remarks>用于从 <see cref="HttpRequestMessage" /> 的 <c>Options</c> 属性中读取。</remarks>
    internal const string CURL_COMMAND_KEY = "CURL_COMMAND";

    /// <summary>
    ///     JSON 命令字符串键
    /// </summary>
    /// <remarks>用于从 <see cref="HttpRequestMessage" /> 的 <c>Options</c> 属性中读取。</remarks>
    internal const string JSON_COMMAND_KEY = "JSON_COMMAND";

    /// <summary>
    ///     内部身份认证方案
    /// </summary>
    /// <remarks>用于在 <see cref="HttpRequestBuilder.Items" /> 中暂存认证方案，供内部组件切换认证方案时使用。</remarks>
    internal const string INTERNAL_AUTH_SCHEME_KEY = "__INTERNAL_AUTH_SCHEME__";

    /// <summary>
    ///     内部身份认证用户名键
    /// </summary>
    /// <remarks>用于在 <see cref="HttpRequestBuilder.Items" /> 中暂存用户名，供内部组件切换认证方案时使用。</remarks>
    internal const string INTERNAL_AUTH_USERNAME_KEY = "__INTERNAL_AUTH_USERNAME__";

    /// <summary>
    ///     内部身份认证密码键
    /// </summary>
    /// <remarks>用于在 <see cref="HttpRequestBuilder.Items" /> 中暂存密码，供内部组件切换认证方案时使用。</remarks>
    internal const string INTERNAL_AUTH_PASSWORD_KEY = "__INTERNAL_AUTH_PASSWORD__";
}