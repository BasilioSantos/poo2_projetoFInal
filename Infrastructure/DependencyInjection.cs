using Microsoft.Extensions.DependencyInjection;
using SistemaPedidos.Application.Processors;
using SistemaPedidos.Domain.Descontos;
using SistemaPedidos.Domain.Interfaces;
using SistemaPedidos.Domain.Pagamentos;
using SistemaPedidos.Infrastructure.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace SistemaPedidos.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDependencias(
            this IServiceCollection services,
            string pagamento)
        {
            // Logger
            services.AddSingleton<ILogger, ConsoleLogger>();

            // Descontos
            services.AddSingleton<IDesconto>(new DescontoPercentual(0.10m));
            services.AddSingleton<IDesconto>(new DescontoPorQuantidade(5, 20m));

            //RegisterDescontos(services);

            // Pagamentos
            switch (pagamento)
            {
                case "cartao":
                    services.AddSingleton<IPagamento, PagamentoCartao>();
                    break;

                default:
                    services.AddSingleton<IPagamento, PagamentoPix>();
                    break;
            }

            // Processor
            services.AddTransient<PedidoProcessor>();

            return services;
        }
        /*
        private static void RegisterDescontos(IServiceCollection services)
        {
            var assembly = typeof(IDesconto).Assembly;

            var descontos = assembly
                .GetTypes()
                .Where(t =>
                    typeof(IDesconto).IsAssignableFrom(t) &&
                    t.IsClass &&
                    !t.IsAbstract);

            foreach (var desconto in descontos)
            {
                services.AddSingleton(typeof(IDesconto), desconto);
            }
        }
        */
    }
}
