---
applyTo: "backend/**/*.feature"
---

1. Ensure that each feature file has a clear and descriptive title that summarizes the feature being tested.
2. Use the "Background" section to set up any common preconditions or context needed for the scenarios in the feature file.
3. Write scenarios that are focused and test a single behavior or functionality.
4. Use the Given-When-Then format consistently to structure your scenarios:
   - Given: the initial context or state
   - When: the action or event that triggers the behavior
   - Then: the expected outcome or result
5. use a developer-friendly language that is easy to understand for both technical and non-technical stakeholders.
6. always use Domain Commands and Domain Events when describing actions and outcomes in scenarios.
7. always use the CQRS pattern: write with the [Domain]Repo and read with the [Domain]Projection.
8. always put the step definition in `[FeatureName]Steps` class.
