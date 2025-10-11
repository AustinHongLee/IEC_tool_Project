using System.Collections.Generic;
using System.Threading.Tasks;
using Kiosk.Wpf.Models;

namespace Kiosk.Wpf.Services.Api
{
    public interface IApiClient
    {
        Task<IReadOnlyList<MenuItem>> GetMenuAsync();
        Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest request);
        Task<FittingCatalogItem> GetFittingCatalogAsync();
        Task<FittingDictionary> GetFittingDictionaryAsync();
        Task<ComputeResponse> ComputeFittingAsync(string nps, string sch);
        Task<FittingSubmitResponse> SubmitFittingRequestsAsync(IReadOnlyList<FittingRequestItem> items);
        Task<AuthLoginResponse> LoginAsync(string username, string password);
    }
}
