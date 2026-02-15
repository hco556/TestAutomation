@API @Petstore @Smoke
Feature: Petstore API Testing
    As a QA engineer
    I want to test the Petstore API
    So that I can verify it works correctly

Background:
	Given I am using the Petstore API

# ===== PET TESTS =====

@Pet @Positive
Scenario: Add a new pet to the store
	When I add a new pet with name "Fluffy" and status "available"
	Then the response should be 200
	And the pet should be created with name "Fluffy"
	And the pet status should be "available"

@Pet @Positive
Scenario: Get pet by ID
	Given a pet with name "Buddy" exists in the store
	When I get the pet by its ID
	Then the response should be 200
	And the pet name should be "Buddy"

@Pet @Positive
Scenario: Update an existing pet
	Given a pet with name "Max" exists in the store
	When I update the pet name to "Maximus"
	Then the response should be 200
	And the pet name should be "Maximus"

@Pet @Positive
Scenario: Find pets by status
	Given multiple pets exist with different statuses
	When I search for pets with status "available"
	Then the response should be 200
	And I should receive a list of available pets
	And all pets should have status "available"

@Pet @Positive
Scenario Outline: Find pets by multiple statuses
	When I search for pets with status "<status>"
	Then the response should be 200
	And I should receive a list of pets

Examples:
	| status    |
	| available |
	| pending   |
	| sold      |

@Pet @Positive
Scenario: Delete a pet
	Given a pet with name "ToDelete" exists in the store
	When I delete the pet
	Then the response should be 200
	And the pet should no longer exist

@Pet @Negative
Scenario: Get non-existent pet returns 404
	When I try to get a pet with ID 999999999
	Then the response should be 404

# ===== STORE/ORDER TESTS =====

@Store @Positive
Scenario: Get store inventory
	When I request the store inventory
	Then the response should be 200
	And I should receive inventory counts by status

@Store @Positive
Scenario: Place an order for a pet
	Given a pet with name "OrderPet" exists in the store
	When I place an order for the pet with quantity 2
	Then the response should be 200
	And the order should be created successfully
	And the order quantity should be 2
	And the order status should be "placed"

@Store @Positive
Scenario: Get order by ID
	Given an order exists in the system
	When I get the order by its ID
	Then the response should be 200
	And the order should contain correct details

@Store @Positive
Scenario: Delete an order
	Given an order exists in the system
	When I delete the order
	Then the response should be 200

@Store @Negative
Scenario: Get non-existent order returns 404
	When I try to get an order with ID 999999999
	Then the response should be 404

# ===== USER TESTS =====

@User @Positive
Scenario: Create a new user
	Given I create a user with username "testuser123"
	Then the response should be 200

@User @Positive
Scenario: Get user by username
	Given a user with username "johndoe" exists
	When I get the user by username "johndoe"
	Then the response should be 200
	And the user username should be "johndoe"

@User @Positive
Scenario: Update user information
	Given a user with username "updateme" exists
	When I update the user's email to "newemail@example.com"
	Then the response should be 200

@User @Positive
Scenario: Delete a user
	Given a user with username "deleteme" exists
	When I delete the user "deleteme"
	Then the response should be 200

@User @Positive
Scenario: Create multiple users with array
	When I create users with array:
		| Username | Email             | FirstName | LastName |
		| user1    | user1@example.com | John      | Doe      |
		| user2    | user2@example.com | Jane      | Smith    |
		| user3    | user3@example.com | Bob       | Wilson   |
	Then the response should be 200

@User @Positive
Scenario: User login and logout
	Given a user with username "logintest" exists
	When I login with username "logintest" and password "testpass" for Petstore
	Then the response should be 200
	And I should receive a session token
	When I logout
	Then the response should be 200

@User @Negative
Scenario: Get non-existent user returns 404
	When I try to get user with username "nonexistentuser999"
	Then the response should be 404

# ===== DATA-DRIVEN TESTS =====

@Pet @DataDriven
Scenario Outline: Add multiple pets with different data
	When I add a new pet with name "<petName>" and status "<status>"
	Then the response should be 200
	And the pet should be created with name "<petName>"
	And the pet status should be "<status>"

Examples:
	| petName | status    |
	| Fluffy  | available |
	| Buddy   | pending   |
	| Max     | sold      |
	| Charlie | available |

# ===== WORKFLOW TESTS =====

@Workflow
Scenario: Complete pet adoption workflow
	When I add a new pet with name "AdoptMe" and status "available"
	Then the pet should be created successfully
	And the response should be 200
	When I get the pet by its ID
	Then the response should be 200
	And the pet name should be "AdoptMe"
	When I search for pets with status "available"
	Then the response should be 200
	And I should receive a list of available pets
	And the pet "AdoptMe" should be in the results
	When I place an order for the pet "AdoptMe"
	Then the order should be created successfully
	When I update the pet "AdoptMe" status to "sold"
	Then the pet status should be "sold"

@Workflow
Scenario: User creates pet and places order
	Given I create a user with username "petowner"
	When I add a new pet with name "MyPet" and status "available"
	And I place an order for the pet as user "petowner"
	Then the order should belong to pet "MyPet"
	And the order should be in "placed" status