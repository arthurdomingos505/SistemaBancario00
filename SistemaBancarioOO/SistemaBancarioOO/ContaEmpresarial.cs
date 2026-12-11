using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBancarioOO
{
    internal class ContaEmpresarial : ContaBancaria
    {
            public ContaEmpresarial(int numero, string titular) : base(numero, titular)
            { }

            public override bool Sacar(double valor)
            {
                Console.WriteLine($"Taxa fixa de {_taxa:C} aplicada");
                this._saldo -= this._taxa;
                return base.Sacar(valor);
            }

            public void Emprestimo(double valor)
            {
                if (valor < 0)
                    throw new ArgumentException("Valor do emprestimo deve ser positivo e maior que zero.");

                if (valor <= this._limiteEmprestimo)
                {
                    this._limiteEmprestimo -= valor;
                    base.Depositar(valor);
                    Console.WriteLine($"Saldo atualizado!! Sua conta recebeu um depósito no valor de {valor:C}. Saldo atualizado {this._saldo:C}");
                }
                else
                {
                    throw new InvalidOperationException("A conta não possui limite de emprestimo suficiente para a operação.");
                }
            }
        }
    }

