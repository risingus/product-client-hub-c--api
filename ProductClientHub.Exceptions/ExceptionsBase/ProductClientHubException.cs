using System.Net;

namespace ProductClientHub.Exceptions.ExceptionsBase;

public abstract class ProductClientHubException : SystemException {
	public ProductClientHubException(string erroMessage) : base(erroMessage) {
		
	}

	public abstract List<string> GetErrors();
	public abstract HttpStatusCode GetHttpStatusCode();
}