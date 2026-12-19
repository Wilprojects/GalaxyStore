using System.ComponentModel.DataAnnotations;

namespace Tienda.Models;

public class Cliente
{
    public int Id { get; set; }
    
    [MaxLength(250)]
    public string Nombre { get; set; } = string.Empty;

    public List<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
