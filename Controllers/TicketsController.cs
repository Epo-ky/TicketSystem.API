using Microsoft.AspNetCore.Mvc;
using TicketSystem.API.Models;    

namespace TicketSystem.API.Controllers;


[ApiController] 
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private static List<Ticket> _tickets = new ()
    {
        new Ticket {Id=1, Titulo= "Erro no login", Descricao="Usuario nao consegue logar", Status="aberto"},
        new Ticket {Id=2, Titulo= "Tela em branco", Descricao="Dashboard nao carrega", Status="em_andamento"},
        new Ticket {Id=3, Titulo= "Botao Quebrado", Descricao="Botao de salvar nao funciona", Status="fechado"}
    };

    [HttpGet]
    public IActionResult GetALL() => Ok(_tickets);

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var ticket = _tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null)
            return Ok();

        return Ok(ticket);
    }

    [HttpPost]
    public IActionResult Create(Ticket ticket)
    {
        ticket.Id = _tickets.Max(t => t.Id) + 1;
        _tickets.Add(ticket);
        return CreatedAtAction(nameof(Get), new { id = ticket.Id }, ticket);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Ticket updated)

    {
        var ticket = _tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null) return NotFound();
        ticket.Titulo = updated.Titulo;
        ticket.Descricao = updated.Descricao;
        ticket.Status = updated.Status;
        ticket.AtualizadoEm = DateTime.Now;
        return Ok(ticket);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var ticket = _tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null) return NotFound();

        _tickets.Remove(ticket);
        return NoContent();
    }
}