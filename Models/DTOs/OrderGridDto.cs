namespace AngularDemoAPI.Models.DTOs
{
    public class OrderGridDto
    {
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal FreightCost { get; set; }
        public int ShipCountryID { get; set; }
        public string ShipCountry { get; set; } = string.Empty;
        public int ShippingCompanyID { get; set; }
        public string ShippingCompany { get; set; } = string.Empty;

        public int TotalCount { get; set; }
    }
}
