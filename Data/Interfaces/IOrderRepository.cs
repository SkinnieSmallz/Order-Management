using AngularDemoAPI.Models.DTOs;

namespace AngularDemoAPI.Data.Interfaces
{
    public interface IOrderRepository
    {
        Task<(IEnumerable<OrderGridDto> Data, int TotalCount)> GetOrdersAsync(
            int skip, int take, string? sortColumn, string? sortDirection,
            string? customerFilter, string? countryFilter, string? companyFilter,
            DateTime? orderDateFrom, DateTime? orderDateTo,
            decimal? freightFrom, decimal? freightTo);
    }
}
