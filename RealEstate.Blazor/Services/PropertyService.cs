using RealEstateBlazor.Models;

namespace RealEstateBlazor.Services
{
	public class PropertyService
	{
		private readonly List<Property> _properties = new()
{
	new Property { Id = 1, Title = "3+1 Daire", City = "İstanbul", District = "Kadıköy", Price = 3500000, IsForSale = true },
	new Property { Id = 2, Title = "2+1 Daire", City = "Ankara", District = "Çankaya", Price = 2200000, IsForSale = true },
	new Property { Id = 3, Title = "Villa", City = "İzmir", District = "Çeşme", Price = 45000, IsForSale = false }
};
		public List<Property> GetAll()
		{
			return _properties;
		}

		public Property? GetById(int id)
		{
			return _properties.FirstOrDefault(x => x.Id == id);
		}
		public List<Property> GetForSale()
		{
			return _properties.Where(x => x.IsForSale).ToList();
		}

		public List<Property> GetForRent()
		{
			return _properties.Where(x => !x.IsForSale).ToList();
		}

	}
}
