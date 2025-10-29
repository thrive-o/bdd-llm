---
applyTo: "**/*.cs"
---

1. always read .feature files and associated step definitions to understand the intended behavior before implementing or modifying code.
2. follow C# coding conventions and best practices, including proper naming conventions, code organization, and commenting.
3. always follow SOLID principles and ensure code is maintainable and testable.
4. never use FluentAssertions for assertions; use NUnit assertions instead.
5. always generate triple-slash documentation comments for Web API controllers and their DTOs, to be used as OpenAPI documentation.
6. always prefer Fluent API style when working with validation libraries like FluentValidation.
7. always follow the structure Web API Controllers > Ports > Domain > Repositories when implementing features.
8. always use event-driven architecture principles when designing systems, ensuring that components communicate through events rather than direct calls.
9. always write unit tests for new features and ensure existing tests pass before submitting changes.
10. always use dependency injection to manage dependencies and promote loose coupling between components.
11. always handle exceptions gracefully and provide meaningful error messages to users.
12. always write error messages in Italian.
13. always ensure that code changes are backward compatible unless explicitly stated otherwise.
14. always use async/await for asynchronous operations to improve performance and responsiveness.
15. always use the CQRS pattern: write with the [Domain]Repo and read with the [Domain]Projection.
16. always use MongoDB for read models and projections.
17. always execute direct call to the [Domanin]Projection only within the Web API Controllers layer.
18. always use direct calls to the [Domain]Repo only within the Domain Service.
