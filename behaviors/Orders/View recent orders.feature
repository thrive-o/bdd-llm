Feature: View recent orders
  As a user
  I want to view my recent orders
  So that I can keep track of my purchases

  Scenario: View recent orders on the orders page
    Given I am logged in as a user
    When I navigate to the orders page
    Then I should see a list of my recent orders
    And each order should display the order number, date, and total amount

  Scenario: No recent orders available
    Given I am logged in as a user with no recent orders
    When I navigate to the orders page
    Then I should see a message indicating that there are no recent orders
