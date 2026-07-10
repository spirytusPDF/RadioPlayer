using Newtonsoft.Json;
using RadioBrowserLibrary;
using RadioPlaybackLibrary;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Text.Json;
using Utility;

namespace RadioPlayer
{
    public partial class RadioItemControl : UserControl
    {
        private StationInfo station;
        
        private int cornerRadius = 10; // Default corner radius
        private Color borderColor = Color.LightGray;
        private float borderThickness = 1.5f;
        private bool isHovered = false;
        private System.Windows.Forms.Timer mouseTrackingTimer = new System.Windows.Forms.Timer();

        private IRadioPlayback radioPlayback;
        private bool isPlaying = false;

        private bool isFavourite = false;
       

        

        

        public StationInfo Station
        {
            get => station;
            set
            {
                station = value;
                UpdateControl();
            }
        }

        public RadioItemControl()
        {
            InitializeComponent();
            
            this.DoubleBuffered = true; // Reduce flicker
            this.ResizeRedraw = true; // Redraw on resize

            // Initialize latestStations here

            RadioSaveControl.Instance.latestPlayed = LoadLatest();
            // Configure mouse tracking timer
            mouseTrackingTimer.Interval = 50;
            mouseTrackingTimer.Tick += MouseTrackingTimer_Tick;

            // Start tracking when mouse enters
            this.MouseEnter += (s, e) => mouseTrackingTimer.Start();

            // Also handle mouse events for child controls
            this.Click += Control_Click;
            foreach (Control control in this.Controls)
            {
                control.MouseEnter += (s, e) =>
                {
                    OnMouseEnter(e);
                    mouseTrackingTimer.Start();
                };
                control.Click += Control_Click;
            }
            
            radioPlayback = PlaybackCenter.Instance.GetRadioPlayback();
            radioPlayback.PlaybackStateChanged += RadioPlayback_PlaybackStateChanged;
            radioPlayback.FavouriteRadioChanged += RadioPlayback_FavouriteRadioChanged;
            buttonPlayStop.Text = "Play";
            
        }

        private void RadioPlayback_FavouriteRadioChanged(object? sender, FavouriteRadioEventArgs e)
        {
            if (e.isFavourite && string.Equals(Station.Stationuuid, e.Uid))
            {
                isFavourite = true;
                
            }
            else
            {
                isFavourite = false;
               
            }
        }
        private Queue<StationInfo> LoadLatest()
        {
            if (!File.Exists(RadioSaveControl.Instance.pathForLatest)) return new Queue<StationInfo>();
            string data = File.ReadAllText(Path.GetFullPath(RadioSaveControl.Instance.pathForLatest));
            return JsonHelper<Queue<StationInfo>>.Deserialize(data) ?? new Queue<StationInfo>();
        }

        private void AddToLatest(StationInfo info)
        {
            if (RadioSaveControl.Instance.latestPlayed.Count < 10)
            {
                RadioSaveControl.Instance.latestPlayed.Enqueue(info);
            }
            else
            {
                RadioSaveControl.Instance.latestPlayed.Dequeue();
                RadioSaveControl.Instance.latestPlayed.Enqueue(info);
            }
            File.WriteAllText(RadioSaveControl.Instance.pathForLatest, JsonConvert.SerializeObject(RadioSaveControl.Instance.latestPlayed));
            // Save the latestStations queue to file
        }
        private void RadioPlayback_PlaybackStateChanged(object? sender, PlaybackEventArgs e)
        {

            
            if (e.IsPlaying && string.Equals(Station.StrimUrl, e.Url))
            {
                isPlaying = true;
                buttonPlayStop.Text = "Stop";


            }
            else
            {
                isPlaying = false;
                buttonPlayStop.Text = "Play";
            }
        }

        private void Control_Click(object? sender, EventArgs e)
        {
            ItemSelector.Instance.SelectedStation(Station);
        }

