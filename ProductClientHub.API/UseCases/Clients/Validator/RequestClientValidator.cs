using FluentValidation;
using ProductClientHub.Communication.Requests;

namespace ProductClientHub.API.UseCases.Clients.Validator;

public class RequestClientValidator : AbstractValidator<RequestClientJson> {
	
	public RequestClientValidator() {
		RuleFor(client => client.Name).NotEmpty().WithMessage("Nome não pode ser vazio");
		RuleFor(client => client.Email).NotEmpty().WithMessage("Email não pode ser vazio").EmailAddress().WithMessage("Email inválido");
	}
}