using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBancarioOO;

public abstract class ContaBancaria
{
    private int numero;
    private string titular;
    protected double saldo;

    protected ContaBancaria(int numero, string titular)
    {
        Numero = numero;
        Titular = titular;
        saldo = 0;
    }

    public int Numero { get => numero; protected set => numero = value; }
    public string Titular { get => titular; protected set => titular = value; }


public void Dpositar(double valor)
    {
        if (valor > 0)
        {
            this.saldo += valor;
            Console.WriteLine($"Deposito de ${valor} Realizar com sucesso");
        }
    }


    public virtual bool Sacar(double valor) {
        if(valor <= this.saldo)
        {
            this.saldo -= valor;
            Console.WriteLine($"Saque de R$ {valor} realizando com sucesso");
            return true;
        }

        Console.WriteLine("Saldo insuficiente.");
        return false;
    }

    public void ExibirDados()
    {
        Console.WriteLine($"Conta: {Numero} | Titular: {Titular} | Saldo: {saldo}");

    }
}