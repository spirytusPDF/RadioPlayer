using RadioBrowserLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RadioPlayer
{
    internal sealed class RadioSaveControl
    {
        #region Singleton
        public static RadioSaveControl Instance { get; } = new();

        static RadioSaveControl()
        {
        }
        private RadioSaveControl()
        {
            
        }
        #endregion
        public readonly string pathForFavourites = "favourites.json";
        public readonly string pathForLatest = "latest.json";
        public Queue<StationInfo> latestPlayed;
    }
}
