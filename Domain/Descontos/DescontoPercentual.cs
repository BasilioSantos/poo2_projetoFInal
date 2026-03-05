using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SistemaPedidos.Domain.Entities;
using SistemaPedidos.Domain.Interfaces;

namespace SistemaPedidos.Domain.Descontos;

public class DescontoPercentual : IDesconto
{
    private readonly decimal _percentual;

    public string Nome => $"DescontoPercentual ({_percentual * 100}%)";

    public DescontoPercentual(decimal percentual)
    {
        _percentual = percentual;
    }

    public decimal CalcularDesconto(Pedido pedido)
        => pedido.TotalBruto() * _percentual;
}