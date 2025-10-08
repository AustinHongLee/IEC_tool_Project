using System.Collections.Generic;
using System.Threading.Tasks;
using Kiosk.Wpf.Models;

namespace Kiosk.Wpf.Services.Api
{
    public interface IApiClient
    {
        Task<IReadOnlyList<MenuItem>> GetMenuAsync();
        Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest request);
    }
}
