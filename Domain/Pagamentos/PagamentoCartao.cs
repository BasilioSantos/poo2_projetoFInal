using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SistemaPedidos.Domain.Interfaces;

namespace SistemaPedidos.Domain.Pagamentos;

public class PagamentoCartao : IPagamento
{
    public string Nome => "Cartão";

    public void Pagar(decimal valor)
    {
        Console.WriteLine($"Pagamento via Cartão realizado no valor de {valor:C}");
    }
}
