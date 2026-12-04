using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace visualiserofsortings
{
    public partial class InsertionSort : Form
    {
        public InsertionSort()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(22, 22, 30);
            foreach (var buttons in this.Controls.OfType<Button>())
            {
                buttons.BackColor = Color.FromArgb(180, 190, 254);
                buttons.ForeColor = Color.FromArgb(17, 17, 27);
                buttons.FlatStyle = FlatStyle.Flat;
                buttons.FlatAppearance.BorderSize = 0;
            }


            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null, panel1, new object[] { true });

            generatedArray();
        }
        int[] numbers;
        const int step = 2;
        const int collumnsWidth = 3;

        int colorI = -1;
        int colorJ = -1;

        private void InsertionSort_Load(object sender, EventArgs e)
        {

        }
        private CancellationTokenSource cts;



        private void generatedArray()
        {
            int count = panel1.Width / (collumnsWidth + step);
            numbers = new int[count];

            for (int i = 0; i < count; i++)
            {
                numbers[i] = (int)((double)(i + 1) / count * (panel1.Height - 10));
            }
            for (int i = count - 1; i > 0; i--)
            {
                int j = Random.Shared.Next(i + 1);
                (numbers[i], numbers[j]) = (numbers[j], numbers[i]);
            }
            panel1.Invalidate();
        }

        private async Task insertionSort(int[] arr, CancellationToken token)
        {
            for (int i = 1; i < arr.Length; i++)
            {                 
                token.ThrowIfCancellationRequested();
                int key = arr[i];
                for (int j = i - 1; j >= 0 && arr[j] > key;)
                {
                    arr[j + 1] = arr[j];
                    j--;
                    arr[j + 1] = key;
                    colorI = i;
                    colorJ = j; 

                }await Task.Delay(1);
                panel1.Invalidate();

            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            using var brush = new SolidBrush(Color.FromArgb(180, 190, 254));
            using var redBrush = new SolidBrush(Color.FromArgb(243, 139, 168));
            int width = panel1.Width / numbers.Length;
            int drawCollumns;
            if (width > 2)
            {
                drawCollumns = width - 1;
            }
            else
            {
                drawCollumns = width;
            }
            for (int i = 0; i < numbers.Length; i++)
            {

                Brush currentBrush = brush;
                if (i == colorI || i == colorJ)
                {
                    currentBrush = redBrush;
                }
                int collumnHeight = numbers[i];
                float x = i * width;
                int y = panel1.Height - collumnHeight;

                e.Graphics.FillRectangle(currentBrush, x, y, drawCollumns, collumnHeight);
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            cts = new CancellationTokenSource();
            button1.Enabled = false;
            try
            {
                await insertionSort(numbers, cts.Token);
            }
            catch (OperationCanceledException)
            {

            }
            finally
            {
                button1.Enabled = true;
            }
            panel1.Invalidate();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            generatedArray();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
        }
    }
}

