Feature: Product API Operations

@api @product @get
Scenario: Get all products from API
    Given the API is running
    When I make a GET request to "/api/products"
    Then the response status code should be 200
    And the response should contain a list of products
    And each product should have required fields

@api @product @search
Scenario: Search for products by name
    Given the API is running
    When I search for products with keyword "shirt"
    Then the response status code should be 200
    And the response should contain products matching "shirt"

@api @product @details
Scenario: Get product details
    Given the API is running
    When I make a GET request to "/api/product/1"
    Then the response status code should be 200
    And the response should contain product name
    And the response should contain product price
    And the response should contain product description
