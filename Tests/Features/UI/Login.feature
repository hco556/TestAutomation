@UI @Login @Smoke
Feature: Login Functionality
    As a user
    I want to be able to login to the application
    So that I can access my account

Background:
    Given I am on the login page

@UI @Positive
Scenario: Successful login with valid credentials
    When I login with username "standard_user" and password "secret_sauce"
    Then I should be logged in successfully
    And I should see the dashboard page

@UI @Negative
Scenario: Login fails with invalid username
    When I login with username "invaliduser" and password "admin123"
    Then I should see an error message "Invalid username or password"
    And I should remain on the login page

@UI @Negative
Scenario: Login fails with invalid password
    When I login with username "admin" and password "wrongpassword"
    Then I should see an error message "Invalid username or password"
    And I should remain on the login page

@UI @Negative
Scenario: Login fails with empty credentials
    When I login with username "" and password ""
    Then the login button should be disabled
    And I should remain on the login page

@UI @Positive
Scenario: Login with Remember Me option
    When I login with username "admin" and password "admin123" and remember me checked
    Then I should be logged in successfully
    And the remember me cookie should be set

@UI @Positive
Scenario Outline: Login with different user roles
    When I login with username "<username>" and password "<password>"
    Then I should be logged in successfully
    And I should see the "<role>" dashboard

    Examples:
    | username | password  | role  |
    | admin    | admin123  | Admin |
    | user     | user123   | User  |
    | manager  | manager123| Manager |

@UI @Functional
Scenario: Forgot password link redirects correctly
    When I click on "Forgot Password" link
    Then I should be redirected to the forgot password page

@UI @Functional
Scenario: Sign up link redirects correctly
    When I click on "Sign Up" link
    Then I should be redirected to the registration page

@UI @Accessibility
Scenario: Password field can be toggled between visible and hidden
    When I enter password "mySecretPass123"
    And I click the show password toggle
    Then the password should be visible
    When I click the show password toggle
    Then the password should be hidden