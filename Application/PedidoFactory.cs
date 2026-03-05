using SistemaPedidos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPedidos.Application
{
    public static class PedidoFactory
    {
        public static Pedido CriarPedidoDemo()
        {
            var pedido = new Pedido();

            pedido.AdicionarItem(new Produto(1, "Mouse", 79.90m), 2);
            pedido.AdicionarItem(new Produto(2, "Teclado", 159.90m), 1);
            pedido.AdicionarItem(new Produto(3, "Headset", 249.90m), 2);

            return pedido;
        }
    }
}
