using System.Net;

namespace ProductClientHub.Exceptions.ExceptionsBase;

public class ErrorOnValidationException : ProductClientHubException {

	private readonly List<string> errors;

	public ErrorOnValidationException(List<string> errorMessages) : base(string.Empty) {
		errors = errorMessages;
	}

	public override List<string> GetErrors() => errors;

	public override HttpStatusCode GetHttpStatusCode() => HttpStatusCode.BadRequest;
}