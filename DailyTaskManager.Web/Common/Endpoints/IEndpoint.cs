namespace DailyTaskManager.Web.Common.Endpoints;

/// <summary>
/// Implemented by every slice's endpoint. It maps the slice's route(s).
/// All IEndpoint classes are found and mapped automatically (see EndpointExtensions),
/// so a new slice never needs a line in Program.cs.
/// </summary>
public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}
