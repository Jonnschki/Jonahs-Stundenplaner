namespace Stundenplan_Generator
{
    partial class MainForm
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
            btn_checkConn = new Button();
            SuspendLayout();
            // 
            // btn_checkConn
            // 
            btn_checkConn.Location = new Point(194, 145);
            btn_checkConn.Name = "btn_checkConn";
            btn_checkConn.Size = new Size(230, 50);
            btn_checkConn.TabIndex = 0;
            btn_checkConn.Text = "Connection prüfen";
            btn_checkConn.UseVisualStyleBackColor = true;
            btn_checkConn.Click += btn_checkConn_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_checkConn);
            Name = "MainForm";
            Text = "Stundenplan Generator";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_checkConn;
    }
}
