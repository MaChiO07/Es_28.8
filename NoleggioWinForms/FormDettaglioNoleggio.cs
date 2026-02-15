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
    public partial class FormDettaglioNoleggio : Form
    {
        private GestioneNoleggi gestione;

        public FormDettaglioNoleggio(GestioneNoleggi g)
        {
            InitializeComponent();
            gestione = g;
        }

        private void btnMostra_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("ID non valido!");
                return;
            }

            var n = gestione.Noleggi.FirstOrDefault(x => x.Id == id);

            if (n == null)
            {
                MessageBox.Show("Noleggio non trovato!");
                return;
            }

            rtbDettaglio.Text =
                $"ID: {n.Id}\n" +
                $"Data: {n.DataInizio:dd/MM/yyyy}\n" +
                $"Giorni: {n.NumeroGiorni}\n\n" +
                $"--- VEICOLO ---\n" +
                $"Targa: {n.Veicolo.Targa}\n" +
                $"Modello: {n.Veicolo.Modello}\n\n" +
                $"--- CLIENTE ---\n" +
                $"CF: {n.Cliente.CodiceFiscale}\n" +
                $"Nome: {n.Cliente.Nome} {n.Cliente.Cognome}";
        }
    }
}
