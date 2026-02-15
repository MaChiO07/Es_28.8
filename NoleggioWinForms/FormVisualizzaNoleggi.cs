using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NoleggioLibrary;

namespace NoleggioWinForms
{
    public partial class FormVisualizzaNoleggi : Form
    {
        private GestioneNoleggi gestione;

        public FormVisualizzaNoleggi(GestioneNoleggi g)
        {
            InitializeComponent();
            gestione = g;
        }

        private void btnCerca_Click(object sender, EventArgs e)
        {
            lstNoleggi.Items.Clear();

            string filtro = txtFiltro.Text.ToLower();

            var risultati = gestione.Noleggi
                .Where(n => n.Veicolo.Targa.ToLower().Contains(filtro)
                            || n.Cliente.CodiceFiscale.ToLower().Contains(filtro));

            foreach (var n in risultati)
            {
                lstNoleggi.Items.Add(
                    $"ID:{n.Id} - {n.Veicolo.Targa} - {n.Cliente.Cognome} ({n.NumeroGiorni} giorni)"
                );
            }
        }
    }
}
