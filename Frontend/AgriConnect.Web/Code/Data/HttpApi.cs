using System;
using System;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class ApiResult
{
    public int StatusCode { get; set; }
    public bool IsSuccess { get { return StatusCode >= 200 && StatusCode < 300; } }
    public string RawBody { get; set; }
    public JToken Json { get; set; }
    public string Message
    {
        get
        {
            if (Json != null && Json.Type == JTokenType.Object)
            {
                var msg = Json["message"] ?? Json["title"];
                if (msg != null) return msg.ToString();
            }
            return string.IsNullOrWhiteSpace(RawBody) ? "Request failed." : RawBody;
        }
    }
}

public static class HttpApi
{
    private static readonly HttpClient client;

    static HttpApi()
    {
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, errors) => true;

        client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };
    }

    public static string ServiceBaseUrl(string role)
    {
        string key;
        switch (role)
        {
            case "Supplier":
                key = "Services:Supplier";
                break;
            case "Officer":
                key = "Services:Officer";
                break;
            case "Admin":
                key = "Services:Admin";
                break;
            default:
                key = "Services:Farmer";
                break;
        }

        string url = ConfigurationManager.AppSettings[key];
        if (string.IsNullOrWhiteSpace(url))
        {
            switch (role)
            {
                case "Supplier": return "https://localhost:7232";
                case "Officer": return "https://localhost:7233";
                case "Admin": return "https://localhost:7234";
                default: return "https://localhost:7231";
            }
        }
        return url.TrimEnd('/');
    }

    public static ApiResult Get(string role, string relativePath, string bearerToken = null)
    {
        return Send("GET", role, relativePath, null, bearerToken);
    }

    public static ApiResult Post(string role, string relativePath, object payload, string bearerToken = null)
    {
        return Send("POST", role, relativePath, payload, bearerToken);
    }

    public static ApiResult Put(string role, string relativePath, object payload, string bearerToken = null)
    {
        return Send("PUT", role, relativePath, payload, bearerToken);
    }

    public static ApiResult Patch(string role, string relativePath, object payload, string bearerToken = null)
    {
        return Send("PATCH", role, relativePath, payload, bearerToken);
    }

    public static ApiResult Delete(string role, string relativePath, string bearerToken = null)
    {
        return Send("DELETE", role, relativePath, null, bearerToken);
    }

    public static ApiResult Send(string method, string role, string relativePath, object payload, string bearerToken)
    {
        string fullUrl = ServiceBaseUrl(role) + "/" + relativePath.TrimStart('/');
        string token = bearerToken ?? Auth.Token;
        string jsonBody = payload != null ? JsonConvert.SerializeObject(payload) : null;

        try
        {
            return Task.Run(() => SendInternalAsync(method, fullUrl, jsonBody, token)).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Exception inner = ex.InnerException ?? ex;
            return new ApiResult
            {
                StatusCode = 0,
                RawBody = inner.Message,
                Json = new JObject { ["message"] = "Service connection failed: " + inner.Message }
            };
        }
    }

    private static async Task<ApiResult> SendInternalAsync(string method, string fullUrl, string jsonBody, string token)
    {
        using (var request = new HttpRequestMessage(new HttpMethod(method), fullUrl))
        {
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            if (jsonBody != null)
            {
                request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            }

            using (var response = await client.SendAsync(request).ConfigureAwait(false))
            {
                string raw = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                JToken parsed = null;
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    try
                    {
                        parsed = JToken.Parse(raw);
                    }
                    catch
                    {
                        parsed = null;
                    }
                }

                return new ApiResult
                {
                    StatusCode = (int)response.StatusCode,
                    RawBody = raw,
                    Json = parsed
                };
            }
        }
    }
}