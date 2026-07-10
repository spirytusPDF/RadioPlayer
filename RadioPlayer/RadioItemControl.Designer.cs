namespace RadioPlayer
{
    partial class RadioItemControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RadioItemControl));
            pictureBoxImage = new PictureBox();
            labelTitle = new Label();
            buttonPlayStop = new Button();
            pictureBoxFlag = new PictureBox();
            labelAdditional = new Label();
            checkBoxFavourite = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFlag).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxImage
            // 
            pictureBoxImage.ErrorImage = (Image)resources.GetObject("pictureBoxImage.ErrorImage");
            pictureBoxImage.Location = new Point(14, 14);
            pictureBoxImage.Name = "pictureBoxImage";
            pictureBoxImage.Size = new Size(98, 97);
            pictureBoxImage.TabIndex = 0;
            pictureBoxImage.TabStop = false;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Showcard Gothic", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = SystemColors.ButtonHighlight;
            labelTitle.Location = new Point(14, 130);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(89, 29);
            labelTitle.TabIndex = 1;
            labelTitle.Text = "label1";
            // 
            // buttonPlayStop
            // 
            buttonPlayStop.BackColor = Color.FromArgb(192, 255, 255);
            buttonPlayStop.Font = new Font("Showcard Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonPlayStop.Location = new Point(173, 183);
            buttonPlayStop.Name = "buttonPlayStop";
            buttonPlayStop.Size = new Size(135, 57);
            buttonPlayStop.TabIndex = 2;
            buttonPlayStop.Text = "Play";
            buttonPlayStop.UseVisualStyleBackColor = false;
            buttonPlayStop.Click += buttonPlayStop_Click;
            // 
            // pictureBoxFlag
            // 
            pictureBoxFlag.Location = new Point(214, 14);
            pictureBoxFlag.Name = "pictureBoxFlag";
            pictureBoxFlag.Size = new Size(94, 38);
            pictureBoxFlag.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxFlag.TabIndex = 3;
            pictureBoxFlag.TabStop = false;
            // 
            // labelAdditional
            // 
            labelAdditional.AutoSize = true;
            labelAdditional.Font = new Font("Segoe UI Variable Display Semib", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAdditional.ForeColor = Color.Silver;
            labelAdditional.Location = new Point(14, 183);
            labelAdditional.MaximumSize = new Size(135, 60);
            labelAdditional.Name = "labelAdditional";
            labelAdditional.Size = new Size(53, 22);
            labelAdditional.TabIndex = 4;
            labelAdditional.Text = "label1";
            // 
            // checkBoxFavourite
            // 
            checkBoxFavourite.AutoSize = true;
            checkBoxFavourite.CheckAlign = ContentAlignment.MiddleRight;
            checkBoxFavourite.Font = new Font("Tahoma", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBoxFavourite.ForeColor = SystemColors.ActiveCaption;
            checkBoxFavourite.Location = new Point(157, 257);
            checkBoxFavourite.Name = "checkBoxFavourite";
            checkBoxFavourite.Size = new Size(151, 25);
            checkBoxFavourite.TabIndex = 5;
            checkBoxFavourite.Text = "Add to favourite";
            checkBoxFavourite.UseVisualStyleBackColor = true;
            checkBoxFavourite.CheckedChanged += checkBoxFavourite_CheckedChanged;
            // 
            // RadioItemControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            Controls.Add(checkBoxFavourite);
            Controls.Add(labelAdditional);
            Controls.Add(pictureBoxFlag);
            Controls.Add(buttonPlayStop);
            Controls.Add(labelTitle);
            Controls.Add(pictureBoxImage);
            Name = "RadioItemControl";
            Size = new Size(331, 294);
            ((System.ComponentModel.ISupportInitialize)pictureBoxImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFlag).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxImage;
        private Label labelTitle;
        private Button buttonPlayStop;
        private PictureBox pictureBoxFlag;
        private Label labelAdditional;
        private CheckBox checkBoxFavourite;
    }
}
