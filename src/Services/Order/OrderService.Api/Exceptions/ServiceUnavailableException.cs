namespace OrderService.Api.Exceptions
{
	public class ServiceUnavailableException(string message, Exception? inner = null)
		: Exception(message, inner);
}
