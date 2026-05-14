namespace SistemaDeControleDeClientes
{
    public class Clientes
    {
        public string nome { get; set; }

        public string endereco { get; set; }


        //Colocamos os setters como protected ao inves da variavel inteira para que as classes filhas possam acessar e modificar o valor, mas outras classes não possam modificar diretamente o valor, garantindo assim a integridade dos dados.
        // Fonte: https://cursos.alura.com.br/forum/topico-private-79932
        public float valor { get; protected set; }

        public float valorImposto { get; protected set; }

        public float valorTotal { get; protected set; }

        public Clientes()
        {

        }
        public Clientes(string nome, string endereco, float valor)
        {
            this.nome = nome;
            this.endereco = endereco;
            this.valor = valor;
        }

        public virtual void PagarImposto(float v)
        {
            this.valor = v;
            this.valorImposto = this.valor * 10 / 100;
            this.valorTotal = this.valor + this.valorImposto;
        }
    }
}