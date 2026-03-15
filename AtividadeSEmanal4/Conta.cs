using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace AtividadeSEmanal4
{
    internal class Conta
    {
        private string _codigoConta;
        private string _cpf;
        private double _saldo;
        private int _limite;
        private const double _taxaDesconto = 0.03;
        public double Saldo
            {
            get { return _saldo; }
            set { _saldo = value; }
            }
        public Conta(string cpf , string codigoConta)
        {
            _cpf = cpf;
            _codigoConta = codigoConta;
            _saldo = 200;
            _limite = 100;

        }

        public double Saque(double saque)
        {
            if (saque <= 0) throw new ArgumentException("O valor do saque deve ser maior que zero.");

            if (saque > _saldo + _limite)
            {
             
                throw new InvalidOperationException("Saldo e limite insuficientes para esta operação.");
            }
            _saldo -= saque;
            return _saldo;
        }


        public double Depositar(double deposito)
        {
            if (deposito <= 0) throw new ArgumentException("O valor do depósito deve ser positivo.");

            if (_saldo < 0)
            {
                _saldo += (_saldo * _taxaDesconto);
            }

            _saldo += deposito;
            return _saldo;
        }
        public void ExibirDados()
        {
            
            Console.WriteLine($"CONTA: {_codigoConta} | CPF: {_cpf}");
            Console.WriteLine($"SALDO: {_saldo:C2}");
            Console.WriteLine($"LIMITE: {_limite:C2}");
           
        }
    }
}
