using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBancarioOO
{
    internal class ContaPoupanca : ContaBancaria
    {
        private double TaxaRendimento;

        public double TaxaRendimento { get => __taxaRendimento; private set => __taxaRendimento = value; }

        public ContaPoupanca(int numero, string titular, double taxa) : base(numero, titular)
        {
            this.__taxaRendimento = taxa;
        }

        public void AplicarRendimento()
        {
            if (__taxaRendimento < 0)
            {
                throw new ArgumentException("A taxa de rendimento não pode ser negativa.");
            }

            double rendimento = _saldo * (__taxaRendimento / 100);
            _saldo += rendimento;
            Console.WriteLine($"Rendimento de {rendimento:C} aplicado com sucesso!");
        }
    }
}