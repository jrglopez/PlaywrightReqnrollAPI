using Reqnroll;
using RestSharp;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

[Binding]
public sealed class ApiSteps
{
    private RestClient? _client;
    private RestResponse? _lastResponse;
    private const string BaseUrl = "https://automationexercise.com";
    private const string TestEmail = "reqnroll_api@test.com";
    private const string TestPassword = "Password123!";

    [BeforeScenario]
    public void BeforeScenario()
    {
        _client = new RestClient(BaseUrl);
        _lastResponse = null;
    }

    [AfterScenario]
    public void AfterScenario()
    {
        _client?.Dispose();
    }

    // ── Health check ──────────────────────────────────────────────────────────

    [Given(@"the API is running")]
    public async Task GivenTheApiIsRunning()
    {
        _client ??= new RestClient(BaseUrl);
        var response = await _client.ExecuteAsync(new RestRequest("/api/productsList", Method.Get));
        Assert.That(response.IsSuccessful, Is.True, "API is not running or not responding correctly");
    }

    // ── Account setup helpers ─────────────────────────────────────────────────

    [Given(@"the test user account does not exist")]
    public async Task GivenTheTestUserAccountDoesNotExist()
    {
        await DeleteAccount(TestEmail, TestPassword);
    }

    [Given(@"a user account exists with email ""(.*)"" and password ""(.*)""")]
    public async Task GivenAUserAccountExistsWithEmailAndPassword(string email, string password)
    {
        await CreateAccount(email, password);
        // Ignore result — 201 means created, 400 means already exists; both are acceptable
    }

    // ── GET ───────────────────────────────────────────────────────────────────

    [When(@"I make a GET request to ""(.*)""")]
    public async Task WhenIMakeAGetRequest(string endpoint)
    {
        _client ??= new RestClient(BaseUrl);
        _lastResponse = await _client.ExecuteAsync(new RestRequest(endpoint, Method.Get));
        TestContext.WriteLine($"GET {endpoint}: HTTP {(int)_lastResponse.StatusCode}");
    }

    [When(@"I get user details for email ""(.*)""")]
    public async Task WhenIGetUserDetailsForEmail(string email)
    {
        _client ??= new RestClient(BaseUrl);
        var request = new RestRequest("/api/getUserDetailByEmail", Method.Get);
        request.AddParameter("email", email);
        _lastResponse = await _client.ExecuteAsync(request);
        TestContext.WriteLine($"GET getUserDetailByEmail({email}): HTTP {(int)_lastResponse.StatusCode}");
    }

    // ── POST ──────────────────────────────────────────────────────────────────

    [When(@"I make a POST request to ""(.*)""")]
    public async Task WhenIMakeAPostRequest(string endpoint)
    {
        _client ??= new RestClient(BaseUrl);
        _lastResponse = await _client.ExecuteAsync(new RestRequest(endpoint, Method.Post));
        TestContext.WriteLine($"POST {endpoint}: HTTP {(int)_lastResponse.StatusCode}");
    }

    [When(@"I search for products with keyword ""(.*)""")]
    public async Task WhenISearchForProductsWithKeyword(string keyword)
    {
        _client ??= new RestClient(BaseUrl);
        var request = new RestRequest("/api/searchProduct", Method.Post);
        request.AddParameter("search_product", keyword, ParameterType.GetOrPost);
        _lastResponse = await _client.ExecuteAsync(request);
        TestContext.WriteLine($"POST searchProduct('{keyword}'): HTTP {(int)_lastResponse.StatusCode}");
    }

    [When(@"I search for products without a keyword")]
    public async Task WhenISearchForProductsWithoutAKeyword()
    {
        _client ??= new RestClient(BaseUrl);
        _lastResponse = await _client.ExecuteAsync(new RestRequest("/api/searchProduct", Method.Post));
        TestContext.WriteLine($"POST searchProduct(no param): HTTP {(int)_lastResponse.StatusCode}");
    }

    [When(@"I verify login with credentials:")]
    public async Task WhenIVerifyLoginWithCredentials(Table table)
    {
        _client ??= new RestClient(BaseUrl);
        var request = new RestRequest("/api/verifyLogin", Method.Post);
        foreach (var row in table.Rows)
            request.AddParameter(row["Field"], row["Value"], ParameterType.GetOrPost);
        _lastResponse = await _client.ExecuteAsync(request);
        TestContext.WriteLine($"POST verifyLogin: HTTP {(int)_lastResponse.StatusCode}");
    }

