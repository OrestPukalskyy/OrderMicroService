namespace OrderMicroService
{
    public class OrderModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsProcessed { get; set; }

        public string TotalPrice { get; set; }
    }
}
