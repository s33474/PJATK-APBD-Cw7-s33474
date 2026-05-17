using EntityFrameWorkZadanie.DTO;
using EntityFrameWorkZadanie.Exceptions;
using EntityFrameWorkZadanie.Services;
using Microsoft.AspNetCore.Mvc;

namespace EntityFrameWorkZadanie.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PCsController(IPcService service) : ControllerBase {

    [HttpGet]
    public async Task<IActionResult> getAllPcs(CancellationToken cancellationToken) {
        return Ok(await service.getAllPcs(cancellationToken));
    }

    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> getById([FromRoute] int id, CancellationToken cancellationToken) {
        try {
            return Ok(await service.getPcId(id, cancellationToken));
        } catch (NotFoundException e) {
            return NotFound(e.Message);
        }
    }

    [HttpPost("/pcs")]
    public async Task<IActionResult> addNewComputer([FromBody] CreatePCDTO dto, CancellationToken cancellationToken) {

        try {
            return Ok(await service.AddPcToDataBase(dto, cancellationToken));
        }
        catch (Exception e) {
            return BadRequest(e.Message);
        }
    }

    [HttpPut("/pcs/{id:int}")]
    public async Task<IActionResult> modifyComputer([FromRoute] int id, [FromBody] CreatePCDTO dto ,CancellationToken cancellationToken) {

        try
        {
            await service.modifyPC(id, dto, cancellationToken);
            return NoContent();
        } catch (NotFoundException e) {
            return NotFound(e.Message);
        }
    }

    [HttpDelete("/pcs/{id:int}")]
    public async Task<IActionResult> delteCoomputer([FromRoute] int id, CancellationToken cancellationToken) {

        try {
            await  service.deletePc(id, cancellationToken);
            return NoContent();
        } catch (NotFoundException e) {
            return NotFound(e.Message);
        }
    }
}