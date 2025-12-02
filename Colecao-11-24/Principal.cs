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
            lista.Add(new Carecas("Kuririn"));
            lista.Add(new Carecas("Tenshinham"));
            lista.Add(new Carecas("Alexandre de Moraes"));


            AtualizarLista();
        }
        void AtualizarLista()
        {
            listView.Items.Clear();
            foreach (var item in lista)
            {
                listView.Items.Add(new ListViewItem(item.nome, item.idade));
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
            int indice = listView.SelectedIndices[0];
            Cadastro cadastro = new Cadastro(lista, indice);
            cadastro.ShowDialog();
            AtualizarLista();
        }
    }
}
