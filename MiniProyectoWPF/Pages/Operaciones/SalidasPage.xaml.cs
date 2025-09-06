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

namespace MiniProyectoWPF.Pages.Operaciones
{
    public partial class SalidasPage : Page
    {
        public SalidasPage()
        {
            InitializeComponent();
            dpFecha.SelectedDate = DateTime.Now.Date;
            txtHora.Text = DateTime.Now.ToString("HH:mm");
        }

        private void BtnVer_Click(object sender, RoutedEventArgs e)
        {
            var tipoDoc = (cbTipoDoc.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            var numDoc = txtNumDoc.Text;
            var peso = txtPeso.Text;
            var tipoAuto = (cbTipoAuto.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
            var transportista = txtTransportista.Text;
            var fecha = dpFecha.SelectedDate?.ToString("yyyy-MM-dd") ?? "";
            var hora = txtHora.Text;
            var pIngreso = txtPesoIngreso.Text;
            var pSalida = txtPesoSalida.Text;

            string resumen = $"TipoDoc: {tipoDoc}\nNum: {numDoc}\nPeso: {peso}\nTipoAuto: {tipoAuto}\nTransportista: {transportista}\nFechaHora: {fecha} {hora}\nPesoIngreso: {pIngreso}\nPesoSalida: {pSalida}";
            MessageBox.Show(resumen, "Vista (visual)", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
