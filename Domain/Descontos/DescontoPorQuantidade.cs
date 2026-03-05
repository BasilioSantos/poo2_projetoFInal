using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SistemaPedidos.Domain.Entities;
using SistemaPedidos.Domain.Interfaces;

namespace SistemaPedidos.Domain.Descontos;

public class DescontoPorQuantidade : IDesconto
{
    private readonly int _quantidadeMinima;
    private readonly decimal _valorDesconto;

    public string Nome => "DescontoPorQuantidade";

    public DescontoPorQuantidade(int quantidadeMinima, decimal valorDesconto)
    {
        _quantidadeMinima = quantidadeMinima;
        _valorDesconto = valorDesconto;
    }

    public decimal CalcularDesconto(Pedido pedido)
    {
        return pedido.TotalItens() >= _quantidadeMinima
            ? _valorDesconto
            : 0;
    }
}
