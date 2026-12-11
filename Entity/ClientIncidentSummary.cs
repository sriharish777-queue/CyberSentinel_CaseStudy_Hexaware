namespace Entity
{
    public sealed record ClientIncidentSummary(
        int ClientId,
        string CompanyName,
        int IncidentCount);
}