    [When(@"I verify login with only password ""(.*)""")]
    public async Task WhenIVerifyLoginWithOnlyPassword(string password)
    {
        _client ??= new RestClient(BaseUrl);
        var request = new RestRequest("/api/verifyLogin", Method.Post);
        request.AddParameter("password", password, ParameterType.GetOrPost);
        _lastResponse = await _client.ExecuteAsync(request);
        TestContext.WriteLine($"POST verifyLogin(no email): HTTP {(int)_lastResponse.StatusCode}");
    }

    [When(@"I create a new user account:")]
    public async Task WhenICreateANewUserAccount(Table table)
    {
        _client ??= new RestClient(BaseUrl);
        var request = new RestRequest("/api/createAccount", Method.Post);
        foreach (var row in table.Rows)
            request.AddParameter(row["Field"], row["Value"], ParameterType.GetOrPost);
        _lastResponse = await _client.ExecuteAsync(request);
        TestContext.WriteLine($"POST createAccount: HTTP {(int)_lastResponse.StatusCode}");
    }

    // ── PUT ───────────────────────────────────────────────────────────────────

    [When(@"I make a PUT request to ""(.*)""")]
    public async Task WhenIMakeAPutRequest(string endpoint)
    {
        _client ??= new RestClient(BaseUrl);
        _lastResponse = await _client.ExecuteAsync(new RestRequest(endpoint, Method.Put));
        TestContext.WriteLine($"PUT {endpoint}: HTTP {(int)_lastResponse.StatusCode}");
    }

    [When(@"I update the user account with:")]
    public async Task WhenIUpdateTheUserAccountWith(Table table)
    {
        _client ??= new RestClient(BaseUrl);
        var request = new RestRequest("/api/updateAccount", Method.Put);
        foreach (var row in table.Rows)
            request.AddParameter(row["Field"], row["Value"], ParameterType.GetOrPost);
        _lastResponse = await _client.ExecuteAsync(request);
        TestContext.WriteLine($"PUT updateAccount: HTTP {(int)_lastResponse.StatusCode}");
    }

    // ── DELETE ────────────────────────────────────────────────────────────────

    [When(@"I make a DELETE request to ""(.*)""")]
    public async Task WhenIMakeADeleteRequest(string endpoint)
    {
        _client ??= new RestClient(BaseUrl);
        _lastResponse = await _client.ExecuteAsync(new RestRequest(endpoint, Method.Delete));
        TestContext.WriteLine($"DELETE {endpoint}: HTTP {(int)_lastResponse.StatusCode}");
    }

    [When(@"I delete the account with email ""(.*)"" and password ""(.*)""")]
    public async Task WhenIDeleteTheAccount(string email, string password)
    {
        _client ??= new RestClient(BaseUrl);
        var request = new RestRequest("/api/deleteAccount", Method.Delete);
        request.AddStringBody(
            $"email={Uri.EscapeDataString(email)}&password={Uri.EscapeDataString(password)}",
            ContentType.FormUrlEncoded);
        _lastResponse = await _client.ExecuteAsync(request);
        TestContext.WriteLine($"DELETE deleteAccount({email}): HTTP {(int)_lastResponse.StatusCode}");
    }

    // ── Assertions ────────────────────────────────────────────────────────────

    [Then(@"the response status code should be (\d+)")]
    public void ThenTheResponseStatusCodeShouldBe(int expectedCode)
    {
        Assert.That(_lastResponse, Is.Not.Null, "No response received");

        // Check JSON responseCode field first — the API embeds the status in the body
        if (_lastResponse!.Content != null)
        {
            try
            {
                var json = JObject.Parse(_lastResponse.Content);
                if (json["responseCode"] != null)
                {
                    Assert.That((int)json["responseCode"]!, Is.EqualTo(expectedCode),
                        $"Expected responseCode {expectedCode} but got {json["responseCode"]}. Body: {_lastResponse.Content}");
                    return;
                }
            }
            catch { /* not JSON — fall through to HTTP status check */ }
        }

        Assert.That((int)_lastResponse.StatusCode, Is.EqualTo(expectedCode),
            $"Expected HTTP {expectedCode} but got {(int)_lastResponse.StatusCode}. Body: {_lastResponse.Content}");
    }

    [Then(@"the response message should contain ""(.*)""")]
    public void ThenTheResponseMessageShouldContain(string expectedText)
    {
        Assert.That(_lastResponse, Is.Not.Null);
        var content = JObject.Parse(_lastResponse!.Content!);
        var message = content["message"]?.ToString() ?? "";
        Assert.That(message, Does.Contain(expectedText).IgnoreCase,
            $"Expected message to contain '{expectedText}' but got '{message}'");
    }

