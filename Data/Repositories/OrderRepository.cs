using AngularDemoAPI.Data.Interfaces;
using AngularDemoAPI.Models.DTOs;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AngularDemoAPI.Data.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly string _connectionString;
        private readonly ILogger<OrderRepository> _logger;

        public OrderRepository(IConfiguration configuration, ILogger<OrderRepository> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException("Connection string not found");
            _logger = logger;
        }

        public async Task<(IEnumerable<OrderGridDto> Data, int TotalCount)> GetOrdersAsync(
            int skip, int take, string? sortColumn, string? sortDirection,
            string? customerFilter, string? countryFilter, string? companyFilter,
            DateTime? orderDateFrom, DateTime? orderDateTo,
            decimal? freightFrom, decimal? freightTo)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                var parameters = new DynamicParameters();
                parameters.Add("@Skip", skip);
                parameters.Add("@Take", take);
                parameters.Add("@SortColumn", sortColumn ?? "OrderDate");
                parameters.Add("@SortDirection", sortDirection ?? "DESC");
                parameters.Add("@CustomerNameFilter", customerFilter);
                parameters.Add("@CountryNameFilter", countryFilter);
                parameters.Add("@CompanyNameFilter", companyFilter);
                parameters.Add("@OrderDateFrom", orderDateFrom);
                parameters.Add("@OrderDateTo", orderDateTo);
                parameters.Add("@FreightFrom", freightFrom);
                parameters.Add("@FreightTo", freightTo);

                using var multi = await connection.QueryMultipleAsync(
                    "sp_GetOrdersGridData",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                var orders = (await multi.ReadAsync<OrderGridDto>()).ToList();
                var totalCount = orders.FirstOrDefault()?.TotalCount ?? 0;

                // Create a custom class to hold both OrderGridDto and TotalCount
                var result = orders.Select(o => new OrderGridDto
                {
                    OrderID = o.OrderID,
                    CustomerID = o.CustomerID,
                    CustomerName = o.CustomerName,
                    OrderDate = o.OrderDate,
                    FreightCost = o.FreightCost,
                    ShipCountryID = o.ShipCountryID,
                    ShipCountry = o.ShipCountry,
                    ShippingCompanyID = o.ShippingCompanyID,
                    ShippingCompany = o.ShippingCompany
                });

                return (result, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting orders");
                throw;
            }
        }
    }
}
