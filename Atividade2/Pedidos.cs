using System;
using System.Collections.Generic;
using System.Text;

namespace Atividade2
{
    internal class Pedido
    {
        public int Numero {  get; set; }
        public string Cliente { get; set; }
        public decimal Total { get; set; }
        public int QuantIdadeTotal { get; set; }
        public DateTime Data { get; set; }
        public List<ItemPedido> Itens {  get; set; }    

    }
}
