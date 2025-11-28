using Microsoft.AspNetCore.Mvc;
using ProductClientHub.API.UseCases.Clients.Register;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Communication.Responses;

namespace ProductClientHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase {
	
	[HttpPost]
	[ProducesResponseType(typeof(ResponseClientJson), StatusCodes.Status201Created)]
	[ProducesResponseType(typeof(ResponseErrorMessageJson), StatusCodes.Status400BadRequest)]
	[ProducesResponseType(typeof(ResponseErrorMessageJson), StatusCodes.Status500InternalServerError)]
	public IActionResult Register([FromBody]RequestClientJson request) {
			ResponseClientJson newClient = new RegisterClientUseCase().Execute(request);
			return Created(string.Empty, newClient);
	}

	[HttpPut]
	public IActionResult Update() {
		return Ok();
	}

	[HttpGet]
	public IActionResult GetAll() {
		return Ok();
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