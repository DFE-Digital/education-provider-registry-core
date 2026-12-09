namespace DfE.EducationProviderRegistry.Core.Query.Download.Search.Application.UseCases.Response;

public sealed class SearchDownloadResponse
{
}


// TODO: we only need this until we can update core libs to include below:


//public sealed class UseCaseResponse
//{
//    private UseCaseResponse(bool successfulRequest, string? errorMessage)
//    {
//        SuccessfulRequest = successfulRequest;
//        ErrorMessage = errorMessage;
//    }

//    public static UseCaseResponse Success() =>
//        new(successfulRequest: true, errorMessage: null);

//    public static UseCaseResponse Failure(string error) =>
//        new(successfulRequest: false, error);

//    public bool SuccessfulRequest { get; }

//    public string? ErrorMessage { get; }
//}
