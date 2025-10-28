Feature: Order List
Expose the web API for retrieving a list of orders for a user
to serve the frontend order list component.

  Background:
    Given the API is running
    And the user is authenticated

  Scenario: Retrieve recent orders for a regular user
    Given the user "user123" has the following orders:
      | orderNumber | date       | totalAmount |
      | ORD-001     | 2025-10-27 |       45.50 |
      | ORD-002     | 2025-10-26 |       32.00 |
      | ORD-003     | 2025-10-25 |       78.90 |
    When the GetUserOrders command is executed for user "user123"
    Then the OrdersRetrieved event is raised
    And the response should contain 3 orders
    And each order should include orderNumber, date, and totalAmount

  Scenario: Retrieve orders when user has no orders
    Given the user "user456" has no orders
    When the GetUserOrders command is executed for user "user456"
    Then the OrdersRetrieved event is raised
    And the response should contain 0 orders

  Scenario: Admin retrieves all orders in the system
    Given the user "admin123" is an admin
    And the system has the following orders:
      | orderNumber | userId  | date       | totalAmount |
      | ORD-001     | user123 | 2025-10-27 |       45.50 |
      | ORD-002     | user456 | 2025-10-26 |       32.00 |
      | ORD-003     | user789 | 2025-10-25 |       78.90 |
    When the GetAllOrders command is executed by admin "admin123"
    Then the AllOrdersRetrieved event is raised
    And the response should contain 3 orders
    And each order should include orderNumber, userId, date, and totalAmount

  Scenario: API returns order list with correct structure
    Given the user "user123" has orders
    When the GetUserOrders command is executed for user "user123"
    Then the OrdersRetrieved event is raised
    And the response should have status code 200
    And the response content type should be "application/json"
    And each order in the response should have the required fields:
      | field       |
      | orderNumber |
      | date        |
      | totalAmount |
