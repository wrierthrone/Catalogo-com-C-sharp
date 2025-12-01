using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Colecao_11_24
{
    public partial class Cadastro : Form
    {
        List<Carecas> lista;
        public Cadastro(List <Carecas> lista)
        {
            InitializeComponent();
            this.lista = lista;
        }

        private void btnCancelaCadastro_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnConfirmaCadastro_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text;
            Carecas novoCareca = new Carecas(nome);
            lista.Add(novoCareca);
            Close();

        }
    }
}
