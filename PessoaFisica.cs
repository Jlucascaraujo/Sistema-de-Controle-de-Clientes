namespace SistemaDeControleDeClientes
{
        public class PessoaFisica : Clientes
    {
        public string cpf { get; set; }

        public string rg { get; set; }

        public PessoaFisica()
        {
            //Solução para o objeto exigindo argumentos, Method Overloading https://www.csharptraining.co.uk/method-overloading-and-constructor-overloading-in-csharp/
        }
        public PessoaFisica(string nome, string endereco, float valor, string cpf, string rg) : base(nome, endereco, valor)
        {
            this.cpf = cpf;
            this.rg = rg;
        }
        
    }
}