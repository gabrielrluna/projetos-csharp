namespace formteste
{
    public partial class Form1 : Form
    {
        List<string> nomes = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nome = txt_nome.Text;

            if (!string.IsNullOrWhiteSpace(nome))
            {
                nomes.Add(nome); // adiciona na List
                listbox_nomes.Items.Add(nome); // adiciona no ListBox

                txt_nome.Clear();
                txt_nome.Focus();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listbox_nomes.SelectedItem != null)
            {
                string nomeSelecionado = listbox_nomes.SelectedItem.ToString();

                nomes.Remove(nomeSelecionado); // remove da List
                listbox_nomes.Items.Remove(nomeSelecionado); // remove da tela
            }
        }
    }
}
