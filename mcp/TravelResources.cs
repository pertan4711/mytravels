using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using MyTravels.API.Services;

namespace MyTravels.Mcp.Server.Travels;

public class TravelResources
{
    private readonly ITravelsRepository _travelsRepository;

    public TravelResources(ITravelsRepository travelsRepository)
    {
        _travelsRepository = travelsRepository;
    }


    public const string ResourceTravelUri = "myTravels://travels/{travelId}";
    public const bool includeSubTravels = true;

    [McpServerResource(
        UriTemplate = ResourceTravelUri,
        Name = "GetTravelById",
        Title = "Get Travel By Id",
        MimeType = "application/json")]
    [Description("Retrieves a travel by its unique identifier.")]
    public async Task<string> TravelResource(string travelId, CancellationToken cancellationToken)
    {
        int id = int.Parse(travelId);
        var travel = await _travelsRepository.GetTravelAsync(id, includeSubTravels: includeSubTravels);

        string resources = JsonSerializer.Serialize(travel, McpJsonUtilities.DefaultOptions);

        return resources;
    }


    public const string ResourceTravelsUri = "myTravels://travels/";

    [McpServerResource(
        UriTemplate = ResourceTravelsUri,
        Name = "GetAllTravels",
        Title = "Get Travels",
        MimeType = "application/json")]
    [Description("Get all travels")]
    public async Task<string> TravelsResource(CancellationToken cancellationToken)
    {
        var (travels, paginationMetadata) = await _travelsRepository.GetTravelsAsync(includeSubTravels: includeSubTravels);

        string resources = JsonSerializer.Serialize(travels, McpJsonUtilities.DefaultOptions);

        return resources;
    }
}
