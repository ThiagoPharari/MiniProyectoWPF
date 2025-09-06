using MiniProyectoWPF.Pages;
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
using System.Windows.Shapes;
using MiniProyectoWPF.Pages.Operaciones;
using MiniProyectoWPF.Pages.Mantenimientos;

namespace MiniProyectoWPF
{
    public partial class MenuWindow : Window
    {
        public MenuWindow()
        {
            InitializeComponent();
            // Inicio con una página placeholder
            MainFrame.Navigate(new PlaceholderPage("Bienvenido"));
        }

        private void BtnIngresos_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new PlaceholderPage("Operaciones - Ingresos"));

        private void BtnSalidas_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new SalidasPage());

        private void BtnCamiones_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new CamionesPage());

        private void BtnConductores_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new ConductoresPage());

        private void BtnTransportistas_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new PlaceholderPage("Transportistas"));

        private void BtnProductos_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new PlaceholderPage("Productos"));

        private void BtnCargas_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new PlaceholderPage("Reportes - Cargas"));

        private void BtnRepIngresos_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new PlaceholderPage("Reportes - Ingresos"));

        private void BtnRepSalidas_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new PlaceholderPage("Reportes - Salidas"));
    }
}
