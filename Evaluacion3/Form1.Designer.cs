namespace Evaluacion3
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
            components = new System.ComponentModel.Container();
            pageSetupDialog1 = new PageSetupDialog();
            epError = new ErrorProvider(components);
            userControl11 = new registropemex.UserControl1();
            ((System.ComponentModel.ISupportInitialize)epError).BeginInit();
            SuspendLayout();
            // 
            // epError
            // 
            epError.ContainerControl = this;
            // 
            // userControl11
            // 
            userControl11.BackColor = SystemColors.ActiveBorder;
            userControl11.Location = new Point(0, 26);
            userControl11.Name = "userControl11";
            userControl11.Size = new Size(705, 625);
            userControl11.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(708, 663);
            Controls.Add(userControl11);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)epError).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private PageSetupDialog pageSetupDialog1;
        private ErrorProvider epError;
        private registropemex.UserControl1 userControl11;
    }
}
