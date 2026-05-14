using System;

namespace SistemaDeControleDeClientes
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bem-vindo ao Sistema de Controle de Clientes!");

            System.Console.WriteLine("Digite o tipo de cliente (1 para Pessoa Física, 2 para Pessoa Jurídica):");
            int tipoCliente = int.Parse(Console.ReadLine());

            if (tipoCliente == 1)
            {
                PessoaFisica pf = new PessoaFisica();
                System.Console.WriteLine("Digite o nome do cliente:");
                pf.nome = Console.ReadLine();
                System.Console.WriteLine("Digite o endereço do cliente:");
                pf.endereco = Console.ReadLine();
                System.Console.WriteLine("Digite o CPF do cliente:");
                pf.cpf = Console.ReadLine();
                System.Console.WriteLine("Digite o RG do cliente:");
                pf.rg = Console.ReadLine();
                System.Console.WriteLine("Digite o valor da compra do cliente:");
                float valorDaCompra = float.Parse(Console.ReadLine());
                pf.PagarImposto(valorDaCompra);
                System.Console.WriteLine("---------- Pessoa Física ----------");
                System.Console.WriteLine($"Nome: {pf.nome}");
                System.Console.WriteLine($"Endereço: {pf.endereco}");
                System.Console.WriteLine($"CPF: {pf.cpf}");
                System.Console.WriteLine($"RG: {pf.rg}");
                System.Console.WriteLine($"Valor da compra: {pf.valor}");
                System.Console.WriteLine($"Valor do imposto: {pf.valorImposto}");
                System.Console.WriteLine($"Valor total a pagar: {pf.valorTotal}");
            }
            else if (tipoCliente == 2)
            {
                PessoaJuridica pj = new PessoaJuridica();
                System.Console.WriteLine("Digite o nome do cliente:");
                pj.nome = Console.ReadLine();
                System.Console.WriteLine("Digite o endereço do cliente:");
                pj.endereco = Console.ReadLine();
                System.Console.WriteLine("Digite o CNPJ do cliente:");
                pj.cnpj = Console.ReadLine();
                System.Console.WriteLine("Digite o nome fantasia do cliente:");
                pj.nomeFantasia = Console.ReadLine();
                System.Console.WriteLine("Digite o valor da compra do cliente:");
                float valorDaCompra = float.Parse(Console.ReadLine());
                pj.PagarImposto(valorDaCompra);
                System.Console.WriteLine("---------- Pessoa Jurídica ----------");
                System.Console.WriteLine($"Nome: {pj.nome}");
                System.Console.WriteLine($"Endereço: {pj.endereco}");
                System.Console.WriteLine($"CNPJ: {pj.cnpj}");
                System.Console.WriteLine($"Nome Fantasia: {pj.nomeFantasia}");
                System.Console.WriteLine($"Valor da compra: {pj.valor}");
                System.Console.WriteLine($"Valor do imposto: {pj.valorImposto}");
                System.Console.WriteLine($"Valor total a pagar: {pj.valorTotal}");   
            }
            else
            {
                Console.WriteLine("Tipo de cliente inválido.");
            }
            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}