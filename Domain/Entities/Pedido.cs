using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPedidos.Domain.Entities;

public class Pedido
{
    private readonly List<ItemPedido> _itens = new();

    public void AdicionarItem(Produto produto, int quantidade)
    {
        _itens.Add(new ItemPedido(produto, quantidade));
    }

    public decimal TotalBruto()
        => _itens.Sum(i => i.Subtotal());

    public int TotalItens()
        => _itens.Sum(i => i.Quantidade);
}
