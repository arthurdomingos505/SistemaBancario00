using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBancarioOO
{
    internal class ContaUniversitaria : ContaBancaria
    {
        private double _valorBonus = 0.05; // 5% de bônus no depósito

        public ContaUniversitaria(int numeroConta, string titular) : base(numeroConta, titular) { }

        public override void Depositar(double valor)
        {
            if (valor > 0)
            {
                double Bonus = valor * this._valorBonus;
                this._saldo += Bonus;
                Console.WriteLine("Bonus de 5% aplicado");
                base.Depositar(valor);
                return;
            }
            throw new ArgumentException("O valor do depósito deve ser positivo.");
        }
    }
}
