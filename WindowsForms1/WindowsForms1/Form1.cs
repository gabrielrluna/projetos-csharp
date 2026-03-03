namespace WindowsForms1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var resposta = MessageBox.Show("Deseja fechar o sistema?", "Sistema Gabriel",
                MessageBoxButtons.AbortRetryIgnore,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (resposta == DialogResult.No)
            {
                MessageBox.Show("Você clicou em Não!");
            }
            else
            {
                MessageBox.Show("Você clicou em Sim!");

            }



            //MessageBox.Show("Form carregado");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string nome = txt_nome.Text;
            MessageBox.Show("Usuário " + nome + " cadastrado!", "Bem-vindo");
        }

        private void txt_nome_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Adicionando itens 
            lista_ecivil.Items.Add("Selecione uma opção");
            lista_ecivil.Items.Add("Solteiro");
            lista_ecivil.Items.Add("Casado");
            lista_ecivil.Items.Add("Viúvo");
            lista_ecivil.Items.Add("Divorciado");
            lista_ecivil.Items.Add("Enrolando");
            lista_ecivil.Items.Add("Deixei pra Jesus");
            lista_ecivil.Items.Add("Tia dos Gatos");

            lista_ecivil.SelectedIndex = 0;


            //Caso precise deixar a lista dinânima
            /* lista_ecivil.Items.AddRange(new string[]
            {
                "Solteiro",
                "Perdido",
                "Que Deus me ajude"
            }); */

        }

        private void btn_ecivil_Click(object sender, EventArgs e)
        {
            string eCivil = lista_ecivil.SelectedItem.ToString();
            //string eCivil2 = lista_ecivil.Text;

            MessageBox.Show("O ser é " + eCivil);

        }

        private void btn_check_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked && checkBox2.Checked && checkBox3.Checked)
            {
                MessageBox.Show("O usuário possui tudo");
            }
            else if (checkBox2.Checked && checkBox3.Checked)
            {
                MessageBox.Show("O usuário possui moto e Bilhete Único");
            }
            else if (checkBox1.Checked && checkBox3.Checked)
            {
                MessageBox.Show("O usuário possui carro e Bilhete Único");
            }
            else if (checkBox1.Checked && checkBox2.Checked)
            {
                MessageBox.Show("O usuário possui carro e moto");
            }
            else if (checkBox1.Checked )
            {
                MessageBox.Show("O usuário possui carro");
            }
            else if (checkBox2.Checked)
            {
                MessageBox.Show("O usuário possui moto");
            }
            else if (checkBox3.Checked)
            {
                MessageBox.Show("O usuário possui tudo");
            }
        }
    }
}
