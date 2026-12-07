# Domain

The entities of the application: the "things" the app manages, and their relations.

Planned: `ApplicationUser`, `Project`, `TaskItem`, `Tag`, `Comment`, `Attachment`.

Rules:
- Plain C# classes. No HTTP, no EF Core attributes, no references to `Features/`.
- Shared by all slices, because many features work on the same entities.
