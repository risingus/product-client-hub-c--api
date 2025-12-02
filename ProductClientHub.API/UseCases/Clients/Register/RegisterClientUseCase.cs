using FluentValidation.Results;
using ProductClientHub.API.Entities;
using ProductClientHub.API.Infrastructure;
using ProductClientHub.API.UseCases.Clients.Validator;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Clients.Register;

public class RegisterClientUseCase {
	public ResponseShortClientJson Execute(RequestClientJson request) {
		Validate(request);
		Client entity = new() { Name = request.Name, Email = request.Email};
		ProductClientHubDbContext dbContext = new();
		dbContext.Clients.Add(entity);
		dbContext.SaveChanges();
		return new ResponseShortClientJson { Name = entity.Name, Id = entity.Id };
	}

	private static void Validate(RequestClientJson clientJson) {
		ValidationResult result = new RequestClientValidator().Validate(clientJson);
		if (result.IsValid) return;
		List<string> errorMessages = result.Errors.Select(item => item.ErrorMessage).ToList();
		throw new ErrorOnValidationException(errorMessages);
	}
}