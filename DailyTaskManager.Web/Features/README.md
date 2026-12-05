# Features

The heart of Vertical Slice Architecture. **One folder per feature, one file per use case (slice).**

```
Features/
  Projects/
    CreateProject.cs   ← endpoint + command + validator + handler + DTO, all in one file
    GetProjects.cs     ← endpoint + query + handler + DTO
  Tasks/
    ...
```

Rules:
- A slice contains everything it needs to do its one job.
- Slices do not call each other. Shared code goes to `Common/`.
- Adding a feature = adding a file here. Deleting a feature = deleting its file.
