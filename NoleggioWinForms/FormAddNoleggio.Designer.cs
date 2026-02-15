namespace NoleggioWinForms
{
    partial class FormAddNoleggio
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
            cmbVeicoli = new ComboBox();
            cmbClienti = new ComboBox();
            dtpData = new DateTimePicker();
            txtGiorni = new TextBox();
            btnSalva = new Button();
            veicoliLbl = new Label();
            clientiLbl = new Label();
            SuspendLayout();
            // 
            // cmbVeicoli
            // 
            cmbVeicoli.FormattingEnabled = true;
            cmbVeicoli.Location = new Point(131, 126);
            cmbVeicoli.Name = "cmbVeicoli";
            cmbVeicoli.Size = new Size(120, 23);
            cmbVeicoli.TabIndex = 0;
            // 
            // cmbClienti
            // 
            cmbClienti.FormattingEnabled = true;
            cmbClienti.Location = new Point(131, 155);
            cmbClienti.Name = "cmbClienti";
            cmbClienti.Size = new Size(120, 23);
            cmbClienti.TabIndex = 1;
            // 
            // dtpData
            // 
            dtpData.Location = new Point(51, 184);
            dtpData.Name = "dtpData";
            dtpData.Size = new Size(200, 23);
            dtpData.TabIndex = 2;
            // 
            // txtGiorni
            // 
            txtGiorni.Location = new Point(51, 213);
            txtGiorni.Name = "txtGiorni";
            txtGiorni.PlaceholderText = "Giorni";
            txtGiorni.Size = new Size(200, 23);
            txtGiorni.TabIndex = 3;
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(51, 242);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(200, 23);
            btnSalva.TabIndex = 4;
            btnSalva.Text = "Salva";
            btnSalva.UseVisualStyleBackColor = true;
            btnSalva.Click += this.btnSalva_Click;
            // 
            // veicoliLbl
            // 
            veicoliLbl.AutoSize = true;
            veicoliLbl.Location = new Point(60, 134);
            veicoliLbl.Name = "veicoliLbl";
            veicoliLbl.Size = new Size(41, 15);
            veicoliLbl.TabIndex = 5;
            veicoliLbl.Text = "Veicoli";
            // 
            // clientiLbl
            // 
            clientiLbl.AutoSize = true;
            clientiLbl.Location = new Point(60, 158);
            clientiLbl.Name = "clientiLbl";
            clientiLbl.Size = new Size(41, 15);
            clientiLbl.TabIndex = 6;
            clientiLbl.Text = "Clienti";
            // 
            // FormAddNoleggio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Others;
            ClientSize = new Size(639, 401);
            Controls.Add(clientiLbl);
            Controls.Add(veicoliLbl);
            Controls.Add(btnSalva);
            Controls.Add(txtGiorni);
            Controls.Add(dtpData);
            Controls.Add(cmbClienti);
            Controls.Add(cmbVeicoli);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormAddNoleggio";
            Text = "Aggiungi Noleggio";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbVeicoli;
        private ComboBox cmbClienti;
        private DateTimePicker dtpData;
        private TextBox txtGiorni;
        private Button btnSalva;
        private Label veicoliLbl;
        private Label clientiLbl;
    }
}