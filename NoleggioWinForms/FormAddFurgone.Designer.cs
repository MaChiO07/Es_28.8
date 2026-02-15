namespace NoleggioWinForms
{
    partial class FormAddFurgone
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
            btnSalva = new Button();
            txtCapacita = new TextBox();
            txtTariffa = new TextBox();
            txtModello = new TextBox();
            txtTarga = new TextBox();
            SuspendLayout();
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(34, 264);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(161, 50);
            btnSalva.TabIndex = 9;
            btnSalva.Text = "Salva";
            btnSalva.UseVisualStyleBackColor = true;
            btnSalva.Click += btnSalva_Click;
            // 
            // txtCapacita
            // 
            txtCapacita.Location = new Point(34, 223);
            txtCapacita.Name = "txtCapacita";
            txtCapacita.PlaceholderText = "Capacita";
            txtCapacita.Size = new Size(161, 23);
            txtCapacita.TabIndex = 8;
            // 
            // txtTariffa
            // 
            txtTariffa.Location = new Point(34, 194);
            txtTariffa.Name = "txtTariffa";
            txtTariffa.PlaceholderText = "Tariffa";
            txtTariffa.Size = new Size(161, 23);
            txtTariffa.TabIndex = 7;
            // 
            // txtModello
            // 
            txtModello.Location = new Point(34, 165);
            txtModello.Name = "txtModello";
            txtModello.PlaceholderText = "Modello";
            txtModello.Size = new Size(161, 23);
            txtModello.TabIndex = 6;
            // 
            // txtTarga
            // 
            txtTarga.Location = new Point(34, 136);
            txtTarga.Name = "txtTarga";
            txtTarga.PlaceholderText = "Targa";
            txtTarga.Size = new Size(161, 23);
            txtTarga.TabIndex = 5;
            // 
            // FormAddFurgone
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Others;
            ClientSize = new Size(639, 401);
            Controls.Add(btnSalva);
            Controls.Add(txtCapacita);
            Controls.Add(txtTariffa);
            Controls.Add(txtModello);
            Controls.Add(txtTarga);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormAddFurgone";
            Text = "Aggiungi Furgone";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSalva;
        private TextBox txtCapacita;
        private TextBox txtTariffa;
        private TextBox txtModello;
        private TextBox txtTarga;
    }
}