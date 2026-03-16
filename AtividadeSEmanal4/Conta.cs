using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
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
        private const double _taxaDesconto = 0.03; //Valor de 3 Por cento definido no comando da questão
        public double Saldo
            {
            get { return _saldo; }
            set { _saldo = value; }
            }
        public Conta(string cpf , string codigoConta)
        {
            _cpf = cpf;
            _codigoConta = codigoConta;
            _saldo = 200;// Saldo inicial
            _limite = 100;

        }
        /// <summary>
        /// Realiza o saque de um valor da conta, respeitando o saldo e o limite já estabelecido
        /// </summary>
        /// <param name="saque">A quantia em dinheiro a ser sacada</param>
        /// <returns>O saldo atualizado após o saque</returns>
        /// <exception cref="ArgumentException">Lançada quando o valor é negativo</exception>
        /// <exception cref="InvalidOperationException">Se o limite for insuficioente para o saque</exception>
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

        /// <summary>
        ///  Realiza o depósito de um valor na conta. 
        /// Caso a conta esteja com saldo negativo (utilizando o limite), 
        /// é aplicada uma taxa de desconto de 3% sobre o saldo devedor antes do depósito.
        /// </summary>
        /// <param name="deposito">A quantia em dinheiro a ser depositada</param>
        /// <returns>O saldo atualizado após o depósito</returns>
        /// <exception cref="ArgumentException">Lançada quando o valor do depósito é negativo ou zero</exception>
        public double Depositar(double deposito)
        {
            if (deposito <= 0) throw new ArgumentException("O valor deve ser positivo.");

            // Ousadia: Math.Min garante que a taxa só exista se o saldo for < 0
            _saldo += deposito + (Math.Min(0, _saldo) * _taxaDesconto);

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
