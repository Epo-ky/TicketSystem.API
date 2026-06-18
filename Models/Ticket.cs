namespace TicketSystem.API.Models;
public class Ticket
{
    public int Id { get; set; }
    public string Titulo { get; set;} = "";
    public string Descricao { get; set; } = "";
    public string Status { get; set; } = "Aberto";
    public DateTime CriadoEm { get; set; } =DateTime.Now;
    public DateTime? AtualizadoEm { get; set; }
}