using RagOnDotnet.Api.Models;

namespace RagOnDotnet.Api.Services;

public interface IRagService
{
    Task<AskResponse> AskAsync(AskRequest request);
}
