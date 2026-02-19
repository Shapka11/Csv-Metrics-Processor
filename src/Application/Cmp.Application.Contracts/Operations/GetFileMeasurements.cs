using Application.Contracts.Models;

namespace Application.Contracts.Operations;

public static class GetFileMeasurements
{
    public sealed record Request(string FileName);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(MeasurementListDto Measurements) : Response;

        public sealed record Failure(string ErrorMessage) : Response;
    }
}