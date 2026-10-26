Feature: Login

Simple login logic to test how Gherkin works

Scenario Outline: login attempt
    Given username is "<username>"
    And password is "<password>"
    When credentials are entered
    Then login is "<successful>"

    Examples: 
    |username   |password   |successful |
    |admin      |admin123   |true       |
    |user       |user123    |true       |
    |admin      |aaaa       |false      |
    |user       |uuuu       |false      |