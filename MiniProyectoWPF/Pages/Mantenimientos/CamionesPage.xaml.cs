using MiniProyectoWPF.Data;
using MiniProyectoWPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MiniProyectoWPF.Pages.Mantenimientos
{
    public partial class CamionesPage : Page
    {
        public CamionesPage()
        {
            InitializeComponent();
            dgCamiones.ItemsSource = DataStore.Camiones; // bind a la colección en memoria
        }

        private void BtnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlaca.Text) ||
                string.IsNullOrWhiteSpace(txtPesoMaximo.Text) ||
                string.IsNullOrWhiteSpace(txtPesoVacio.Text))
            {
                MessageBox.Show("Complete todos los campos.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(txtPesoMaximo.Text.Replace(',', '.'), out double pMax) ||
                !double.TryParse(txtPesoVacio.Text.Replace(',', '.'), out double pVacio))
            {
                MessageBox.Show("PesoMaximo y PesoVacio deben ser números.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var camion = new Camion
            {
                PesoMaximo = pMax,
                Placa = txtPlaca.Text.Trim(),
                PesoVacio = pVacio
            };

            DataStore.Camiones.Add(camion);

            // limpiar campos
            txtPesoMaximo.Text = "";
            txtPlaca.Text = "";
            txtPesoVacio.Text = "";
        }
    }
}
