Feature: Cart API Operations

@api @cart @add
Scenario: Add product to cart
    Given the API is running
    When I add product with ID "1" to cart with quantity "2"
    Then the response status code should be 200
    And the response should confirm product was added to cart

@api @cart @view
Scenario: View cart contents
    Given the API is running
    And I have added products to my cart
    When I make a GET request to "/api/cart"
    Then the response status code should be 200
    And the response should contain cart items
    And the response should contain total price

@api @cart @remove
Scenario: Remove product from cart
    Given the API is running
    And I have a product in my cart
    When I remove the product from cart
    Then the response status code should be 200
    And the response should confirm product was removed
