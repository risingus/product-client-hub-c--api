using ProductClientHub.API.Entities;
using ProductClientHub.API.Infrastructure;
using ProductClientHub.API.UseCases.Clients.Validator;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Exceptions.ExceptionsBase;
using ValidationResult = FluentValidation.Results.ValidationResult;

namespace ProductClientHub.API.UseCases.Clients.Update;

public class UpdateClientUseCase {
	public void Execute(Guid clientId, RequestClientJson request) {
		Validate(request);
		ProductClientHubDbContext dbContext = new ();
		Client? entity = dbContext.Clients.FirstOrDefault(client => client.Id == clientId);

		if (entity is null) {
			throw new NotFoundException("Cliente não encontrado.");
		}

		entity.Name = request.Name;
		entity.Email = request.Email;

		dbContext.Clients.Update(entity);
		dbContext.SaveChanges();
	}
	
	private static void Validate(RequestClientJson clientJson) {
		ValidationResult result = new RequestClientValidator().Validate(clientJson);
		if (result.IsValid) return;
		List<string> errorMessages = result.Errors.Select(item => item.ErrorMessage).ToList();
		throw new ErrorOnValidationException(errorMessages);
	}
	
}