using Reqnroll;
using RestSharp;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

[Binding]
public sealed class ApiSteps
{
    private RestClient? _client;
    private RestResponse? _lastResponse;
    private readonly Dictionary<string, string> _contextData = new();
    private const string BaseUrl = "https://automationexercise.com";

    [BeforeScenario]
    public void BeforeScenario()
    {
        _client = new RestClient(BaseUrl);
        _lastResponse = null;
        _contextData.Clear();
    }

    [AfterScenario]
    public void AfterScenario()
    {
        _client?.Dispose();
    }

    [Given(@"the API is running")]
    public async Task GivenTheApiIsRunning()
    {
        if (_client is null)
        {
            _client = new RestClient(BaseUrl);
        }

        var request = new RestRequest("/api/brands", Method.Get);
        var response = await _client.ExecuteAsync(request);
        
        Assert.That(response.IsSuccessful, Is.True, "API is not running or not responding correctly");
    }

    [When(@"I make a GET request to ""(.*)""")]
    public async Task WhenIMakeAGetRequest(string endpoint)
    {
        if (_client is null)
        {
            _client = new RestClient(BaseUrl);
        }

        var request = new RestRequest(endpoint, Method.Get);
        _lastResponse = await _client.ExecuteAsync(request);
        
        TestContext.WriteLine($"GET {endpoint}: Status {(int)_lastResponse.StatusCode}");
    }

    [When(@"I make a POST request to ""(.*)"" with user data:")]
    public async Task WhenIMakeAPostRequestWithUserData(string endpoint, Table table)
    {
        if (_client is null)
        {
            _client = new RestClient(BaseUrl);
        }

        var userData = new Dictionary<string, string>();
        foreach (var row in table.Rows)
        {
            userData[row["Field"]] = row["Value"];
        }

        var request = new RestRequest(endpoint, Method.Post);
        request.AddJsonBody(userData);
        
        _lastResponse = await _client.ExecuteAsync(request);
        TestContext.WriteLine($"POST {endpoint}: Status {(int)_lastResponse.StatusCode}");
    }

    [When(@"I make a POST request to ""(.*)"" with credentials:")]
    public async Task WhenIMakeAPostRequestWithCredentials(string endpoint, Table table)
    {
        if (_client is null)
        {
            _client = new RestClient(BaseUrl);
        }

        var credentials = new Dictionary<string, string>();
        foreach (var row in table.Rows)
        {
            credentials[row["Field"]] = row["Value"];
        }

        var request = new RestRequest(endpoint, Method.Post);
        request.AddJsonBody(credentials);
        
        _lastResponse = await _client.ExecuteAsync(request);
        TestContext.WriteLine($"POST {endpoint}: Status {(int)_lastResponse.StatusCode}");
    }

    [When(@"I search for products with keyword ""(.*)""")]
    public async Task WhenISearchForProductsWithKeyword(string keyword)
    {
        if (_client is null)
        {
            _client = new RestClient(BaseUrl);
        }

        var request = new RestRequest($"/api/product_search", Method.Post);
        request.AddParameter("search", keyword);
        
        _lastResponse = await _client.ExecuteAsync(request);
        _contextData["searchKeyword"] = keyword;
        TestContext.WriteLine($"Search for '{keyword}': Status {(int)_lastResponse.StatusCode}");
    }

    [When(@"I add product with ID ""(.*)"" to cart with quantity ""(.*)""")]
    public async Task WhenIAddProductToCart(string productId, string quantity)
    {
        if (_client is null)
        {
            _client = new RestClient(BaseUrl);
        }

        var request = new RestRequest("/api/cart", Method.Post);
        request.AddParameter("product_id", productId);
        request.AddParameter("quantity", quantity);
        
        _lastResponse = await _client.ExecuteAsync(request);
        _contextData["lastProductId"] = productId;
        TestContext.WriteLine($"Add product {productId} to cart: Status {(int)_lastResponse.StatusCode}");
    }

    [Given(@"I have added products to my cart")]
    public async Task GivenIHaveAddedProductsToMyCart()
    {
        if (_client is null)
        {
            _client = new RestClient(BaseUrl);
        }

        var request = new RestRequest("/api/cart", Method.Post);
        request.AddParameter("product_id", "1");
        request.AddParameter("quantity", "1");
        
        _lastResponse = await _client.ExecuteAsync(request);
        Assert.That(_lastResponse.IsSuccessful, Is.True, "Failed to add product to cart");
    }

    [Given(@"I have a product in my cart")]
    public async Task GivenIHaveAProductInMyCart()
    {
        await GivenIHaveAddedProductsToMyCart();
    }

    [When(@"I remove the product from cart")]
    public async Task WhenIRemoveTheProductFromCart()
    {
        if (_client is null)
        {
            _client = new RestClient(BaseUrl);
        }

        var productId = _contextData.ContainsKey("lastProductId") ? _contextData["lastProductId"] : "1";
        var request = new RestRequest($"/api/cart/{productId}", Method.Delete);
        
        _lastResponse = await _client.ExecuteAsync(request);
        TestContext.WriteLine($"Remove product from cart: Status {(int)_lastResponse.StatusCode}");
    }

    [Then(@"the response status code should be (\d+)")]
    public void ThenTheResponseStatusCodeShouldBe(int expectedStatusCode)
    {
        Assert.That(_lastResponse, Is.Not.Null, "No response received");
        Assert.That((int)_lastResponse.StatusCode, Is.EqualTo(expectedStatusCode), 
            $"Expected status {expectedStatusCode} but got {(int)_lastResponse.StatusCode}. Response: {_lastResponse.Content}");
    }

