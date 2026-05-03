Feature: User API Operations

@api @user @post
Scenario: Successfully get all users
    Given the API is running
    When I make a GET request to "/api/users"
    Then the response status code should be 200
    And the response should contain a list of users

@api @user @post
Scenario: Create a new user
    Given the API is running
    When I make a POST request to "/api/users" with user data:
        | Field         | Value              |
        | name          | John Doe          |
        | email         | john@example.com  |
    Then the response status code should be 201
    And the response should contain the user ID

@api @user @authentication
Scenario: User login with valid credentials
    Given the API is running
    When I make a POST request to "/api/auth/login" with credentials:
        | Field    | Value           |
        | email    | test@test.com   |
        | password | password123     |
    Then the response status code should be 200
    And the response should contain an authentication token
