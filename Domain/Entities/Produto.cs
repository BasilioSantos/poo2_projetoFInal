using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SistemaPedidos.Domain.Interfaces;

namespace SistemaPedidos.Domain.Entities;

public class Produto : IEntity
{
    public int Id { get; }
    public string Nome { get; }
    public decimal Preco { get; }

    public Produto(int id, string nome, decimal preco)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome é obrigatório");

        if (preco <= 0)
            throw new ArgumentException("Preço deve ser maior que zero");

        Id = id;
        Nome = nome;
        Preco = preco;
    }
}
