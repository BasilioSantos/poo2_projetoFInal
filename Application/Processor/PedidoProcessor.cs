using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SistemaPedidos.Domain.Entities;
using SistemaPedidos.Domain.Interfaces;
using SistemaPedidos.Infrastructure.Logging;

namespace SistemaPedidos.Application.Processors;

public class PedidoProcessor : PedidoProcessorBase
{
    private readonly IEnumerable<IDesconto> _descontos;
    private readonly IPagamento _pagamento;
    private readonly ILogger _logger;

    public PedidoProcessor(
        IEnumerable<IDesconto> descontos,
        IPagamento pagamento,
        ILogger logger)
    {
        _descontos = descontos;
        _pagamento = pagamento;
        _logger = logger;
    }

    protected override void ValidarPedido(Pedido pedido)
    {
        if (pedido.TotalItens()<=0)
            throw new InvalidOperationException("Pedido sem itens");
    }

    protected override decimal CalcularTotalBruto(Pedido pedido)
        => pedido.TotalBruto();

    protected override decimal CalcularDescontos(Pedido pedido)
    {
        decimal totalDescontos = 0;

        _logger.Info("Descontos aplicados:");

        foreach (var desconto in _descontos)
        {
            var valor = desconto.CalcularDesconto(pedido);

            if (valor > 0)
            {
                _logger.Info($" - {desconto.Nome}: {valor:C}");
                totalDescontos += valor;
            }
        }

        return totalDescontos;
    }

    protected override decimal CalcularTotalFinal(decimal bruto, decimal descontos)
        => bruto - descontos;

    protected override void RealizarPagamento(decimal valorFinal)
    {
        _pagamento.Pagar(valorFinal);
    }

    protected override void RegistrarLog(decimal bruto, decimal descontos, decimal totalFinal)
    {
        _logger.Info($"Total bruto: {bruto:C}");
        _logger.Info($"Total descontos: {descontos:C}");
        _logger.Info($"Total final: {totalFinal:C}");
        _logger.Info($"Pagamento: {_pagamento.Nome}");
        _logger.Info("Status: Pago com sucesso");
    }
}
