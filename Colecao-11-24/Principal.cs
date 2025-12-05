using System.Data.SqlClient;
using System.Windows.Forms;
using System.Globalization;
using System;
using System.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Colecao_11_24
{
    public partial class Principal : Form
    {

        // String de conexão com o banco de dados
        string connectionString = "Data Source=.\\SQLEXPRESS;Initial Catalog=Catalogo Csharp;Integrated Security=True;";

        List<Carecas> lista = new List<Carecas>();
        public Principal()
        {
            InitializeComponent();
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            //lista.Add(new Carecas("Gru"));

            CarregarDadosNoListView(); 
            AtualizarLista();
        }
        void AtualizarLista()
        {
            lista.AddRange(
                lvlCareca.Items
                    .Cast<ListViewItem>()
                    .Select(item =>
                    {
                        var c = new Carecas(item.SubItems[0].Text);
                        c.idade = int.Parse(item.SubItems[1].Text);
                        c.altura = float.Parse(item.SubItems[2].Text, CultureInfo.InvariantCulture);
                        return c;
                    })
            );


        }

        private void btnCadastro_Click(object sender, EventArgs e)
        {
            Cadastro cadastro = new Cadastro(lista, -1);
            cadastro.ShowDialog();
            CarregarDadosNoListView();
            AtualizarLista();
        }

        private void listView_SelectedIndexClick(object sender, EventArgs e)
        {
            int indice = lvlCareca.SelectedIndices[0];
            Cadastro cadastro = new Cadastro(lista, indice);
            cadastro.ShowDialog();
            pictureBox1.Image = null;
            CarregarDadosNoListView();
            AtualizarLista();
        }

        private void lvlCareca_Click(object sender, EventArgs e)
        {
            int indice = lvlCareca.SelectedIndices[0];
            Carecas careca = lista[indice];
            if (indice >= 0)
            {
                pictureBox1.Image = careca.imagem;
            }

        }
        private void lvlCareca_SelectedIndexChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = null;
        }

        private void CarregarDadosNoListView()
        {
            string query = "SELECT * FROM CarecasTabela";

            // Configura o ListView para exibir colunas (View.Details)
            lvlCareca.View = View.Details;

            // Limpa itens e colunas anteriores
            //lvlCareca.Columns.Clear();
            lvlCareca.Items.Clear();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            // 1. Adiciona os cabeçalhos das colunas (opcional, pode ser feito manualmente no designer)
                            //for (int i = 0; i < reader.FieldCount; i++)
                            //{
                            //    lvlCareca.Columns.Add(reader.GetName(i));
                            //}

                            // 2. Itera pelos resultados e adiciona ao ListView
                            while (reader.Read())
                            {
                                var item = new ListViewItem(reader[0].ToString());
                                // Adiciona subitens para as colunas restantes
                                for (int i = 1; i < reader.FieldCount; i++)
                                {
                                    item.SubItems.Add(reader[i].ToString());
                                }
                                lvlCareca.Items.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocorreu um erro: " + ex.Message);
            }
        }

    }
}