    [Then(@"the response should contain a list of users")]
    public void ThenTheResponseShouldContainAListOfUsers()
    {
        Assert.That(_lastResponse, Is.Not.Null, "No response received");
        Assert.That(_lastResponse.IsSuccessful, Is.True, "Response was not successful");
        
        var content = JToken.Parse(_lastResponse.Content!);
        Assert.That(content.Type, Is.EqualTo(JTokenType.Array).Or.EqualTo(JTokenType.Object), 
            "Response should be an array or object");
    }

    [Then(@"the response should contain the user ID")]
    public void ThenTheResponseShouldContainTheUserId()
    {
        Assert.That(_lastResponse, Is.Not.Null);
        var content = JObject.Parse(_lastResponse.Content!);
        Assert.That(content["id"], Is.Not.Null, "Response does not contain user ID");
        _contextData["userId"] = content["id"]?.ToString() ?? "";
    }

    [Then(@"the response should contain an authentication token")]
    public void ThenTheResponseShouldContainAnAuthenticationToken()
    {
        Assert.That(_lastResponse, Is.Not.Null);
        var content = JObject.Parse(_lastResponse.Content!);
        var token = content["token"] ?? content["access_token"];
        Assert.That(token, Is.Not.Null, "Response does not contain authentication token");
        _contextData["authToken"] = token.ToString();
    }

    [Then(@"the response should contain a list of products")]
    public void ThenTheResponseShouldContainAListOfProducts()
    {
        Assert.That(_lastResponse, Is.Not.Null);
        Assert.That(_lastResponse.IsSuccessful, Is.True);
        var content = JToken.Parse(_lastResponse.Content!);
        Assert.That(content.Type, Is.EqualTo(JTokenType.Array).Or.EqualTo(JTokenType.Object));
    }

    [Then(@"each product should have required fields")]
    public void ThenEachProductShouldHaveRequiredFields()
    {
        Assert.That(_lastResponse, Is.Not.Null);
        var content = JObject.Parse(_lastResponse.Content!);
        var products = content["products"] ?? content;
        
        if (products is JArray array && array.Count > 0)
        {
            var firstProduct = array[0] as JObject;
            Assert.That(firstProduct?["id"], Is.Not.Null, "Product missing 'id' field");
            Assert.That(firstProduct?["name"], Is.Not.Null, "Product missing 'name' field");
        }
    }

    [Then(@"the response should contain products matching ""(.*)""")]
    public void ThenTheResponseShouldContainProductsMatching(string keyword)
    {
        Assert.That(_lastResponse, Is.Not.Null);
        Assert.That(_lastResponse.IsSuccessful, Is.True);
        var content = JObject.Parse(_lastResponse.Content!);
        var products = content["products"] as JArray;
        
        Assert.That(products, Is.Not.Null.And.Not.Empty, $"No products found matching '{keyword}'");
    }

    [Then(@"the response should contain product name")]
    public void ThenTheResponseShouldContainProductName()
    {
        Assert.That(_lastResponse, Is.Not.Null);
        var content = JObject.Parse(_lastResponse.Content!);
        Assert.That(content["name"] ?? content["product_name"], Is.Not.Null, 
            "Response does not contain product name");
    }

    [Then(@"the response should contain product price")]
    public void ThenTheResponseShouldContainProductPrice()
    {
        Assert.That(_lastResponse, Is.Not.Null);
        var content = JObject.Parse(_lastResponse.Content!);
        Assert.That(content["price"] ?? content["product_price"], Is.Not.Null, 
            "Response does not contain product price");
    }

    [Then(@"the response should contain product description")]
    public void ThenTheResponseShouldContainProductDescription()
    {
        Assert.That(_lastResponse, Is.Not.Null);
        var content = JObject.Parse(_lastResponse.Content!);
        var description = content["description"] ?? content["product_description"];
        Assert.That(description, Is.Not.Null, "Response does not contain product description");
    }

    [Then(@"the response should confirm product was added to cart")]
    public void ThenTheResponseShouldConfirmProductWasAddedToCart()
    {
        Assert.That(_lastResponse, Is.Not.Null);
        Assert.That(_lastResponse.IsSuccessful, Is.True, "Failed to add product to cart");
        var content = JObject.Parse(_lastResponse.Content!);
        var message = content["message"] ?? content["status"];
        Assert.That(message?.ToString().ToLower(), Does.Contain("added").Or.Contain("success"), 
            "Response does not confirm product was added");
    }

    [Then(@"the response should contain cart items")]
    public void ThenTheResponseShouldContainCartItems()
    {
        Assert.That(_lastResponse, Is.Not.Null);
        var content = JObject.Parse(_lastResponse.Content!);
        var items = content["items"] ?? content["products"] ?? content["cart"];
        Assert.That(items, Is.Not.Null, "Response does not contain cart items");
    }

    [Then(@"the response should contain total price")]
    public void ThenTheResponseShouldContainTotalPrice()
    {
        Assert.That(_lastResponse, Is.Not.Null);
        var content = JObject.Parse(_lastResponse.Content!);
        var total = content["total"] ?? content["total_price"] ?? content["subtotal"];
        Assert.That(total, Is.Not.Null, "Response does not contain total price");
    }

    [Then(@"the response should confirm product was removed")]
    public void ThenTheResponseShouldConfirmProductWasRemoved()
    {
        Assert.That(_lastResponse, Is.Not.Null);
        Assert.That(_lastResponse.IsSuccessful, Is.True, "Failed to remove product from cart");
        var content = JObject.Parse(_lastResponse.Content!);
        var message = content["message"] ?? content["status"];
        Assert.That(message?.ToString().ToLower(), Does.Contain("removed").Or.Contain("success"), 
            "Response does not confirm product was removed");
    }
}
