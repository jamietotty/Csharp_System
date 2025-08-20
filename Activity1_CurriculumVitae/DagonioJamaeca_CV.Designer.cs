namespace Activity1_CurriculumVitae
{
    partial class DagonioJamaeca_CV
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DagonioJamaeca_CV));
            this.jobdescription = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // jobdescription
            // 
            this.jobdescription.AutoSize = true;
            this.jobdescription.Location = new System.Drawing.Point(317, 707);
            this.jobdescription.Name = "jobdescription";
            this.jobdescription.Size = new System.Drawing.Size(0, 16);
            this.jobdescription.TabIndex = 0;
            this.jobdescription.Click += new System.EventHandler(this.jobdescription_Click);
            // 
            // DagonioJamaeca_CV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(776, 1055);
            this.Controls.Add(this.jobdescription);
            this.Name = "DagonioJamaeca_CV";
            this.Text = "DagonioJamaeca_CV";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label jobdescription;
    }
}