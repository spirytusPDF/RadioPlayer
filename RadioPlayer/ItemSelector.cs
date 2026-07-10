using RadioBrowserLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RadioPlayer
{
    #region Singleton
    internal sealed class ItemSelector
    {
        public static ItemSelector Instance { get; } = new ItemSelector();

        static ItemSelector(){}
        private ItemSelector(){}
    #endregion
        public event EventHandler<StationInfo> StationSelected;

        public void SelectedStation(StationInfo info)
        {
            StationSelected?.Invoke(null, info);
        }
    }



}
