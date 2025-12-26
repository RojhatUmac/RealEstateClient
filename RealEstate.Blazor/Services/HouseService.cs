using System.Net.Http.Json;
using RealEstateBlazor.Models;

namespace RealEstateBlazor.Services
{
	public class HouseService
	{
		private readonly HttpClient _http;

		public HouseService(HttpClient http)
		{
			_http = http;
		}

		public async Task<List<House>> GetAll()
		{
			var response =
				await _http.GetFromJsonAsync<ApiResponse<List<House>>>("api/house");

			return response?.Data ?? new List<House>();
		}
	}
}
