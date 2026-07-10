namespace RadioPlayer
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            comboBoxCountries = new ComboBox();
            itemsPanel = new FlowLayoutPanel();
            buttonFavourites = new Button();
            buttonLatest = new Button();
            textBoxCountry = new TextBox();
            buttonSearchCountry = new Button();
            SuspendLayout();
            // 
            // comboBoxCountries
            // 
            comboBoxCountries.BackColor = Color.FromArgb(255, 192, 192);
            comboBoxCountries.Font = new Font("Tempus Sans ITC", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            comboBoxCountries.FormattingEnabled = true;
            comboBoxCountries.Location = new Point(13, 12);
            comboBoxCountries.Margin = new Padding(4);
            comboBoxCountries.Name = "comboBoxCountries";
            comboBoxCountries.Size = new Size(322, 34);
            comboBoxCountries.TabIndex = 2;
            comboBoxCountries.SelectedIndexChanged += comboBoxCountries_SelectedIndexChanged;
            // 
            // itemsPanel
            // 
            itemsPanel.AutoScroll = true;
            itemsPanel.AutoScrollMargin = new Size(3, 3);
            itemsPanel.BackColor = Color.FromArgb(255, 192, 192);
            itemsPanel.BackgroundImageLayout = ImageLayout.None;
            itemsPanel.Cursor = Cursors.Hand;
            itemsPanel.Location = new Point(15, 131);
            itemsPanel.Margin = new Padding(4);
            itemsPanel.Name = "itemsPanel";
            itemsPanel.Size = new Size(1039, 558);
            itemsPanel.TabIndex = 4;
            // 
            // buttonFavourites
            // 
            buttonFavourites.AutoSize = true;
            buttonFavourites.BackColor = Color.FromArgb(192, 255, 255);
            buttonFavourites.Cursor = Cursors.Hand;
            buttonFavourites.Font = new Font("Sylfaen", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonFavourites.Location = new Point(764, 13);
            buttonFavourites.Name = "buttonFavourites";
            buttonFavourites.Size = new Size(131, 46);
            buttonFavourites.TabIndex = 5;
            buttonFavourites.Text = "Favourites";
            buttonFavourites.UseVisualStyleBackColor = false;
            buttonFavourites.Click += buttonFavourites_ClickAsync;
            // 
            // buttonLatest
            // 
            buttonLatest.BackColor = Color.FromArgb(255, 192, 128);
            buttonLatest.Cursor = Cursors.Hand;
            buttonLatest.Font = new Font("Sylfaen", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonLatest.Location = new Point(920, 12);
            buttonLatest.Name = "buttonLatest";
            buttonLatest.Size = new Size(134, 47);
            buttonLatest.TabIndex = 6;
            buttonLatest.Text = "Latest";
            buttonLatest.UseVisualStyleBackColor = false;
            buttonLatest.Click += buttonLatest_Click;
            // 
            // textBoxCountry
            // 
            textBoxCountry.BackColor = SystemColors.Info;
            textBoxCountry.Font = new Font("Sylfaen", 12F);
            textBoxCountry.Location = new Point(15, 65);
            textBoxCountry.Name = "textBoxCountry";
            textBoxCountry.Size = new Size(320, 34);
            textBoxCountry.TabIndex = 7;
            // 
            // buttonSearchCountry
            // 
            buttonSearchCountry.BackColor = SystemColors.ActiveCaption;
            buttonSearchCountry.Font = new Font("Sylfaen", 12F);
            buttonSearchCountry.Location = new Point(341, 60);
            buttonSearchCountry.Name = "buttonSearchCountry";
            buttonSearchCountry.Size = new Size(299, 42);
            buttonSearchCountry.TabIndex = 8;
            buttonSearchCountry.Text = "Search country by name";
            buttonSearchCountry.UseVisualStyleBackColor = false;
            buttonSearchCountry.Click += buttonSearchCountry_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.israel_palacio_Y20JJ_ddy9M_unsplash;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1081, 725);
            Controls.Add(buttonSearchCountry);
            Controls.Add(textBoxCountry);
            Controls.Add(buttonLatest);
            Controls.Add(buttonFavourites);
            Controls.Add(itemsPanel);
            Controls.Add(comboBoxCountries);
            Font = new Font("Sylfaen", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Radio Player";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox comboBoxCountries;
        private FlowLayoutPanel itemsPanel;
        private Button buttonFavourites;
        private Button buttonLatest;
        private TextBox textBoxCountry;
        private Button buttonSearchCountry;
    }
}
