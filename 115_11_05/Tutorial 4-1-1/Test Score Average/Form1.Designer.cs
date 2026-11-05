namespace Test_Score_Average
{
    partial class Form1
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
            this.string1Label = new System.Windows.Forms.Label();
            this.string2Label = new System.Windows.Forms.Label();
            this.string1TextBox = new System.Windows.Forms.TextBox();
            this.string2TextBox = new System.Windows.Forms.TextBox();
            this.compareButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // string1Label
            // 
            this.string1Label.AutoSize = true;
            this.string1Label.Location = new System.Drawing.Point(30, 35);
            this.string1Label.Name = "string1Label";
            this.string1Label.Size = new System.Drawing.Size(70, 24);
            this.string1Label.Text = "字串1";
            // string2Label
            this.string2Label.AutoSize = true;
            this.string2Label.Location = new System.Drawing.Point(30, 85);
            this.string2Label.Name = "string2Label";
            this.string2Label.Size = new System.Drawing.Size(70, 24);
            this.string2Label.Text = "字串2";
            // string1TextBox
            this.string1TextBox.Location = new System.Drawing.Point(120, 30);
            this.string1TextBox.Name = "string1TextBox";
            this.string1TextBox.Size = new System.Drawing.Size(260, 32);
            this.string1TextBox.TabIndex = 0;
            // string2TextBox
            this.string2TextBox.Location = new System.Drawing.Point(120, 80);
            this.string2TextBox.Name = "string2TextBox";
            this.string2TextBox.Size = new System.Drawing.Size(260, 32);
            this.string2TextBox.TabIndex = 1;
            // compareButton
            this.compareButton.Location = new System.Drawing.Point(120, 135);
            this.compareButton.Name = "compareButton";
            this.compareButton.Size = new System.Drawing.Size(120, 40);
            this.compareButton.Text = "比較";
            this.compareButton.UseVisualStyleBackColor = true;
            this.compareButton.Click += new System.EventHandler(this.compareButton_Click);
            // 
            // exitButton
            // 
            this.exitButton.Location = new System.Drawing.Point(260, 135);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(120, 40);
            this.exitButton.TabIndex = 3;
            this.exitButton.Text = "離開";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(430, 210);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.compareButton);
            this.Controls.Add(this.string2TextBox);
            this.Controls.Add(this.string1TextBox);
            this.Controls.Add(this.string2Label);
            this.Controls.Add(this.string1Label);
            this.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "字串比較";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label string1Label;
        private System.Windows.Forms.Label string2Label;
        private System.Windows.Forms.TextBox string1TextBox;
        private System.Windows.Forms.TextBox string2TextBox;
        private System.Windows.Forms.Button compareButton;
        private System.Windows.Forms.Button exitButton;
    }
}

