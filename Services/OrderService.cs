using AngularDemoAPI.Models.DTOs;
using AngularDemoAPI.Services.Interfaces;
using Dapper;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Data.ResponseModel;
using Microsoft.Data.SqlClient;
using AngularDemoAPI.Data.Interfaces;
using AngularDemoAPI.Models.DTOs;
using AngularDemoAPI.Services.Interfaces;
using System.Data;

namespace AngularDemoAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<OrderService> _logger;
        private readonly string _connectionString;

        public OrderService(
            IConfiguration configuration,
            ILogger<OrderService> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new ArgumentNullException("Connection string not found");
        }

        public IQueryable<OrderGridDto> GetOrdersQueryable()
        {
            // Create an IQueryable source for DevExtreme DataLoader
            // This uses a custom queryable provider that executes against the database
            var orders = GetAllOrdersFromDatabase();
            return orders.AsQueryable();
        }

        public async Task<LoadResult> LoadOrdersAsync(DataSourceLoadOptionsBase loadOptions)
        {
            try
            {
                // Get the IQueryable source
                var source = await GetOrdersAsQueryableAsync();

                // Use DevExtreme DataSourceLoader to apply all operations
                // This handles filtering, sorting, grouping, paging, and summaries
                var loadResult = await DataSourceLoader.LoadAsync(source, loadOptions);

                return loadResult as LoadResult ?? new LoadResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading orders with DataSourceLoader");
                throw;
            }
        }

        private async Task<IQueryable<OrderGridDto>> GetOrdersAsQueryableAsync()
        {
            using var connection = new SqlConnection(_connectionString);

            // Get all data as IQueryable for DevExtreme to process
            // DevExtreme DataLoader will handle all filtering, sorting, grouping on this IQueryable
            var query = @"
                SELECT 
                    o.OrderID,
                    c.CustomerID,
                    c.CustomerName,
                    o.OrderDate,
                    f.FreightCost,
                    sc.ShipCountryID,
                    sc.CountryName AS ShipCountry,
                    sp.ShippingCompanyID,
                    sp.CompanyName AS ShippingCompany
                FROM Orders o
                INNER JOIN Customers c ON o.CustomerID = c.CustomerID
                INNER JOIN ShippingCountry sc ON o.ShipCountryID = sc.ShipCountryID
                INNER JOIN ShippingCompany sp ON o.ShippingCompanyID = sp.ShippingCompanyID
                INNER JOIN Freight f ON o.OrderID = f.OrderID";

            var orders = await connection.QueryAsync<OrderGridDto>(query);

            // Return as IQueryable for DevExtreme DataLoader to process
            return orders.AsQueryable();
        }

        private List<OrderGridDto> GetAllOrdersFromDatabase()
        {
            using var connection = new SqlConnection(_connectionString);

            var query = @"
                SELECT 
                    o.OrderID,
                    c.CustomerID,
                    c.CustomerName,
                    o.OrderDate,
                    f.FreightCost,
                    sc.ShipCountryID,
                    sc.CountryName AS ShipCountry,
                    sp.ShippingCompanyID,
                    sp.CompanyName AS ShippingCompany
                FROM Orders o
                INNER JOIN Customers c ON o.CustomerID = c.CustomerID
                INNER JOIN ShippingCountry sc ON o.ShipCountryID = sc.ShipCountryID
                INNER JOIN ShippingCompany sp ON o.ShippingCompanyID = sp.ShippingCompanyID
                INNER JOIN Freight f ON o.OrderID = f.OrderID";

            return connection.Query<OrderGridDto>(query).ToList();
        }
    }
}
