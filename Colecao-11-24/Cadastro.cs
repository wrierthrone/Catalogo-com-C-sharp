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
        int indice;
        public Cadastro(List<Carecas> lista, int indice)
        {
            InitializeComponent();
            this.lista = lista;
            this.indice = indice;

            if (indice >= 0) // exibe os dados do careca selecionado para edição
            {
                Carecas carecaSelecionado = lista[indice];
                lblCadastro.Text = $"Editar Careca: {carecaSelecionado.nome}";
                txtNome.Text = carecaSelecionado.nome;
                if (carecaSelecionado.idade > 0)
                {
                    txtIdade.Text = carecaSelecionado.idade.ToString();
                }
                if (carecaSelecionado.altura > 0)
                {
                    txtAltura.Text = carecaSelecionado.altura.ToString();
                }

                pictureBox1.Image = carecaSelecionado.imagem;

                btnExcluir.Visible = true;

                btnConfirmaCadastro.Text = "Salvar Alterações";

            }
        }

        private void Cadastro_Load(object sender, EventArgs e)
        {
            txtNome.Select();
        }
        private void btnCancelaCadastro_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnConfirmaCadastro_Click(object sender, EventArgs e)
        {
            string nome = "";
            int idade = 0;
            float altura = 0;

            if (txtNome.Text == "")
            {
                MessageBox.Show("Digite um nome para o careca!");
                return;
            }
            if (txtIdade.Text != "" && !int.TryParse(txtIdade.Text, out idade))
            {
                MessageBox.Show("Digite um número inteiro para a idade do careca!");
                return;
            }
            if (txtAltura.Text != "" && !float.TryParse(txtAltura.Text, out altura))
            {
                MessageBox.Show("Digite um número para a altura do careca!");
                return;
            }

            nome = txtNome.Text;
            Carecas careca;

            if (indice >= 0) // editando um item
            {
                careca = lista[indice];
                careca.nome = nome;
            }
            else // criando um item novo
            {
                careca = new Carecas(nome);
                lista.Add(careca);
            }
            careca.idade = idade;
            careca.altura = altura;
            careca.imagem = pictureBox1.Image;
            Close();
        }

        private void btnCarregarImagem_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Filter = "Arquivos de imagem|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.avif";
            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                Bitmap imagem = new Bitmap(fileDialog.FileName);
                pictureBox1.Image = imagem;

            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            lista.RemoveAt(indice);
            Close();
        }
    }
}
