using NAudio.Wave;
using System;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Utility;

namespace RadioPlaybackLibrary;

public interface IRadioPlayback
{
    event EventHandler<PlaybackEventArgs> PlaybackStateChanged;
    event EventHandler<FavouriteRadioEventArgs> FavouriteRadioChanged;
   
    void Play(string url);
    void Stop();
    void SetVolumeLevel(double level);
    void AddToFavourite(string uid);
    void RemoveFromFavourites(string uid);
    double GetVolumeLevel();
    
}

public class PlaybackEventArgs : EventArgs
{
    public string Url { get; set; } = string.Empty;
    public bool IsPlaying { get; set; } = false;
    
}
public class FavouriteRadioEventArgs : EventArgs
{
    public string Uid { get; set; } = string.Empty;
    public bool isFavourite { get; set; } = false;
    
}

    
public class RadioPlayback : IRadioPlayback
{
    public event EventHandler<PlaybackEventArgs> PlaybackStateChanged;
    public event EventHandler<FavouriteRadioEventArgs> FavouriteRadioChanged;
    private IWavePlayer? waveOutDevice = null;
    private MediaFoundationReader? audioFileReader = null;
    private double volumeLevel = 0.1;

    private WaveFileWriter writer;
    private bool isRecording = false;

    


    public string pathForFavourites = "favourites.json";
   

    

    public void Play(string url)
    {
        try
        {
            Stop();

            waveOutDevice = new WaveOutEvent();
            audioFileReader = new MediaFoundationReader(url);

            SetVolumeLevel(volumeLevel);
            waveOutDevice.Init(audioFileReader);
            waveOutDevice.Play();

            // Fire event
            PlaybackStateChanged?.Invoke(null, new PlaybackEventArgs() { IsPlaying = true, Url = url });
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error playing audio: {ex.Message}");
        }
    }

    public void Stop()
    {
        try
        {
            if (waveOutDevice != null)
            {
                if (waveOutDevice.PlaybackState == PlaybackState.Playing)
                {
                    waveOutDevice.Stop();
                }

                audioFileReader?.Dispose();
                waveOutDevice.Dispose();

                // Fire event
                PlaybackStateChanged?.Invoke(null, new PlaybackEventArgs() { IsPlaying = false, Url = string.Empty });
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error stopping audio: {ex.Message}");
        }
    }

    public void SetVolumeLevel(double level)
    {
        this.volumeLevel = level;

        if (waveOutDevice != null)
        {
            waveOutDevice.Volume = (float)volumeLevel;
        }
    }

    public double GetVolumeLevel() => waveOutDevice?.Volume ?? volumeLevel;

    public void AddToFavourite(string uid)
    {
        if(uid != null)
        {
            JsonHelper<string>.LoadToFile(pathForFavourites, uid);
            FavouriteRadioChanged?.Invoke(null, new FavouriteRadioEventArgs() { Uid = uid, isFavourite = true });
        }
    }
    public void RemoveFromFavourites(string uid)
    {
        if(uid != null)
        {
            JsonHelper<string>.RemoveFromFile(pathForFavourites, uid);
            FavouriteRadioChanged?.Invoke(null, new FavouriteRadioEventArgs() { Uid = string.Empty, isFavourite = false });

        }
    }
}