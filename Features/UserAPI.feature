Feature: User API

@api @user @api11
Scenario: API 11 - Create a new user account
    Given the API is running
    And the test user account does not exist
    When I create a new user account:
        | Field         | Value                  |
        | name          | Reqnroll Test          |
        | email         | reqnroll_api@test.com  |
        | password      | Password123!           |
        | title         | Mr                     |
        | birth_date    | 1                      |
        | birth_month   | 1                      |
        | birth_year    | 1990                   |
        | firstname     | Reqnroll               |
        | lastname      | Test                   |
        | address1      | 123 Test Street        |
        | address2      | Apt 1                  |
        | country       | India                  |
        | zipcode       | 12345                  |
        | state         | TestState              |
        | city          | TestCity               |
        | mobile_number | 1234567890             |
    Then the response status code should be 201
    And the response message should contain "User created"

@api @user @api7
Scenario: API 7 - Verify login with valid credentials
    Given the API is running
    And a user account exists with email "reqnroll_api@test.com" and password "Password123!"
    When I verify login with credentials:
        | Field    | Value                  |
        | email    | reqnroll_api@test.com  |
        | password | Password123!           |
    Then the response status code should be 200
    And the response message should contain "User exists"

@api @user @api8
Scenario: API 8 - Verify login without email parameter returns error
    Given the API is running
    When I verify login with only password "Password123!"
    Then the response status code should be 400
    And the response message should contain "parameter is missing"

@api @user @api9
Scenario: API 9 - DELETE to verify login endpoint is not supported
    Given the API is running
    When I make a DELETE request to "/api/verifyLogin"
    Then the response status code should be 405
    And the response message should contain "not supported"

@api @user @api10
Scenario: API 10 - Verify login with invalid credentials returns user not found
    Given the API is running
    When I verify login with credentials:
        | Field    | Value                      |
        | email    | nobody_xyz_abc@nowhere.com |
        | password | wrongpassword              |
    Then the response status code should be 404
    And the response message should contain "User not found"

@api @user @api13
Scenario: API 13 - Update user account
    Given the API is running
    And a user account exists with email "reqnroll_api@test.com" and password "Password123!"
    When I update the user account with:
        | Field         | Value                  |
        | name          | Reqnroll Updated       |
        | email         | reqnroll_api@test.com  |
        | password      | Password123!           |
        | title         | Mrs                    |
        | birth_date    | 2                      |
        | birth_month   | 6                      |
        | birth_year    | 1991                   |
        | firstname     | Updated                |
        | lastname      | User                   |
        | address1      | 456 Updated Street     |
        | address2      | Suite 2                |
        | country       | India                  |
        | zipcode       | 54321                  |
        | state         | UpdatedState           |
        | city          | UpdatedCity            |
        | mobile_number | 9876543210             |
    Then the response status code should be 200
    And the response message should contain "User updated"

@api @user @api14
Scenario: API 14 - Get user detail by email
    Given the API is running
    And a user account exists with email "reqnroll_api@test.com" and password "Password123!"
    When I get user details for email "reqnroll_api@test.com"
    Then the response status code should be 200
    And the response should contain user details

@api @user @api12
Scenario: API 12 - Delete user account
    Given the API is running
    And a user account exists with email "reqnroll_api@test.com" and password "Password123!"
    When I delete the account with email "reqnroll_api@test.com" and password "Password123!"
    Then the response status code should be 200
    And the response message should contain "Account deleted"
