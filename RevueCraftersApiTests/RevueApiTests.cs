using System.Net;
using System.Text.Json;
using RestSharp;
using RestSharp.Authenticators;
using RevueCraftersApiTests.DTOs;

namespace RevueCraftersApiTests;

[TestFixture]
public class RevueApiTests
{
    private const string DefaultBaseUrl = "http://144.91.123.158:91";
    private const string LocalEmail = "Gmihalev148@gmail.com";
    private const string LocalPassword = "galin1233";
    private const string NonExistingRevueId = "00000000-0000-0000-0000-000000000000";

    private RestClient client;
    private static string lastCreatedRevueId;

    [OneTimeSetUp]
    public void Setup()
    {
        string baseUrl = Environment.GetEnvironmentVariable("REVUE_BASE_URL") ?? DefaultBaseUrl;
        string email = Environment.GetEnvironmentVariable("REVUE_EMAIL") ?? LocalEmail;
        string password = Environment.GetEnvironmentVariable("REVUE_PASSWORD") ?? LocalPassword;

        string token = GetJwtToken(baseUrl, email, password);

        var options = new RestClientOptions(baseUrl)
        {
            Authenticator = new JwtAuthenticator(token)
        };
        client = new RestClient(options);
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        client?.Dispose();
    }

    [Test, Order(1)]
    public void CreateRevue_WithRequiredFields_ShouldSucceed()
    {
        var revue = new RevueDTO
        {
            Title = "Test Revue",
            Url = "",
            Description = "Test revue description"
        };

        var response = SendRevueRequest("/api/Revue/Create", Method.Post, revue);
        var result = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result.Msg, Is.EqualTo("Successfully created!"));
    }

    [Test, Order(2)]
    public void GetAllRevues_ShouldReturnNonEmptyList()
    {
        var request = new RestRequest("/api/Revue/All", Method.Get);
        var response = client.Execute(request);
        var revues = JsonSerializer.Deserialize<List<ApiResponseDTO>>(response.Content);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(revues, Is.Not.Empty);

        lastCreatedRevueId = revues.Last().RevueId;
    }

    [Test, Order(3)]
    public void EditRevue_ExistingRevue_ShouldSucceed()
    {
        var revue = new RevueDTO
        {
            Title = "Edited Revue",
            Url = "",
            Description = "Edited revue description"
        };

        var response = SendRevueRequest("/api/Revue/Edit", Method.Put, revue, lastCreatedRevueId);
        var result = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result.Msg, Is.EqualTo("Edited successfully"));
    }

    [Test, Order(4)]
    public void DeleteRevue_ExistingRevue_ShouldSucceed()
    {
        var response = SendRevueRequest("/api/Revue/Delete", Method.Delete, null, lastCreatedRevueId);
        var result = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result.Msg, Is.EqualTo("The revue is deleted!"));
    }

    [Test, Order(5)]
    public void CreateRevue_WithoutRequiredFields_ShouldReturnBadRequest()
    {
        var revue = new RevueDTO
        {
            Url = ""
        };

        var response = SendRevueRequest("/api/Revue/Create", Method.Post, revue);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test, Order(6)]
    public void EditRevue_NonExistingRevue_ShouldReturnBadRequest()
    {
        var revue = new RevueDTO
        {
            Title = "Non-existing Revue",
            Url = "",
            Description = "This revue does not exist"
        };

        var response = SendRevueRequest("/api/Revue/Edit", Method.Put, revue, NonExistingRevueId);
        var result = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(result.Msg, Is.EqualTo("There is no such revue!"));
    }

    [Test, Order(7)]
    public void DeleteRevue_NonExistingRevue_ShouldReturnBadRequest()
    {
        var response = SendRevueRequest("/api/Revue/Delete", Method.Delete, null, NonExistingRevueId);
        var result = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(result.Msg, Is.EqualTo("There is no such revue!"));
    }

    private RestResponse SendRevueRequest(string endpoint, Method method, RevueDTO revue = null, string revueId = null)
    {
        var request = new RestRequest(endpoint, method);

        if (revueId != null)
        {
            request.AddQueryParameter("revueId", revueId);
        }

        if (revue != null)
        {
            request.AddJsonBody(revue);
        }

        return client.Execute(request);
    }

    private static string GetJwtToken(string baseUrl, string email, string password)
    {
        using var loginClient = new RestClient(baseUrl);
        var request = new RestRequest("/api/User/Authentication", Method.Post);
        request.AddJsonBody(new { email, password });

        var response = loginClient.Execute(request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Login failed. Check the email and password.");

        var content = JsonSerializer.Deserialize<JsonElement>(response.Content);
        return content.GetProperty("accessToken").GetString();
    }
}
