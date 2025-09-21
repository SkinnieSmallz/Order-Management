using AngularDemoAPI.Models;
using AngularDemoAPI.Models.DTOs;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;

namespace AngularDemoAPI.Services.Interfaces
{
    public interface IOrderService
    {
        IQueryable<OrderGridDto> GetOrdersQueryable();
        Task<LoadResult> LoadOrdersAsync(DataSourceLoadOptionsBase loadOptions);
    }
}
