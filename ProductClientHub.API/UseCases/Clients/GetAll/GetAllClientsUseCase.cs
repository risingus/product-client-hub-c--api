using ProductClientHub.API.Infrastructure;
using ProductClientHub.Communication.Responses;

namespace ProductClientHub.API.UseCases.Clients.GetAll;

public class GetAllClientsUseCase {
	public ResponseAllClientsJson Execute() {
		ProductClientHubDbContext dbContext = new();

		List<ResponseShortClientJson> clients = dbContext.Clients.ToList().Select(client => new ResponseShortClientJson{Name = client.Name, Id = client.Id}).ToList();

		return new ResponseAllClientsJson { Clients = clients };
	}
	
}