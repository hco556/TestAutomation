@UI @UserManagement @Regression
Feature: User Management
    As an administrator
    I want to manage users in the system
    So that I can control user access and permissions

Background:
    Given I am logged in as admin
    And I am on the user management page

@Positive @CRUD
Scenario: Create a new user successfully
    When I click the Add User button
    And I fill in the user form with:
        | Field     | Value                  |
        | Username  | johndoe                |
        | Email     | john.doe@example.com   |
        | FirstName | John                   |
        | LastName  | Doe                    |
        | Role      | User                   |
        | Status    | Active                 |
    And I click Save
    Then the user "johndoe" should be displayed in the table
    And I should see a success message "User created successfully"

@Positive @CRUD
Scenario: Edit an existing user
    Given a user "janedoe" exists in the system
    When I click Edit for user "janedoe"
    And I change the email to "jane.updated@example.com"
    And I change the status to "Inactive"
    And I click Save
    Then the user "janedoe" should have email "jane.updated@example.com"
    And the user "janedoe" should have status "Inactive"

@Positive @CRUD
Scenario: Delete a user
    Given a user "testuser" exists in the system
    When I click Delete for user "testuser"
    And I confirm the deletion
    Then the user "testuser" should not be displayed in the table

@Positive @Search
Scenario: Search for users by username
    Given multiple users exist in the system
    When I search for "john"
    Then I should see only users with "john" in their username

@Positive @Filter
Scenario: Filter users by status
    Given users with different statuses exist
    When I filter by status "Active"
    Then I should see only users with status "Active"

@Positive @Filter
Scenario: Filter users by role
    Given users with different roles exist
    When I filter by role "Admin"
    Then I should see only users with role "Admin"

@Positive @Pagination
Scenario: Navigate through user pages
    Given more than 10 users exist in the system
    When I am on page 1
    Then I should see 10 users
    When I click Next page
    Then I should be on page 2
    And I should see the remaining users

@Negative @Validation
Scenario: Cannot create user with duplicate username
    Given a user "existing" exists in the system
    When I try to create a user with username "existing"
    Then I should see an error message "Username already exists"
    And the user should not be created

@Negative @Validation
Scenario: Cannot create user with invalid email
    When I try to create a user with email "invalid-email"
    Then I should see an error message "Invalid email format"
    And the user should not be created

@Negative @Validation
Scenario Outline: Cannot create user with missing required fields
    When I try to create a user with "<field>" empty
    Then I should see an error message "<errorMessage>"
    And the user should not be created

    Examples:
    | field     | errorMessage                   |
    | Username  | Username is required           |
    | Email     | Email is required              |
    | FirstName | First name is required         |
    | LastName  | Last name is required          |

@Functional
Scenario: View user details
    Given a user "viewuser" exists in the system
    When I click View for user "viewuser"
    Then I should see the user details modal
    And the modal should display all user information

@Functional
Scenario: Cancel user creation
    When I click the Add User button
    And I fill in some user information
    And I click Cancel
    Then the modal should be closed
    And no new user should be created

@Functional
Scenario: Clear all filters
    Given I have applied filters for status and role
    When I click Clear Filters
    Then all users should be displayed
    And all filter selections should be reset