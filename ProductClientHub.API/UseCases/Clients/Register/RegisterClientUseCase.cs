using FluentValidation.Results;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Clients.Register;

public class RegisterClientUseCase {
	public ResponseClientJson Execute(RequestClientJson clientJson) {
		ValidationResult result = new RegisterClientValidator().Validate(clientJson);

		if (result.IsValid) return new ResponseClientJson { Name = clientJson.Name, id = Guid.Empty };

		List<string> errorMessages = result.Errors.Select(item => item.ErrorMessage).ToList();
		
		throw new ErrorOnValidationException(errorMessages);
	}
}