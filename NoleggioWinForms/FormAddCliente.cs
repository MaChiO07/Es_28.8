using NoleggioLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NoleggioWinForms
{
    public partial class FormAddCliente : Form
    {
        private GestioneNoleggi gestione;

        public FormAddCliente(GestioneNoleggi g)
        {
            InitializeComponent();
            gestione = g;
        }

        private void btnSalva_Click(object sender, EventArgs e)
        {
            gestione.Clienti.Add(new Cliente
            {
                CodiceFiscale = txtCF.Text,
                Nome = txtNome.Text,
                Cognome = txtCognome.Text
            });

            MessageBox.Show("Cliente aggiunto!");
            Close();
        }
    }
}