        private void MouseTrackingTimer_Tick(object? sender, EventArgs e)
        {
            Point mousePos = Control.MousePosition;

            Point clientPos = this.PointToClient(mousePos);

            bool isMouseOver = this.ClientRectangle.Contains(clientPos);

            if (isMouseOver && !isHovered)
            {
                isHovered = true;
                this.BackColor = Color.DarkGray;
                this.Invalidate();
            }
            else if (!isMouseOver && isHovered)
            {
                isHovered = false;
                this.BackColor = Color.Black;
                this.Invalidate();

                // Stop tracking once we've reset the state
                mouseTrackingTimer.Stop();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            this.Margin = new Padding(4);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var path = new GraphicsPath();
            var rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            int radius = cornerRadius;

            // Top left corner
            path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
            // Top right corner
            path.AddArc(rect.X + rect.Width - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
            // Bottom right corner
            path.AddArc(rect.X + rect.Width - radius * 2, rect.Y + rect.Height - radius * 2, radius * 2, radius * 2, 0, 90);
            // Bottom left corner
            path.AddArc(rect.X, rect.Y + rect.Height - radius * 2, radius * 2, radius * 2, 90, 90);
            // Close the path
            path.CloseAllFigures();

            // Draw the border
            using (var pen = new Pen(borderColor, borderThickness))
            {
                e.Graphics.DrawPath(pen, path);
            }

            // Create a clipping region for child controls
            this.Region = new Region(path);
        }

        private void UpdateControl()
        {
            if (station == null)
                return;

            if (JsonHelper<string>.FileContains(RadioSaveControl.Instance.pathForFavourites, Station.Stationuuid))
            {
                isFavourite = true;
                checkBoxFavourite.Checked = isFavourite;
            }
            // Update the label
            labelTitle.Text = station.Name;
            this.BackColor = Color.Black;
            labelAdditional.Text = station.Tags;
            // Make PictureBox circular in appearance
            MakePictureBoxCircular();
            // Try to load the image
            if (!string.IsNullOrEmpty(station.Favicon))
            {
                try
                {
                    // Set properties for better display
                    pictureBoxImage.SizeMode = PictureBoxSizeMode.StretchImage;

                    pictureBoxImage.LoadAsync(station.Favicon);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error loading image: {ex.Message}");
                    pictureBoxImage.Image = CreateDefaultImage(pictureBoxImage.Width);
                }
            }
            else
            {
                pictureBoxImage.Image = CreateDefaultImage(pictureBoxImage.Width);
            }
            try
            {
                var code = station.Countrycode; // or correct property name
                if (!string.IsNullOrWhiteSpace(code))
                {
                    pictureBoxFlag.LoadAsync($"https://flagsapi.com/{code.ToUpperInvariant()}/flat/64.png");
                }
                else
                {
                    pictureBoxFlag.Image = null; // or default image
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Flag load failed: {ex.Message}");
                pictureBoxFlag.Image = null;
            }
        }

        private void MakePictureBoxCircular()
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, pictureBoxImage.Width, pictureBoxImage.Height);

            pictureBoxImage.Region = new Region(path);
        }

        private Image CreateDefaultImage(int size)
        {
            var defaultImage = new Bitmap(size, size);
            using (var g = Graphics.FromImage(defaultImage))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (var brush = new SolidBrush(Color.FromArgb(240, 240, 240)))
                {
                    g.FillEllipse(brush, 0, 0, size - 1, size - 1);
                }

                using (var pen = new Pen(Color.LightGray, 1))
                {
                    g.DrawEllipse(pen, 0, 0, size - 1, size - 1);
                }

                int margin = size / 4;
                using (var iconPen = new Pen(Color.Gray, 2))
                {
                    g.DrawEllipse(iconPen, margin, margin, size - margin * 2, size - margin * 2);

                    g.DrawLine(iconPen, size / 2, margin, size / 2, margin / 2);
                    g.DrawLine(iconPen, size / 2, margin / 2, size / 2 + margin, margin / 2);
                }
            }

            return defaultImage;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (!isHovered)
            {
                isHovered = true;
                this.BackColor = Color.DarkGray;
                this.Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            Point mousePos = this.PointToClient(Control.MousePosition);
            if (!this.ClientRectangle.Contains(mousePos))
            {
                isHovered = false;
                this.BackColor = Color.Black;
                this.Invalidate();
            }
        }

        private void RadioStationControl_Click(object sender, EventArgs e)
        {
            if (station != null)
            {
                //StationSelected?.Invoke(this, station);
            }
        }

        private void buttonPlayStop_Click(object sender, EventArgs e)
        {
            
            if (isPlaying)
            {
                radioPlayback.Stop();
                AddToLatest(Station);
            }
            else
            {
                radioPlayback.SetVolumeLevel(0.3);
                radioPlayback.Play(Station.StrimUrl);
               
            }
                
        }

        private void checkBoxFavourite_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxFavourite.Checked)
            {
                radioPlayback.AddToFavourite(Station.Stationuuid);
            }
            else
            {
                radioPlayback.RemoveFromFavourites(Station.Stationuuid);
            }

        }

        
    }

}
