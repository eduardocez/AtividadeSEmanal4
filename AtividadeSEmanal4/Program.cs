using System.Linq.Expressions;

namespace AtividadeSEmanal4
{
    internal class Program

    {


        static void Main(string[] args)
        {
                Conta conta1 = new Conta("12345678911", "12345");
            try
            {
                Console.WriteLine("Quanto quer sacar?");
                double saque = double.Parse(Console.ReadLine());
                conta1.Saque(saque);
                // aqui entraria na rotina de não ter um saque especifoc
                // aqui eu tenho um saldo de -100
                // conta1.Depositar(100);
                // aqui eu tenho um saldo de -3
                conta1.Depositar(1000);
                // aqui ele cobrou 130 de taxa, 

            }
            catch (Exception e)
            {
                Console.WriteLine("Erro: " + e.Message);
            }
            finally
            {
                conta1.ExibirDados();
            }

        }
    }
}
