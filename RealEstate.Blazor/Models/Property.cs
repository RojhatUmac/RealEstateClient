namespace RealEstateBlazor.Models
{
	public class Property
	{
		public int Id { get; set; }
		public string Title { get; set; } = string.Empty;
		public string City { get; set; } = string.Empty;
		public string District { get; set; } = string.Empty;
		public decimal Price { get; set; }
		public bool IsForSale { get; set; }
	}
}
