using RadioBrowserLibrary;
using RadioPlaybackLibrary;
using RadioPlayBackLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility;

namespace RadioPlayer
{
    internal sealed class PlaybackCenter
    {
        #region Singleton
        public static PlaybackCenter Instance { get; } = new();

        static PlaybackCenter()
        {
        }
        private PlaybackCenter()
        {
            Init();
        }
        #endregion

        public event EventHandler<PlaybackEventArgs> PlaybackCenterStateChanged;

        private IRadioPlayback radioPlayback;

        private void Init()
        {
            radioPlayback = RadioPlayBackFactory.GetPlayBackInstance();
            radioPlayback.PlaybackStateChanged += RadioPlayback_PlaybackStateChanged;
        }
        
        private void RadioPlayback_PlaybackStateChanged(object? sender, PlaybackEventArgs e)
        {
            PlaybackCenterStateChanged?.Invoke(null, e);
        }

        public IRadioPlayback GetRadioPlayback()
        {
            return radioPlayback;
        }

        
    }
}
