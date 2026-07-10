using RadioPlaybackLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RadioPlayBackLibrary
{
    public static class RadioPlayBackFactory
    {
        public static IRadioPlayback GetPlayBackInstance() => new RadioPlayback();
    }
}
