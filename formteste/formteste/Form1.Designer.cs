namespace formteste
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
            txt_nome = new TextBox();
            btn_nome = new Button();
            btn_remover = new Button();
            listbox_nomes = new ListBox();
            SuspendLayout();
            // 
            // txt_nome
            // 
            txt_nome.Location = new Point(12, 65);
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(100, 23);
            txt_nome.TabIndex = 0;
            // 
            // btn_nome
            // 
            btn_nome.Location = new Point(12, 94);
            btn_nome.Name = "btn_nome";
            btn_nome.Size = new Size(75, 23);
            btn_nome.TabIndex = 1;
            btn_nome.Text = "button1";
            btn_nome.UseVisualStyleBackColor = true;
            btn_nome.Click += button1_Click;
            // 
            // btn_remover
            // 
            btn_remover.Location = new Point(93, 94);
            btn_remover.Name = "btn_remover";
            btn_remover.Size = new Size(75, 23);
            btn_remover.TabIndex = 2;
            btn_remover.Text = "button2";
            btn_remover.UseVisualStyleBackColor = true;
            btn_remover.Click += button2_Click;
            // 
            // listbox_nomes
            // 
            listbox_nomes.FormattingEnabled = true;
            listbox_nomes.ItemHeight = 15;
            listbox_nomes.Location = new Point(12, 132);
            listbox_nomes.Name = "listbox_nomes";
            listbox_nomes.Size = new Size(120, 94);
            listbox_nomes.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(listbox_nomes);
            Controls.Add(btn_remover);
            Controls.Add(btn_nome);
            Controls.Add(txt_nome);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_nome;
        private Button btn_nome;
        private Button btn_remover;
        private ListBox listbox_nomes;
    }
}
