# 🛒 Sistema de Pedidos e Pagamentos Extensível

Projeto desenvolvido para demonstrar aplicação prática de:

* Programação Orientada a Objetos (POO)
* SOLID (SRP, OCP, DIP)
* Template Method
* Injeção de Dependência (DI)
* Uso de Generics
* Arquitetura em camadas (Domain / Application / Infrastructure)

---

# 📁 Estrutura do Projeto

```
SistemaPedidos
│
├── Domain
│   ├── Entities
│   ├── Interfaces
│   ├── Descontos
│   └── Pagamentos
│
├── Application
│   └── Processors
│
├── Infrastructure
│   ├── Logging
│   └── Repository
│
└── Program.cs
```

---

# 🧠 Conceitos Aplicados

## ✅ SRP (Single Responsibility Principle)

Cada classe possui responsabilidade única:

* Entidades representam regras de negócio
* Descontos apenas calculam desconto
* Pagamentos apenas executam pagamento
* Processor coordena o fluxo

## ✅ OCP (Open/Closed Principle)

Novos descontos podem ser adicionados sem alterar o `PedidoProcessor`.

## ✅ DIP (Dependency Inversion Principle)

O `PedidoProcessor` depende de:

* `IEnumerable<IDesconto>`
* `IPagamento`
* `ILogger`

Nunca de implementações concretas.

## ✅ Template Method

A classe `PedidoProcessorBase` define o fluxo fixo:

1. Validar pedido
2. Calcular total bruto
3. Calcular descontos
4. Calcular total final
5. Efetuar pagamento
6. Registrar log

---

# ⚙️ Requisitos

* .NET 8 (ou superior)
* SDK instalado

Verifique com:

```bash
dotnet --version
```

---

# ▶️ Como Executar

1. Clone o repositório ou baixe o projeto
2. Acesse a pasta raiz do projeto
3. Execute:

```bash
dotnet restore
dotnet run
```

---

# 🧪 Cenário Executado

## Produtos criados:

| Produto | Preço  |
| ------- | ------ |
| Mouse   | 79,90  |
| Teclado | 159,90 |
| Headset | 249,90 |

## Pedido:

* Mouse x2
* Teclado x1
* Headset x2

Total de itens = **5**
→ Ativa desconto por quantidade.

## Descontos registrados via DI:

* 10% percentual
* R$ 20,00 por quantidade ≥ 5 itens

## Forma de pagamento configurada:

* Pix (configurável via DI)

---

# 📤 Exemplo de Saída Esperada

```
Descontos aplicados:
 - DescontoPercentual (10%): R$ 81,85
 - DescontoPorQuantidade: R$ 20,00
Total bruto: R$ 818,50
Total descontos: R$ 101,85
Total final: R$ 716,65
Pagamento: Pix
Status: Pago com sucesso
```

---

# 🔧 Como Alterar Forma de Pagamento

No `Program.cs`, altere o registro no container:

```csharp
services.AddSingleton<IPagamento, PagamentoCartao>();
```

Sem modificar nenhuma outra parte do sistema.

---

# ➕ Como Adicionar Novo Desconto

1. Criar uma classe implementando `IDesconto`
2. Registrar no container:

```csharp
services.AddSingleton<IDesconto, MeuNovoDesconto>();
```

Nenhuma alteração no `PedidoProcessor` é necessária.

---

# 🏗 Arquitetura

## Domain

Contém regras puras de negócio e contratos.

## Application

Orquestra fluxo de processamento (Template Method).

## Infrastructure

Implementações técnicas (Logger, Repositório).

---

# 🎯 Diferenciais Técnicos

* Nenhum `if/switch` no processor para escolher descontos
* Nenhuma instância concreta criada dentro do processor
* Uso correto de polimorfismo
* Código extensível e testável
* Separação clara de responsabilidades

---

# 🚀 Possíveis Extensões (Bônus)

* Escolha de pagamento via argumento (`--pagamento=pix`)
* Auto-registro de descontos via Reflection
* Persistência real (Banco de Dados)
* Testes unitários com xUnit

---

# 👨‍💻 Autor

Projeto desenvolvido para prática avançada de POO II e arquitetura orientada a princípios SOLID.
