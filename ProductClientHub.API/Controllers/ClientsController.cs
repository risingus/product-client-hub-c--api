using Microsoft.AspNetCore.Mvc;
using ProductClientHub.API.UseCases.Clients.GetAll;
using ProductClientHub.API.UseCases.Clients.Register;
using ProductClientHub.API.UseCases.Clients.Update;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;

namespace ProductClientHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase {
	
	[HttpPost]
	[ProducesResponseType(typeof(ResponseShortClientJson), StatusCodes.Status201Created)]
	[ProducesResponseType(typeof(ResponseErrorMessageJson), StatusCodes.Status400BadRequest)]
	[ProducesResponseType(typeof(ResponseErrorMessageJson), StatusCodes.Status500InternalServerError)]
	public IActionResult Register([FromBody]RequestClientJson request) {
			ResponseShortClientJson newShortClient = new RegisterClientUseCase().Execute(request);
			return Created(string.Empty, newShortClient);
	}

	[HttpPut("{id:guid}")]
	[ProducesResponseType(StatusCodes.Status204NoContent)]
	[ProducesResponseType(typeof(ResponseErrorMessageJson), StatusCodes.Status500InternalServerError)]
	[ProducesResponseType(typeof(ResponseErrorMessageJson), StatusCodes.Status400BadRequest)]
	[ProducesResponseType(typeof(ResponseErrorMessageJson), StatusCodes.Status404NotFound)]
	public IActionResult Update([FromRoute] Guid id,[FromBody]RequestClientJson request) {
		new UpdateClientUseCase().Execute(id, request);
		return NoContent();
	}

	[HttpGet]
	[ProducesResponseType(typeof(List<ResponseShortClientJson>), StatusCodes.Status200OK)]
	[ProducesResponseType(typeof(ResponseErrorMessageJson), StatusCodes.Status500InternalServerError)]
	public IActionResult GetAll() {
		return Ok(new GetAllClientsUseCase().Execute().Clients.ToList());
	}

	[HttpGet]
	[Route("{id:guid}")]
	public IActionResult GetById([FromRoute]Guid id) {
		return Ok();
	}

	[HttpDelete]
	public IActionResult Delete() {
		return Ok();
	}
}