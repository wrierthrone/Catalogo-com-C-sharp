

namespace Colecao_11_24
{
    public partial class Principal : Form
    {
        List<Carecas> lista = new List<Carecas>();
        public Principal()
        {
            InitializeComponent();
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            lista.Add(new Carecas("Gru"));

            AtualizarLista();
        }
        void AtualizarLista()
        {
            lvlCareca.Items.Clear();
            foreach (Carecas item in lista)
            {
                ListViewItem lvi = new ListViewItem(item.nome);
                lvi.SubItems.Add(item.idade.ToString());
                lvi.SubItems.Add(item.altura.ToString());

                lvlCareca.Items.Add(lvi);
            }

        }

        private void btnCadastro_Click(object sender, EventArgs e)
        {
            Cadastro cadastro = new Cadastro(lista, -1);
            cadastro.ShowDialog();
            AtualizarLista();
        }

        private void listView_SelectedIndexClick(object sender, EventArgs e)
        {
            int indice = lvlCareca.SelectedIndices[0];
            Cadastro cadastro = new Cadastro(lista, indice);
            cadastro.ShowDialog();
            AtualizarLista();
        }

        private void lvlCareca_Click(object sender, EventArgs e)
        {
            int indice = lvlCareca.SelectedIndices[0];
            Carecas careca = lista[indice];
            pictureBox1.Image = careca.imagem;
            
        }
    }
}
