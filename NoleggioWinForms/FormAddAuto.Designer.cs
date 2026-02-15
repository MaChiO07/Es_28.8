namespace NoleggioWinForms
{
    partial class FormAddAuto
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
            txtTarga = new TextBox();
            txtModello = new TextBox();
            txtTariffa = new TextBox();
            txtPosti = new TextBox();
            btnSalva = new Button();
            SuspendLayout();
            // 
            // txtTarga
            // 
            txtTarga.Location = new Point(35, 127);
            txtTarga.Name = "txtTarga";
            txtTarga.PlaceholderText = "Targa";
            txtTarga.Size = new Size(161, 23);
            txtTarga.TabIndex = 0;
            // 
            // txtModello
            // 
            txtModello.Location = new Point(35, 156);
            txtModello.Name = "txtModello";
            txtModello.PlaceholderText = "Modello";
            txtModello.Size = new Size(161, 23);
            txtModello.TabIndex = 1;
            // 
            // txtTariffa
            // 
            txtTariffa.Location = new Point(35, 185);
            txtTariffa.Name = "txtTariffa";
            txtTariffa.PlaceholderText = "Tariffa";
            txtTariffa.Size = new Size(161, 23);
            txtTariffa.TabIndex = 2;
            // 
            // txtPosti
            // 
            txtPosti.Location = new Point(35, 214);
            txtPosti.Name = "txtPosti";
            txtPosti.PlaceholderText = "Posti";
            txtPosti.Size = new Size(161, 23);
            txtPosti.TabIndex = 3;
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(35, 255);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(161, 50);
            btnSalva.TabIndex = 4;
            btnSalva.Text = "Salva";
            btnSalva.UseVisualStyleBackColor = true;
            btnSalva.Click += btnSalva_Click;
            // 
            // FormAddAuto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Others;
            ClientSize = new Size(639, 401);
            Controls.Add(btnSalva);
            Controls.Add(txtPosti);
            Controls.Add(txtTariffa);
            Controls.Add(txtModello);
            Controls.Add(txtTarga);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormAddAuto";
            Text = "Aggiungi Auto";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTarga;
        private TextBox txtModello;
        private TextBox txtTariffa;
        private TextBox txtPosti;
        private Button btnSalva;
    }
}