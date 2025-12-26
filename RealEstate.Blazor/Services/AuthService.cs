using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.JSInterop;

namespace RealEstateBlazor.Services;

public class AuthService
{
	private readonly HttpClient _http;
	private readonly IJSRuntime _js;

	public AuthService(HttpClient http, IJSRuntime js)
	{
		_http = http;
		_js = js;
	}

	public async Task<bool> Login(string email, string password)
	{
		var response = await _http.PostAsJsonAsync("api/Auth/login", new
		{
			email,
			password
		});

		if (!response.IsSuccessStatusCode)
			return false;

		var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

		if (result is null || string.IsNullOrEmpty(result.token))
			return false;

		await _js.InvokeVoidAsync("localStorage.setItem", "token", result.token);

		_http.DefaultRequestHeaders.Authorization =
			new AuthenticationHeaderValue("Bearer", result.token);

		return true;
	}

	public async Task<string?> GetToken()
	{
		return await _js.InvokeAsync<string>("localStorage.getItem", "token");
	}

	public async Task Logout()
	{
		await _js.InvokeVoidAsync("localStorage.removeItem", "token");
		_http.DefaultRequestHeaders.Authorization = null;
	}

	public async Task<bool> IsLoggedIn()
	{
		var token = await GetToken();
		return !string.IsNullOrEmpty(token);
	}
}

public class LoginResponse
{
	public string token { get; set; } = "";
}
