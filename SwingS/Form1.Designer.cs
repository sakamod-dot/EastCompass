namespace SwingS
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
            label1 = new Label();
            Logo = new PictureBox();
            label7 = new Label();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            datalog = new Label();
            formsPlot1 = new ScottPlot.WinForms.FormsPlot();
            button2 = new Button();
            JQurl_key = new TextBox();
            label6 = new Label();
            button1 = new Button();
            label5 = new Label();
            bps_cal = new TextBox();
            label4 = new Label();
            eps_cal = new TextBox();
            isenablemanual_cal = new RadioButton();
            label2 = new Label();
            stock_code = new TextBox();
            tabPage2 = new TabPage();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)Logo).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Kiwi Maru", 24F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label1.Location = new Point(5, 7);
            label1.Name = "label1";
            label1.Size = new Size(278, 46);
            label1.TabIndex = 0;
            label1.Text = "EastCompass_S";
            // 
            // Logo
            // 
            Logo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Logo.Image = Properties.Resources.八芒星;
            Logo.Location = new Point(685, 7);
            Logo.Name = "Logo";
            Logo.Size = new Size(94, 66);
            Logo.SizeMode = PictureBoxSizeMode.Zoom;
            Logo.TabIndex = 1;
            Logo.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Kiwi Maru", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label7.Location = new Point(289, 27);
            label7.Name = "label7";
            label7.Size = new Size(70, 21);
            label7.TabIndex = 14;
            label7.Text = "ver1.0.0";
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(5, 79);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(774, 522);
            tabControl1.TabIndex = 16;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(datalog);
            tabPage1.Controls.Add(formsPlot1);
            tabPage1.Controls.Add(button2);
            tabPage1.Controls.Add(JQurl_key);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(button1);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(bps_cal);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(eps_cal);
            tabPage1.Controls.Add(isenablemanual_cal);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(stock_code);
            tabPage1.Font = new Font("Kiwi Maru", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            tabPage1.ForeColor = SystemColors.ActiveCaptionText;
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(766, 494);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "割安割高電卓";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // datalog
            // 
            datalog.AutoSize = true;
            datalog.Location = new Point(6, 313);
            datalog.Name = "datalog";
            datalog.Size = new Size(86, 21);
            datalog.TabIndex = 30;
            datalog.Text = "Exsample";
            // 
            // formsPlot1
            // 
            formsPlot1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            formsPlot1.Location = new Point(209, 6);
            formsPlot1.Name = "formsPlot1";
            formsPlot1.Size = new Size(551, 482);
            formsPlot1.TabIndex = 29;
            // 
            // button2
            // 
            button2.Font = new Font("Kiwi Maru", 9F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button2.Location = new Point(46, 92);
            button2.Name = "button2";
            button2.Size = new Size(45, 29);
            button2.TabIndex = 28;
            button2.Text = "詳細";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // JQurl_key
            // 
            JQurl_key.Location = new Point(103, 92);
            JQurl_key.Name = "JQurl_key";
            JQurl_key.Size = new Size(100, 29);
            JQurl_key.TabIndex = 27;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Kiwi Maru", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label6.Location = new Point(5, 68);
            label6.Name = "label6";
            label6.Size = new Size(156, 21);
            label6.TabIndex = 26;
            label6.Text = "J-Qutants Api Link";
            // 
            // button1
            // 
            button1.Font = new Font("Kiwi Maru", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            button1.Location = new Point(6, 265);
            button1.Name = "button1";
            button1.Size = new Size(85, 34);
            button1.TabIndex = 25;
            button1.Text = "確定";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Kiwi Maru", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label5.Location = new Point(5, 204);
            label5.Name = "label5";
            label5.Size = new Size(39, 21);
            label5.TabIndex = 24;
            label5.Text = "BPS";
            // 
            // bps_cal
            // 
            bps_cal.Location = new Point(103, 204);
            bps_cal.Name = "bps_cal";
            bps_cal.Size = new Size(100, 29);
            bps_cal.TabIndex = 23;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Kiwi Maru", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label4.Location = new Point(5, 171);
            label4.Name = "label4";
            label4.Size = new Size(39, 21);
            label4.TabIndex = 22;
            label4.Text = "EPS";
            // 
            // eps_cal
            // 
            eps_cal.Location = new Point(103, 171);
            eps_cal.Name = "eps_cal";
            eps_cal.Size = new Size(100, 29);
            eps_cal.TabIndex = 21;
            // 
            // isenablemanual_cal
            // 
            isenablemanual_cal.AutoSize = true;
            isenablemanual_cal.Font = new Font("Kiwi Maru", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            isenablemanual_cal.Location = new Point(6, 140);
            isenablemanual_cal.Name = "isenablemanual_cal";
            isenablemanual_cal.Size = new Size(178, 25);
            isenablemanual_cal.TabIndex = 18;
            isenablemanual_cal.TabStop = true;
            isenablemanual_cal.Text = "すべて手動で入力する";
            isenablemanual_cal.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Kiwi Maru", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label2.Location = new Point(5, 31);
            label2.Name = "label2";
            label2.Size = new Size(85, 21);
            label2.TabIndex = 17;
            label2.Text = "銘柄コード";
            // 
            // stock_code
            // 
            stock_code.Location = new Point(103, 31);
            stock_code.Name = "stock_code";
            stock_code.Size = new Size(100, 29);
            stock_code.TabIndex = 16;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(label3);
            tabPage2.Font = new Font("Kiwi Maru", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 128);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(766, 494);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "cregit";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Kiwi Maru", 9F, FontStyle.Regular, GraphicsUnit.Point, 128);
            label3.Location = new Point(0, 3);
            label3.Name = "label3";
            label3.Size = new Size(652, 476);
            label3.TabIndex = 0;
            label3.Text = resources.GetString("label3.Text");
            label3.Click += label3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(789, 613);
            Controls.Add(tabControl1);
            Controls.Add(label7);
            Controls.Add(Logo);
            Controls.Add(label1);
            Name = "Form1";
            Text = "SwingS";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)Logo).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox Logo;
        private Label label7;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private Button button2;
        private TextBox JQurl_key;
        private Label label6;
        private Button button1;
        private Label label5;
        private TextBox bps_cal;
        private Label label4;
        private TextBox eps_cal;
        private RadioButton isenablemanual_cal;
        private Label label2;
        private TextBox stock_code;
        private TabPage tabPage2;
        private ScottPlot.WinForms.FormsPlot formsPlot1;
        private Label datalog;
        private Label label3;
    }
}
