namespace SistemaDeControleDeClientes
{
    public class PessoaJuridica : Clientes
    {
        public string cnpj { get; set; }

        public string nomeFantasia { get; set; }

        public PessoaJuridica()
        {

        }
        public PessoaJuridica(string nome, string endereco, float valor, string cnpj, string ie) : base(nome, endereco, valor)
        {
            this.cnpj = cnpj;
            this.nomeFantasia = nomeFantasia;
        }

        public override void PagarImposto(float v)
        {
            this.valor = v;
            this.valorImposto = this.valor * 20 / 100;
            this.valorTotal = this.valor + this.valorImposto;
        }
    }
}