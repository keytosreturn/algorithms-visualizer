namespace visualiserofsortings
{
    partial class QuickSort
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QuickSort));
            panel1 = new Panel();
            buttons = new Button();
            button2 = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.Location = new Point(13, 12);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1678, 862);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // buttons
            // 
            buttons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            buttons.Location = new Point(1018, 924);
            buttons.Name = "buttons";
            buttons.Size = new Size(150, 70);
            buttons.TabIndex = 1;
            buttons.Text = "Start ";
            buttons.UseVisualStyleBackColor = true;
            buttons.Click += button1_Click;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            button2.Location = new Point(815, 924);
            button2.Name = "button2";
            button2.Size = new Size(150, 70);
            button2.TabIndex = 2;
            button2.Text = "Regenerate an array";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            button1.Location = new Point(607, 924);
            button1.Name = "button1";
            button1.Size = new Size(150, 70);
            button1.TabIndex = 3;
            button1.Text = "Stop";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // QuickSort
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.Black;
            ClientSize = new Size(1704, 1041);
            Controls.Add(button1);
            Controls.Add(button2);
            Controls.Add(buttons);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            MinimumSize = new Size(800, 600);
            Name = "QuickSort";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "algorithms-visualizer";
            Load += Form1_Load;
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Button buttons;
        private Button button2;
        private Button button1;
    }
}

