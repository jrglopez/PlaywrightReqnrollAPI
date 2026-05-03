Feature: Brands API

@api @brands @api3
Scenario: API 3 - Get all brands list
    Given the API is running
    When I make a GET request to "/api/brandsList"
    Then the response status code should be 200
    And the response should contain a list of brands
    And each brand should have required fields

@api @brands @api4
Scenario: API 4 - PUT to brands list is not supported
    Given the API is running
    When I make a PUT request to "/api/brandsList"
    Then the response status code should be 405
    And the response message should contain "not supported"
