using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaPedidos.Infrastructure
{
    public static class ArgumentParser
    {
        public static string GetPagamento(string[] args)
        {
            return args
                .FirstOrDefault(a => a.StartsWith("--pagamento="))
                ?.Split("=")[1]
                ?.ToLower() ?? "pix";
        }
    }
}
