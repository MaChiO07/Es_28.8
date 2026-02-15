namespace NoleggioWinForms
{
    partial class FormVisualizzaNoleggi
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
            txtFiltro = new TextBox();
            btnCerca = new Button();
            lstNoleggi = new ListBox();
            SuspendLayout();
            // 
            // txtFiltro
            // 
            txtFiltro.Location = new Point(63, 92);
            txtFiltro.Name = "txtFiltro";
            txtFiltro.PlaceholderText = "Filtro";
            txtFiltro.Size = new Size(120, 23);
            txtFiltro.TabIndex = 0;
            // 
            // btnCerca
            // 
            btnCerca.Location = new Point(63, 121);
            btnCerca.Name = "btnCerca";
            btnCerca.Size = new Size(120, 23);
            btnCerca.TabIndex = 1;
            btnCerca.Text = "Cerca";
            btnCerca.UseVisualStyleBackColor = true;
            btnCerca.Click += btnCerca_Click;
            // 
            // lstNoleggi
            // 
            lstNoleggi.FormattingEnabled = true;
            lstNoleggi.ItemHeight = 15;
            lstNoleggi.Location = new Point(189, 92);
            lstNoleggi.Name = "lstNoleggi";
            lstNoleggi.Size = new Size(242, 184);
            lstNoleggi.TabIndex = 2;
            // 
            // FormVisualizzaNoleggi
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Others;
            ClientSize = new Size(639, 401);
            Controls.Add(lstNoleggi);
            Controls.Add(btnCerca);
            Controls.Add(txtFiltro);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormVisualizzaNoleggi";
            Text = "FormVisualizzaNoleggi";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFiltro;
        private Button btnCerca;
        private ListBox lstNoleggi;
    }
}