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


            AtualizarListar();
        }
        void AtualizarListar()
        {
            listView.Items.Clear();
            foreach (var item in lista)
            {
                listView.Items.Add(new ListViewItem(item.nome));
            }

        }

        private void btnCadastro_Click(object sender, EventArgs e)
        {
            Cadastro cadastro = new Cadastro(lista);
            cadastro.ShowDialog();
            AtualizarListar();
        }
    }
}
