using MiniProyectoWPF.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniProyectoWPF.Data
{
    public static class DataStore
    {
        // ObservableCollection para que la UI se actualice automáticamente
        public static ObservableCollection<Camion> Camiones { get; } = new ObservableCollection<Camion>();
    }
}
