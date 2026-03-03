namespace exercicios_corrigidos
{
    partial class box_geral
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            txt_saudacao = new TextBox();
            btn_saudacao = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            btn_cadastrar = new Button();
            txt_telefoneCadastro = new TextBox();
            list_estCivil = new ComboBox();
            txt_enderecoCadastro = new TextBox();
            txt_idadeCadastro = new TextBox();
            txt_emailCadastro = new TextBox();
            txt_nomeCadastro = new TextBox();
            label6 = new Label();
            btn_login = new Button();
            txt_senha = new TextBox();
            txt_login = new TextBox();
            label5 = new Label();
            btn_idade = new Button();
            txt_idade = new TextBox();
            label4 = new Label();
            btn_calc = new Button();
            list_operacao = new ComboBox();
            txt_calc2 = new TextBox();
            txt_calc1 = new TextBox();
            label3 = new Label();
            btn_soma = new Button();
            txt_soma2 = new TextBox();
            txt_soma1 = new TextBox();
            label2 = new Label();
            groupBox3 = new GroupBox();
            label8 = new Label();
            list_bebida = new ComboBox();
            list_refeicao = new ComboBox();
            add_cebola = new CheckBox();
            add_bacon = new CheckBox();
            add_queijo = new CheckBox();
            btn_finalizar = new Button();
            label7 = new Label();
            errorProvider1 = new ErrorProvider(components);
            label_resultado = new Label();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 29);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 0;
            label1.Text = "Saudação";
            // 
            // txt_saudacao
            // 
            txt_saudacao.Location = new Point(6, 47);
            txt_saudacao.Name = "txt_saudacao";
            txt_saudacao.Size = new Size(234, 23);
            txt_saudacao.TabIndex = 1;
            txt_saudacao.Text = "Digite seu nome";
            // 
            // btn_saudacao
            // 
            btn_saudacao.Location = new Point(246, 46);
            btn_saudacao.Name = "btn_saudacao";
            btn_saudacao.Size = new Size(75, 23);
            btn_saudacao.TabIndex = 2;
            btn_saudacao.Text = "Enviar";
            btn_saudacao.UseVisualStyleBackColor = true;
            btn_saudacao.Click += btn_saudacao_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label_resultado);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(btn_cadastrar);
            groupBox1.Controls.Add(txt_telefoneCadastro);
            groupBox1.Controls.Add(list_estCivil);
            groupBox1.Controls.Add(txt_enderecoCadastro);
            groupBox1.Controls.Add(txt_idadeCadastro);
            groupBox1.Controls.Add(txt_emailCadastro);
            groupBox1.Controls.Add(txt_nomeCadastro);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btn_login);
            groupBox1.Controls.Add(txt_senha);
            groupBox1.Controls.Add(txt_login);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(btn_idade);
            groupBox1.Controls.Add(txt_idade);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btn_calc);
            groupBox1.Controls.Add(list_operacao);
            groupBox1.Controls.Add(txt_calc2);
            groupBox1.Controls.Add(txt_calc1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btn_soma);
            groupBox1.Controls.Add(txt_soma2);
            groupBox1.Controls.Add(txt_soma1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txt_saudacao);
            groupBox1.Controls.Add(btn_saudacao);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(505, 522);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Exercícios";
            // 
            // groupBox2
            // 
            groupBox2.Location = new Point(511, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(550, 522);
            groupBox2.TabIndex = 27;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // btn_cadastrar
            // 
            btn_cadastrar.Location = new Point(6, 489);
            btn_cadastrar.Name = "btn_cadastrar";
            btn_cadastrar.Size = new Size(75, 23);
            btn_cadastrar.TabIndex = 26;
            btn_cadastrar.Text = "Cadastrar";
            btn_cadastrar.UseVisualStyleBackColor = true;
            btn_cadastrar.Click += btn_cadastrar_Click;
            // 
            // txt_telefoneCadastro
            // 
            txt_telefoneCadastro.Location = new Point(186, 460);
            txt_telefoneCadastro.Name = "txt_telefoneCadastro";
            txt_telefoneCadastro.Size = new Size(213, 23);
            txt_telefoneCadastro.TabIndex = 25;
            txt_telefoneCadastro.Text = "Telefone";
            // 
            // list_estCivil
            // 
            list_estCivil.FormattingEnabled = true;
            list_estCivil.Location = new Point(6, 460);
            list_estCivil.Name = "list_estCivil";
            list_estCivil.Size = new Size(174, 23);
            list_estCivil.TabIndex = 24;
            list_estCivil.Text = "Estado Civil";
            // 
            // txt_enderecoCadastro
            // 
            txt_enderecoCadastro.Location = new Point(6, 431);
            txt_enderecoCadastro.Name = "txt_enderecoCadastro";
            txt_enderecoCadastro.Size = new Size(393, 23);
            txt_enderecoCadastro.TabIndex = 23;
            txt_enderecoCadastro.Text = "Endereço";
            // 
            // txt_idadeCadastro
            // 
            txt_idadeCadastro.Location = new Point(299, 402);
            txt_idadeCadastro.Name = "txt_idadeCadastro";
            txt_idadeCadastro.Size = new Size(100, 23);
            txt_idadeCadastro.TabIndex = 22;
            txt_idadeCadastro.Text = "Idade";
            // 
            // txt_emailCadastro
            // 
            txt_emailCadastro.Location = new Point(133, 402);
            txt_emailCadastro.Name = "txt_emailCadastro";
            txt_emailCadastro.Size = new Size(160, 23);
            txt_emailCadastro.TabIndex = 21;
            txt_emailCadastro.Text = "Email";
            // 
            // txt_nomeCadastro
            // 
            txt_nomeCadastro.ForeColor = SystemColors.Desktop;
            txt_nomeCadastro.Location = new Point(6, 402);
            txt_nomeCadastro.Name = "txt_nomeCadastro";
            txt_nomeCadastro.Size = new Size(121, 23);
            txt_nomeCadastro.TabIndex = 20;
            txt_nomeCadastro.Text = "Nome";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 384);
            label6.Name = "label6";
            label6.Size = new Size(100, 15);
            label6.TabIndex = 19;
            label6.Text = "Cadastrar Usuário";
            // 
            // btn_login
            // 
            btn_login.Location = new Point(218, 337);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(75, 23);
            btn_login.TabIndex = 18;
            btn_login.Text = "Login";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            // 
            // txt_senha
            // 
            txt_senha.Location = new Point(112, 337);
            txt_senha.Name = "txt_senha";
            txt_senha.PasswordChar = '*';
            txt_senha.Size = new Size(100, 23);
            txt_senha.TabIndex = 17;
            txt_senha.TextChanged += txt_senha_TextChanged;
            // 
            // txt_login
            // 
            txt_login.Location = new Point(6, 337);
            txt_login.Name = "txt_login";
            txt_login.Size = new Size(100, 23);
            txt_login.TabIndex = 16;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 319);
            label5.Name = "label5";
            label5.Size = new Size(37, 15);
            label5.TabIndex = 15;
            label5.Text = "Login";
            // 
            // btn_idade
            // 
            btn_idade.Location = new Point(186, 270);
            btn_idade.Name = "btn_idade";
            btn_idade.Size = new Size(75, 23);
            btn_idade.TabIndex = 14;
            btn_idade.Text = "Verificar";
            btn_idade.UseVisualStyleBackColor = true;
            btn_idade.Click += btn_idade_Click;
            // 
            // txt_idade
            // 
            txt_idade.Location = new Point(6, 271);
            txt_idade.Name = "txt_idade";
            txt_idade.Size = new Size(174, 23);
            txt_idade.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 253);
            label4.Name = "label4";
            label4.Size = new Size(142, 15);
            label4.TabIndex = 12;
            label4.Text = "Verificador de Maioridade";
            // 
            // btn_calc
            // 
            btn_calc.Location = new Point(133, 201);
            btn_calc.Name = "btn_calc";
            btn_calc.Size = new Size(75, 23);
            btn_calc.TabIndex = 11;
            btn_calc.Text = "Calcular";
            btn_calc.UseVisualStyleBackColor = true;
            btn_calc.Click += btn_calc_Click;
            // 
            // list_operacao
            // 
            list_operacao.FormattingEnabled = true;
            list_operacao.Location = new Point(6, 202);
            list_operacao.Name = "list_operacao";
            list_operacao.Size = new Size(121, 23);
            list_operacao.TabIndex = 10;
            // 
            // txt_calc2
            // 
            txt_calc2.Location = new Point(112, 173);
            txt_calc2.Name = "txt_calc2";
            txt_calc2.Size = new Size(100, 23);
            txt_calc2.TabIndex = 9;
            // 
            // txt_calc1
            // 
            txt_calc1.Location = new Point(6, 173);
            txt_calc1.Name = "txt_calc1";
            txt_calc1.Size = new Size(100, 23);
            txt_calc1.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 156);
            label3.Name = "label3";
            label3.Size = new Size(70, 15);
            label3.TabIndex = 7;
            label3.Text = "Calculadora";
            // 
            // btn_soma
            // 
            btn_soma.Location = new Point(224, 105);
            btn_soma.Name = "btn_soma";
            btn_soma.Size = new Size(75, 23);
            btn_soma.TabIndex = 6;
            btn_soma.Text = "Somar";
            btn_soma.UseVisualStyleBackColor = true;
            btn_soma.Click += btn_soma_Click;
            // 
            // txt_soma2
            // 
            txt_soma2.Location = new Point(118, 106);
            txt_soma2.Name = "txt_soma2";
            txt_soma2.Size = new Size(100, 23);
            txt_soma2.TabIndex = 5;
            // 
            // txt_soma1
            // 
            txt_soma1.Location = new Point(6, 106);
            txt_soma1.Name = "txt_soma1";
            txt_soma1.Size = new Size(106, 23);
            txt_soma1.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 88);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 3;
            label2.Text = "Soma";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(list_bebida);
            groupBox3.Controls.Add(list_refeicao);
            groupBox3.Controls.Add(add_cebola);
            groupBox3.Controls.Add(add_bacon);
            groupBox3.Controls.Add(add_queijo);
            groupBox3.Controls.Add(btn_finalizar);
            groupBox3.Controls.Add(label7);
            groupBox3.Location = new Point(529, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(528, 522);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Restaurante";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(17, 87);
            label8.Name = "label8";
            label8.Size = new Size(43, 15);
            label8.TabIndex = 8;
            label8.Text = "Bebida";
            // 
            // list_bebida
            // 
            list_bebida.FormattingEnabled = true;
            list_bebida.Location = new Point(17, 105);
            list_bebida.Name = "list_bebida";
            list_bebida.Size = new Size(121, 23);
            list_bebida.TabIndex = 7;
            // 
            // list_refeicao
            // 
            list_refeicao.FormattingEnabled = true;
            list_refeicao.Location = new Point(15, 47);
            list_refeicao.Name = "list_refeicao";
            list_refeicao.Size = new Size(121, 23);
            list_refeicao.TabIndex = 6;
            // 
            // add_cebola
            // 
            add_cebola.AutoSize = true;
            add_cebola.Location = new Point(17, 202);
            add_cebola.Name = "add_cebola";
            add_cebola.Size = new Size(63, 19);
            add_cebola.TabIndex = 5;
            add_cebola.Text = "Cebola";
            add_cebola.UseVisualStyleBackColor = true;
            // 
            // add_bacon
            // 
            add_bacon.AutoSize = true;
            add_bacon.Location = new Point(17, 177);
            add_bacon.Name = "add_bacon";
            add_bacon.Size = new Size(59, 19);
            add_bacon.TabIndex = 4;
            add_bacon.Text = "Bacon";
            add_bacon.UseVisualStyleBackColor = true;
            // 
            // add_queijo
            // 
            add_queijo.AutoSize = true;
            add_queijo.Location = new Point(17, 152);
            add_queijo.Name = "add_queijo";
            add_queijo.Size = new Size(61, 19);
            add_queijo.TabIndex = 3;
            add_queijo.Text = "Queijo";
            add_queijo.UseVisualStyleBackColor = true;
            // 
            // btn_finalizar
            // 
            btn_finalizar.Location = new Point(17, 236);
            btn_finalizar.Name = "btn_finalizar";
            btn_finalizar.Size = new Size(121, 23);
            btn_finalizar.TabIndex = 1;
            btn_finalizar.Text = "Finalizar Pedido";
            btn_finalizar.UseVisualStyleBackColor = true;
            btn_finalizar.Click += btn_finalizar_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 29);
            label7.Name = "label7";
            label7.Size = new Size(52, 15);
            label7.TabIndex = 0;
            label7.Text = "Refeição";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label_resultado
            // 
            label_resultado.AutoSize = true;
            label_resultado.Location = new Point(305, 109);
            label_resultado.Name = "label_resultado";
            label_resultado.Size = new Size(59, 15);
            label_resultado.TabIndex = 28;
            label_resultado.Text = "Resultado";
            // 
            // box_geral
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1085, 569);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Name = "box_geral";
            Text = "Nome";
            Load += box_geral_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox txt_saudacao;
        private Button btn_saudacao;
        private GroupBox groupBox1;
        private Label label2;
        private Button btn_soma;
        private TextBox txt_soma2;
        private TextBox txt_soma1;
        private Button btn_calc;
        private ComboBox list_operacao;
        private TextBox txt_calc2;
        private TextBox txt_calc1;
        private Label label3;
        private Label label4;
        private Button btn_idade;
        private TextBox txt_idade;
        private Button btn_login;
        private TextBox txt_senha;
        private TextBox txt_login;
        private Label label5;
        private Button btn_cadastrar;
        private TextBox txt_telefoneCadastro;
        private ComboBox list_estCivil;
        private TextBox txt_enderecoCadastro;
        private TextBox txt_idadeCadastro;
        private TextBox txt_emailCadastro;
        private TextBox txt_nomeCadastro;
        private Label label6;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label label8;
        private ComboBox list_bebida;
        private ComboBox list_refeicao;
        private CheckBox add_cebola;
        private CheckBox add_bacon;
        private CheckBox add_queijo;
        private Button btn_finalizar;
        private Label label7;
        private ErrorProvider errorProvider1;
        private Label label_resultado;
    }
}
