namespace WindowsForms1
{
    partial class Form1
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
            label1 = new Label();
            txt_nome = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            groupBox1 = new GroupBox();
            btn_ecivil = new Button();
            label2 = new Label();
            lista_ecivil = new ComboBox();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox3 = new CheckBox();
            label3 = new Label();
            btn_check = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 31);
            label1.Name = "label1";
            label1.Size = new Size(90, 15);
            label1.TabIndex = 0;
            label1.Text = "Insira seu nome";
            label1.Click += label1_Click;
            // 
            // txt_nome
            // 
            txt_nome.Location = new Point(6, 49);
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(318, 23);
            txt_nome.TabIndex = 1;
            txt_nome.Text = "Seu nome aqui";
            txt_nome.TextChanged += txt_nome_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(6, 78);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Perguntar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(6, 580);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 3;
            button2.Text = "Fechar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(330, 49);
            button3.Name = "button3";
            button3.Size = new Size(126, 23);
            button3.TabIndex = 4;
            button3.Text = "Cadastrar Usuário";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_check);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(checkBox3);
            groupBox1.Controls.Add(checkBox2);
            groupBox1.Controls.Add(checkBox1);
            groupBox1.Controls.Add(btn_ecivil);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(lista_ecivil);
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(txt_nome);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(526, 609);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Caixa de Perguntas";
            // 
            // btn_ecivil
            // 
            btn_ecivil.Location = new Point(211, 144);
            btn_ecivil.Name = "btn_ecivil";
            btn_ecivil.Size = new Size(75, 23);
            btn_ecivil.TabIndex = 7;
            btn_ecivil.Text = "Enviar";
            btn_ecivil.UseVisualStyleBackColor = true;
            btn_ecivil.Click += btn_ecivil_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 118);
            label2.Name = "label2";
            label2.Size = new Size(68, 15);
            label2.TabIndex = 6;
            label2.Text = "Estado Civil";
            label2.Click += label2_Click;
            // 
            // lista_ecivil
            // 
            lista_ecivil.FormattingEnabled = true;
            lista_ecivil.Location = new Point(6, 145);
            lista_ecivil.Name = "lista_ecivil";
            lista_ecivil.Size = new Size(199, 23);
            lista_ecivil.TabIndex = 5;
            lista_ecivil.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(15, 233);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(92, 19);
            checkBox1.TabIndex = 8;
            checkBox1.Text = "Possui Carro";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(15, 258);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(92, 19);
            checkBox2.TabIndex = 9;
            checkBox2.Text = "Possui Moto";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(15, 283);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(133, 19);
            checkBox3.TabIndex = 10;
            checkBox3.Text = "Possui Bilhete Único";
            checkBox3.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 206);
            label3.Name = "label3";
            label3.Size = new Size(165, 15);
            label3.TabIndex = 11;
            label3.Text = "Marque as opções necessárias";
            // 
            // btn_check
            // 
            btn_check.Location = new Point(15, 308);
            btn_check.Name = "btn_check";
            btn_check.Size = new Size(189, 23);
            btn_check.TabIndex = 12;
            btn_check.Text = "Enviar";
            btn_check.UseVisualStyleBackColor = true;
            btn_check.Click += btn_check_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(554, 633);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox txt_nome;
        private Button button1;
        private Button button2;
        private Button button3;
        private GroupBox groupBox1;
        private Label label2;
        private ComboBox lista_ecivil;
        private Button btn_ecivil;
        private Label label3;
        private CheckBox checkBox3;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private Button btn_check;
    }
}
