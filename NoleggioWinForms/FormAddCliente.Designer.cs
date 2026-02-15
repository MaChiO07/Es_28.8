namespace NoleggioWinForms
{
    partial class FormAddCliente
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtCF = new TextBox();
            txtNome = new TextBox();
            txtCognome = new TextBox();
            btnSalva = new Button();
            SuspendLayout();
            // 
            // txtCF
            // 
            txtCF.Location = new Point(87, 131);
            txtCF.Name = "txtCF";
            txtCF.PlaceholderText = "Codice Fiscale";
            txtCF.Size = new Size(101, 23);
            txtCF.TabIndex = 0;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(87, 160);
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Nome";
            txtNome.Size = new Size(101, 23);
            txtNome.TabIndex = 1;
            // 
            // txtCognome
            // 
            txtCognome.Location = new Point(87, 189);
            txtCognome.Name = "txtCognome";
            txtCognome.PlaceholderText = "Cognome";
            txtCognome.Size = new Size(101, 23);
            txtCognome.TabIndex = 2;
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(87, 230);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(101, 36);
            btnSalva.TabIndex = 3;
            btnSalva.Text = "Salva";
            btnSalva.UseVisualStyleBackColor = true;
            btnSalva.Click += btnSalva_Click;
            // 
            // FormAddCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Others;
            ClientSize = new Size(639, 401);
            Controls.Add(btnSalva);
            Controls.Add(txtCognome);
            Controls.Add(txtNome);
            Controls.Add(txtCF);
            Name = "FormAddCliente";
            Text = "Aggiungi Cliente";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCF;
        private TextBox txtNome;
        private TextBox txtCognome;
        private Button btnSalva;
    }
}