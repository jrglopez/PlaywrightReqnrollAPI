Feature: Products API

@api @products @api1
Scenario: API 1 - Get all products list
    Given the API is running
    When I make a GET request to "/api/productsList"
    Then the response status code should be 200
    And the response should contain a list of products
    And each product should have required fields

@api @products @api2
Scenario: API 2 - POST to products list is not supported
    Given the API is running
    When I make a POST request to "/api/productsList"
    Then the response status code should be 405
    And the response message should contain "not supported"

@api @products @api5
Scenario: API 5 - Search products by name
    Given the API is running
    When I search for products with keyword "shirt"
    Then the response status code should be 200
    And the response should contain products matching "shirt"

@api @products @api6
Scenario: API 6 - Search products without required parameter returns error
    Given the API is running
    When I search for products without a keyword
    Then the response status code should be 400
    And the response message should contain "search_product parameter is missing"
