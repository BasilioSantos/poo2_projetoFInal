using Microsoft.Extensions.DependencyInjection;
using SistemaPedidos.Application.Processors;
using SistemaPedidos.Domain.Descontos;
using SistemaPedidos.Domain.Entities;
using SistemaPedidos.Domain.Interfaces;
using SistemaPedidos.Domain.Pagamentos;
using SistemaPedidos.Infrastructure.Logging;
using System.Reflection;


var services = new ServiceCollection();

// Logger
services.AddSingleton<ILogger, ConsoleLogger>();

// Descontos
services.AddSingleton<IDesconto>(new DescontoPercentual(0.10m));
services.AddSingleton<IDesconto>(new DescontoPorQuantidade(5, 20m));

/*
var assembly = typeof(IDesconto).Assembly;

var descontos = Assembly.GetExecutingAssembly()
    .GetTypes()
    .Where(t =>
        typeof(IDesconto).IsAssignableFrom(t) &&
        t.IsClass &&
        !t.IsAbstract &&
        t.Namespace!.Contains("Descontos"));

foreach (var desconto in descontos)
{
    services.AddSingleton(typeof(IDesconto), desconto);
}
*/



string pagamentoArg = args
    .FirstOrDefault(a => a.StartsWith("--pagamento="))
    ?.Split("=")[1]
    ?.ToLower() ?? "pix"; // default

switch (pagamentoArg)
{
    case "cartao":
        services.AddSingleton<IPagamento, PagamentoCartao>();
        break;

    case "pix":
    default:
        services.AddSingleton<IPagamento, PagamentoPix>();
        break;
}

// Processor
services.AddTransient<PedidoProcessor>();

var provider = services.BuildServiceProvider();


var mouse = new Produto(1, "Mouse", 79.90m);
var teclado = new Produto(2, "Teclado", 159.90m);
var headset = new Produto(3, "Headset", 249.90m);

var pedido = new Pedido();
pedido.AdicionarItem(mouse, 2);
pedido.AdicionarItem(teclado, 1);
pedido.AdicionarItem(headset, 2);

var processor = provider.GetRequiredService<PedidoProcessor>();
processor.Processar(pedido);