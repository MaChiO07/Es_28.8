using NoleggioLibrary;
namespace NoleggioWinForms
{
    partial class MainForm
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
            btnAuto = new Button();
            btnFurgone = new Button();
            btnCliente = new Button();
            btnNoleggio = new Button();
            btnVisualizza = new Button();
            btnSalva = new Button();
            btnDettaglio = new Button();
            Menulbl = new Label();
            SuspendLayout();
            // 
            // btnAuto
            // 
            btnAuto.Location = new Point(265, 111);
            btnAuto.Name = "btnAuto";
            btnAuto.Size = new Size(120, 23);
            btnAuto.TabIndex = 0;
            btnAuto.Text = "Aggiungi Auto";
            btnAuto.UseVisualStyleBackColor = true;
            btnAuto.Click += btnAuto_Click;
            // 
            // btnFurgone
            // 
            btnFurgone.Location = new Point(265, 140);
            btnFurgone.Name = "btnFurgone";
            btnFurgone.Size = new Size(120, 23);
            btnFurgone.TabIndex = 1;
            btnFurgone.Text = "Aggiungi Furgone";
            btnFurgone.UseVisualStyleBackColor = true;
            btnFurgone.Click += btnFurgone_Click;
            // 
            // btnCliente
            // 
            btnCliente.Location = new Point(265, 169);
            btnCliente.Name = "btnCliente";
            btnCliente.Size = new Size(120, 23);
            btnCliente.TabIndex = 2;
            btnCliente.Text = "Aggiungi Cliente";
            btnCliente.UseVisualStyleBackColor = true;
            btnCliente.Click += btnCliente_Click;
            // 
            // btnNoleggio
            // 
            btnNoleggio.Location = new Point(265, 198);
            btnNoleggio.Name = "btnNoleggio";
            btnNoleggio.Size = new Size(120, 23);
            btnNoleggio.TabIndex = 3;
            btnNoleggio.Text = "Aggiungi Noleggio";
            btnNoleggio.UseVisualStyleBackColor = true;
            btnNoleggio.Click += btnNoleggio_Click;
            // 
            // btnVisualizza
            // 
            btnVisualizza.Location = new Point(265, 227);
            btnVisualizza.Name = "btnVisualizza";
            btnVisualizza.Size = new Size(120, 23);
            btnVisualizza.TabIndex = 4;
            btnVisualizza.Text = "Visualizza Noleggi";
            btnVisualizza.UseVisualStyleBackColor = true;
            btnVisualizza.Click += btnVisualizza_Click;
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(265, 285);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(120, 23);
            btnSalva.TabIndex = 5;
            btnSalva.Text = "Salva CSV";
            btnSalva.UseVisualStyleBackColor = true;
            btnSalva.Click += this.btnSalva_Click;
            // 
            // btnDettaglio
            // 
            btnDettaglio.Location = new Point(265, 256);
            btnDettaglio.Name = "btnDettaglio";
            btnDettaglio.Size = new Size(120, 23);
            btnDettaglio.TabIndex = 6;
            btnDettaglio.Text = "Dettaglio Noleggio";
            btnDettaglio.UseVisualStyleBackColor = true;
            btnDettaglio.Click += btnDettaglio_Click;
            // 
            // Menulbl
            // 
            Menulbl.BackColor = Color.Transparent;
            Menulbl.Font = new Font("Stencil", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Menulbl.Location = new Point(265, 58);
            Menulbl.Name = "Menulbl";
            Menulbl.Size = new Size(120, 27);
            Menulbl.TabIndex = 7;
            Menulbl.Text = "Menu";
            Menulbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Main;
            ClientSize = new Size(639, 450);
            Controls.Add(Menulbl);
            Controls.Add(btnDettaglio);
            Controls.Add(btnSalva);
            Controls.Add(btnVisualizza);
            Controls.Add(btnNoleggio);
            Controls.Add(btnCliente);
            Controls.Add(btnFurgone);
            Controls.Add(btnAuto);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "MainForm";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnAuto;
        private Button btnFurgone;
        private Button btnCliente;
        private Button btnNoleggio;
        private Button btnVisualizza;
        private Button btnSalva;
        private Button btnDettaglio;
        private Label Menulbl;
    }
}
