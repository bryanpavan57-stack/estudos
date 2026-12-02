using System.Diagnostics.Eventing.Reader;
using System.Drawing.Text;
using System.Net;
using System.Runtime.InteropServices.Marshalling;
using System.Linq;

namespace Atividade2
{
    public partial class Form1 : Form
    {
        List<Produto> produtos = new List<Produto>();
        List<ItemPedido> itensPedido = new List<ItemPedido>();
        List<Pedido> pedidos = new List<Pedido>();
        int proximoCodigo = 1;
        public Form1()
        {
            InitializeComponent();
        }

        private void btCadastrar_Click(object sender, EventArgs e)
        {

            Produto p = new Produto();

            p.Nome = tbNome.Text.Trim();
            p.Preco = Convert.ToDecimal(tbPreco.Text.Trim());
            p.Quantidade = Convert.ToInt32(tbQuantidade.Text.Trim());
            p.Categoria = tbCategoria.Text.Trim();
            p.Codigo = proximoCodigo;

            proximoCodigo = proximoCodigo + 1;

            produtos.Add(p);

            cbProdutos.DataSource = null;
            cbProdutos.DisplayMember = "Nome";
            cbProdutos.DataSource = produtos;
            AtualizarGrid();
        }

        private void AtualizarGrid()
        {
            dgLista.DataSource = null;
            dgLista.DataSource = produtos;
        }


        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btLimpar_Click(object sender, EventArgs e)
        {
            tbNome.Clear();
            tbCategoria.Clear();
            tbPreco.Clear();
            tbQuantidade.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btAdicionar_Click(object sender, EventArgs e)
        {

            Produto produtoSelecionado = cbProdutos.SelectedItem as Produto;


            ItemPedido itemExistente = null;

            foreach (ItemPedido item in itensPedido)
            {
                if (item.Produto.Codigo == produtoSelecionado.Codigo)
                {
                    itemExistente = item;
                    break;
                }
            }
            int quantidadeAtual = Convert.ToInt32(tbQuantidade.Text.Trim());

            if (itemExistente != null)
            {
                itemExistente.Quantidade = quantidadeAtual;

                itemExistente.Subtotal =
                    itemExistente.Produto.Preco * itemExistente.Quantidade;
            }
            else
            {
                ItemPedido novoItem = new ItemPedido();
                novoItem.Produto = produtoSelecionado;
                novoItem.Quantidade = Convert.ToInt32(tbQuantidade.Text.Trim());
                novoItem.Subtotal = produtoSelecionado.Preco * Convert.ToInt32(tbQuantidade.Text.Trim());

                itensPedido.Add(novoItem);
            }

            AtualizarItensPedido();
        }

        private void AtualizarItensPedido()
        {
            dgItens.DataSource = null;

            dgItens.DataSource = itensPedido.Select(item => new
            {
                produto = item.Produto.Nome,
                Quantidade = item.Quantidade,
                Preco = item.Produto.Preco,
                Subtotal = item.Subtotal
            }).ToList();

            decimal total = 0;

            foreach (ItemPedido item in itensPedido)
            {
                total += item.Subtotal;
            }
            lblTotalPed.Text = "Total: R$ " + total.ToString("N2");
        }

        private void cbProdutos_Click(object sender, EventArgs e)
        {

        }

        private void cbProdutos_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var cb = (ComboBox)sender;
                string nome = cb.AccessibilityObject.Value;
                lbExibirPreco.Text = produtos.Where(x => x.Nome.Equals(nome)).ToList().First().Preco.ToString();
                lbExibirEstoque.Text = produtos.Where(x => x.Nome.Equals(nome)).ToList().First().Categoria.ToString();
            }
            catch (Exception)
            {

            }
         
        }
    }
}
