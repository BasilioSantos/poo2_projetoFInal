using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SistemaPedidos.Domain.Interfaces;

namespace SistemaPedidos.Domain.Pagamentos;

public class PagamentoPix : IPagamento
{
    public string Nome => "Pix";

    public void Pagar(decimal valor)
    {
        Console.WriteLine($"Pagamento via Pix realizado no valor de {valor:C}");
    }
}
