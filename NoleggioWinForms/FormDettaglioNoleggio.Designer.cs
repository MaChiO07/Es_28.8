namespace NoleggioWinForms
{
    partial class FormDettaglioNoleggio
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
            txtId = new TextBox();
            btnMostra = new Button();
            rtbDettaglio = new RichTextBox();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(48, 88);
            txtId.Name = "txtId";
            txtId.PlaceholderText = "ID";
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 0;
            // 
            // btnMostra
            // 
            btnMostra.Location = new Point(48, 117);
            btnMostra.Name = "btnMostra";
            btnMostra.Size = new Size(100, 23);
            btnMostra.TabIndex = 1;
            btnMostra.Text = "Mostra";
            btnMostra.UseVisualStyleBackColor = true;
            btnMostra.Click += btnMostra_Click;
            // 
            // rtbDettaglio
            // 
            rtbDettaglio.Location = new Point(154, 88);
            rtbDettaglio.Name = "rtbDettaglio";
            rtbDettaglio.Size = new Size(261, 192);
            rtbDettaglio.TabIndex = 2;
            rtbDettaglio.Text = "";
            // 
            // FormDettaglioNoleggio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Others;
            ClientSize = new Size(639, 401);
            Controls.Add(rtbDettaglio);
            Controls.Add(btnMostra);
            Controls.Add(txtId);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormDettaglioNoleggio";
            Text = "Dettaglio Noleggio";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtId;
        private Button btnMostra;
        private RichTextBox rtbDettaglio;
    }
}