@API @Authentication @Smoke
Feature: Authentication API
    As a developer
    I want to test the authentication endpoints
    So that I can ensure login and authentication work correctly

@Positive
Scenario: Successful login returns access token
    When I send a login request with username "admin" and password "admin123"
    Then the response status code should be 200
    And the response should contain "accessToken"
    And the response should contain "refreshToken"
    And the access token should not be empty

@Negative
Scenario: Login fails with invalid credentials
    When I send a login request with username "invalid" and password "wrong"
    Then the response status code should be 401
    And the response should contain an error message

@Negative
Scenario: Login fails with empty username
    When I send a login request with username "" and password "admin123"
    Then the response status code should be 400
    And the response should contain "Username is required"

@Negative
Scenario: Login fails with empty password
    When I send a login request with username "admin" and password ""
    Then the response status code should be 400
    And the response should contain "Password is required"

@Positive
Scenario: Refresh token returns new access token
    Given I am authenticated as "admin"
    When I send a refresh token request
    Then the response status code should be 200
    And the response should contain a new "accessToken"

@Positive
Scenario: Get current user with valid token
    Given I am authenticated as "admin"
    When I send a get current user request
    Then the response status code should be 200
    And the response should contain "username"
    And the username should be "admin"

@Negative
Scenario: Get current user fails without authentication
    When I send a get current user request without token
    Then the response status code should be 401
    And the response should contain "Unauthorized"

@Positive
Scenario: Logout successfully
    Given I am authenticated as "admin"
    When I send a logout request
    Then the response status code should be 200
    And the token should be invalidated

@Positive
Scenario: Register new user successfully
    When I send a registration request with:
        | Field           | Value                  |
        | Username        | newuser123             |
        | Email           | newuser@example.com    |
        | Password        | SecurePass123!         |
        | ConfirmPassword | SecurePass123!         |
        | FirstName       | New                    |
        | LastName        | User                   |
    Then the response status code should be 201
    And the response should contain "userId"
    And the response should contain "message"

@Negative
Scenario: Registration fails with existing username
    Given a user with username "existing" exists
    When I send a registration request with username "existing"
    Then the response status code should be 409
    And the response should contain "Username already exists"

@Negative
Scenario: Registration fails with weak password
    When I send a registration request with password "weak"
    Then the response status code should be 400
    And the response should contain "Password does not meet requirements"

@Positive
Scenario: Verify token is valid
    Given I am authenticated as "admin"
    When I send a verify token request
    Then the response status code should be 200
    And the response should indicate token is valid

@Negative
Scenario: Verify token fails with invalid token
    When I send a verify token request with invalid token
    Then the response status code should be 401
    And the response should indicate token is invalid