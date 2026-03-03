namespace exercicios_corrigidos
{
    public partial class box_geral : Form
    {
        public box_geral()
        {
            InitializeComponent();
        }

        private void btn_saudacao_Click(object sender, EventArgs e)
        {
            if (txt_saudacao.Text.Trim() == "")
            {
                MessageBox.Show("Digite um nome!");
            }
            else
            {
                MessageBox.Show("Bem-vindo, " + txt_saudacao.Text + "!");
            }
        }

        private void btn_soma_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txt_soma1.Text.Trim(),out double n1))
            {
                MessageBox.Show("Digite um Número", "Valor Inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_soma1.Focus();
                txt_soma1.SelectAll();
                return;
            }

            if (!double.TryParse(txt_soma2.Text.Trim(), out double n2))
            {
                MessageBox.Show("Digite um Número", "Valor Inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_soma2.Focus();
                txt_soma2.SelectAll();
                return;
            }

            var resultado = n1 + n2;
            label_resultado.Text = resultado.ToString();

            //try
            //{
            //    double n1 = Convert.ToDouble(txt_soma1.Text);
            //    double n2 = Convert.ToDouble(txt_soma2.Text);

            //    double valor_soma = (n1 + n2);

            //    MessageBox.Show($"Resultado: {valor_soma}");
            //}
            //catch
            //{
            //    MessageBox.Show("Digite apenas números válidos!");
            //}
        }

        private void box_geral_Load(object sender, EventArgs e)
        {
            list_operacao.Items.Add("Soma");
            list_operacao.Items.Add("Subtração");
            list_operacao.Items.Add("Divisão");
            list_operacao.Items.Add("Multiplicação");


            list_estCivil.Items.Add("Solteiro");
            list_estCivil.Items.Add("Casado");
            list_estCivil.Items.Add("Enrolado");


            list_refeicao.Items.Add("Hamburguer");
            list_refeicao.Items.Add("Pizza");
            list_refeicao.Items.Add("Salgado");

            list_bebida.Items.Add("Refrigerante");
            list_bebida.Items.Add("Suco");
            list_bebida.Items.Add("51");
        }

        private void btn_calc_Click(object sender, EventArgs e)
        {
            try
            {
                double n1 = Convert.ToDouble(txt_calc1.Text);
                double n2 = Convert.ToDouble(txt_calc2.Text);
                double resultado = 0;

                switch (list_operacao.Text)
                {
                    case "Soma":
                        resultado = n1 + n2;
                        break;
                    case "Subtração":
                        resultado = n1 - n2;
                        break;
                    case "Multiplicação":
                        resultado = n1 * n2;
                        break;
                    case "Divisão":
                        if (n2 == 0)
                        {
                            MessageBox.Show("Não é possível dividir por zero!");
                            return;
                        }
                        resultado = n1 / n2;
                        break;
                }

                MessageBox.Show($"Resultado: {resultado}");
            }
            catch
            {
                MessageBox.Show("Valores inválidos!");
            }


        }

        private void btn_idade_Click(object sender, EventArgs e)
        {
            try
            {
                int idade = Convert.ToInt32(txt_idade.Text);

                if (idade >= 18)
                    MessageBox.Show("Maior de idade");
                else
                    MessageBox.Show("Menor de idade");
            }
            catch
            {
                MessageBox.Show("Digite uma idade válida!");
            }
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            if (txt_login.Text == "admin" && txt_senha.Text == "1234")
            {
                MessageBox.Show("Login realizado com sucesso!");
            }
            else
            {
                MessageBox.Show("Credenciais Inválidas!");
            }
        }

        private void txt_senha_TextChanged(object sender, EventArgs e)
        {
            //txt_senha.PasswordChar = '*';

        }

        private void btn_cadastrar_Click(object sender, EventArgs e)
        {
            try
            {
                string nome = txt_nomeCadastro.Text;
                string email = txt_emailCadastro.Text;
                int idade = Convert.ToInt32(txt_idadeCadastro.Text);
                string endereco = txt_enderecoCadastro.Text;
                int telefone = Convert.ToInt32(txt_telefoneCadastro.Text);
                string estCivil = list_estCivil.Text;

                if (nome == "" || email == "" || endereco == "")
                {
                    MessageBox.Show("Preencha todos os campos!");
                    return;
                }

                MessageBox.Show($"Nome: {nome}\nEmail: {email}\nIdade: {idade}\nEndereço: {endereco}\nTelefone: {telefone}\nEstado Civil: {estCivil}");
            }
            catch
            {
                MessageBox.Show("Dados Inválidos! Tente Novamente ");
            }
        }

        private void btn_finalizar_Click(object sender, EventArgs e)
        {
            string refeicao = list_refeicao.Text;
            string bebida = list_bebida.Text;
            double valorPedido = 0;
            double adicionais = 0;
            string descricao = "";


            if (refeicao == "Hamburguer")
            {
                valorPedido += 15.00;
                descricao += "Hamburguer";

            }
            else if (refeicao == "Pizza")
            {
                valorPedido += 20.00;
                descricao += "Pizza";

            }
            else if (refeicao == "Salgado")
            {
                valorPedido += 6.50;
                descricao += "Salgado";

            }

            if (bebida == "Refrigerante")
            {
                valorPedido += 6.00;
                descricao += " + Refrigerante";
            }
            else if (bebida == "Suco")
            {
                valorPedido += 8.50;
                descricao += " + Suco";
            }
            else if (bebida == "51")
            {
                valorPedido += 3.00;
                descricao += " + 51";
            }

            if (add_queijo.Checked)
            {
                adicionais += 5.50;
                descricao += " + Queijo";
            }

            if (add_cebola.Checked)
            {
                adicionais += 4.50;
                descricao += " + Cebola";
            }

            if (add_bacon.Checked)
            {
                adicionais += 3.50;
                descricao += " + Bacon";
            }

            double valorFinal = valorPedido + adicionais;

            MessageBox.Show($"Pedido: {descricao}\nValor Total: R${valorFinal}");

        }
    }
}