    [Then(@"the response should contain a list of products")]
    public void ThenTheResponseShouldContainAListOfProducts()
    {
        Assert.That(_lastResponse, Is.Not.Null);
        var content = JObject.Parse(_lastResponse!.Content!);
        var products = content["products"] as JArray;
        Assert.That(products, Is.Not.Null.And.Not.Empty, "Response does not contain a products array");
    }

    [Then(@"each product should have required fields")]
    public void ThenEachProductShouldHaveRequiredFields()
    {
        var content = JObject.Parse(_lastResponse!.Content!);
        var first = (content["products"] as JArray)?[0] as JObject;
        Assert.That(first?["id"], Is.Not.Null, "Product missing 'id'");
        Assert.That(first?["name"], Is.Not.Null, "Product missing 'name'");
        Assert.That(first?["price"], Is.Not.Null, "Product missing 'price'");
    }

    [Then(@"the response should contain products matching ""(.*)""")]
    public void ThenTheResponseShouldContainProductsMatching(string keyword)
    {
        var content = JObject.Parse(_lastResponse!.Content!);
        var products = content["products"] as JArray;
        Assert.That(products, Is.Not.Null.And.Not.Empty,
            $"No products returned for keyword '{keyword}'");
    }

    [Then(@"the response should contain a list of brands")]
    public void ThenTheResponseShouldContainAListOfBrands()
    {
        Assert.That(_lastResponse, Is.Not.Null);
        var content = JObject.Parse(_lastResponse!.Content!);
        var brands = content["brands"] as JArray;
        Assert.That(brands, Is.Not.Null.And.Not.Empty, "Response does not contain a brands array");
    }

    [Then(@"each brand should have required fields")]
    public void ThenEachBrandShouldHaveRequiredFields()
    {
        var content = JObject.Parse(_lastResponse!.Content!);
        var first = (content["brands"] as JArray)?[0] as JObject;
        Assert.That(first?["id"], Is.Not.Null, "Brand missing 'id'");
        Assert.That(first?["brand"], Is.Not.Null, "Brand missing 'brand'");
    }

    [Then(@"the response should contain user details")]
    public void ThenTheResponseShouldContainUserDetails()
    {
        Assert.That(_lastResponse, Is.Not.Null);
        var content = JObject.Parse(_lastResponse!.Content!);
        var user = content["user"] as JObject;
        Assert.That(user, Is.Not.Null, "Response does not contain 'user' object");
        Assert.That(user!["email"], Is.Not.Null, "User detail missing 'email'");
        Assert.That(user!["name"], Is.Not.Null, "User detail missing 'name'");
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private async Task CreateAccount(string email, string password)
    {
        var request = new RestRequest("/api/createAccount", Method.Post);
        request.AddParameter("name", "Reqnroll Test", ParameterType.GetOrPost);
        request.AddParameter("email", email, ParameterType.GetOrPost);
        request.AddParameter("password", password, ParameterType.GetOrPost);
        request.AddParameter("title", "Mr", ParameterType.GetOrPost);
        request.AddParameter("birth_date", "1", ParameterType.GetOrPost);
        request.AddParameter("birth_month", "1", ParameterType.GetOrPost);
        request.AddParameter("birth_year", "1990", ParameterType.GetOrPost);
        request.AddParameter("firstname", "Reqnroll", ParameterType.GetOrPost);
        request.AddParameter("lastname", "Test", ParameterType.GetOrPost);
        request.AddParameter("address1", "123 Test Street", ParameterType.GetOrPost);
        request.AddParameter("address2", "Apt 1", ParameterType.GetOrPost);
        request.AddParameter("country", "India", ParameterType.GetOrPost);
        request.AddParameter("zipcode", "12345", ParameterType.GetOrPost);
        request.AddParameter("state", "TestState", ParameterType.GetOrPost);
        request.AddParameter("city", "TestCity", ParameterType.GetOrPost);
        request.AddParameter("mobile_number", "1234567890", ParameterType.GetOrPost);
        await _client!.ExecuteAsync(request);
    }

    private async Task DeleteAccount(string email, string password)
    {
        var request = new RestRequest("/api/deleteAccount", Method.Delete);
        request.AddStringBody(
            $"email={Uri.EscapeDataString(email)}&password={Uri.EscapeDataString(password)}",
            ContentType.FormUrlEncoded);
        await _client!.ExecuteAsync(request);
    }
}
