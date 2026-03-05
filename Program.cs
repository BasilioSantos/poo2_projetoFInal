using Microsoft.Extensions.DependencyInjection;
using SistemaPedidos.Application;
using SistemaPedidos.Application.Processors;
using SistemaPedidos.Domain.Entities;
using SistemaPedidos.Infrastructure;

var services = new ServiceCollection();

var pagamento = ArgumentParser.GetPagamento(args);

services.AddDependencias(pagamento);

var provider = services.BuildServiceProvider();

var processor = provider.GetRequiredService<PedidoProcessor>();
processor.Processar(PedidoFactory.CriarPedidoDemo());