namespace AngularDemoAPI.Models.Entities
{
    public class Order
    {
        public int OrderID { get; set; }
        public int CustomerID { get; set; }
        public DateTime OrderDate { get; set; }
        public int ShipCountryID { get; set; }
        public int ShippingCompanyID { get; set; }
    }
}
