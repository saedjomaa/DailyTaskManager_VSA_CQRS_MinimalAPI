# Features

The heart of Vertical Slice Architecture. **One folder per feature, one sub-folder per use case (slice),
one file per part** — the same layout as the Carter template.

```
Features/
  Projects/
    ProjectErrors.cs                    ← errors shared by the slices of this feature
    ProjectRules.cs                     ← validation rules shared by Create/Update
    CreateProject/
      CreateProjectCommand.cs           ← the request (ICommand<CreateProjectResponse>)
      CreateProjectCommandValidator.cs  ← FluentValidation rules
      CreateProjectCommandHandler.cs    ← the logic
      CreateProjectResponse.cs          ← what the client gets back
      CreateProjectEndpoint.cs          ← the route (IEndpoint)
    GetProjects/
      GetProjectsQuery.cs, GetProjectsQueryValidator.cs, GetProjectsQueryHandler.cs,
      GetProjectsResponse.cs, GetProjectsEndpoint.cs
  Tasks/
    ...
```

Naming: `{Slice}Command`/`{Slice}Query`, `...Validator`, `...Handler`, `{Slice}Response`, `{Slice}Endpoint`;
a JSON body that differs from the command is `{Slice}Request`. Namespace = folder
(`DailyTaskManager.Web.Features.Projects.CreateProject`).

Rules:
- A slice folder contains everything it needs to do its one job.
- Slices do not call each other. Generic shared code goes to `Common/`; rules/errors shared by the slices of ONE
  feature live in that feature's folder (`internal`).
- Adding a use case = adding a folder here. Deleting a use case = deleting its folder.
