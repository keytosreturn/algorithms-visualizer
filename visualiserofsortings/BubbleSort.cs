using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace visualiserofsortings
{
    public partial class BubbleSort : Form
    {
        public BubbleSort()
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
        private CancellationTokenSource cts;

        int[] numbers;
        const int step = 2;
        const int collumnsWidth = 3;

        int colorj = -1;
        int colorJ = -1;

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

        private async Task bubbleSort(int[] arr, CancellationToken token)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                token.ThrowIfCancellationRequested();
                bool swapped = false;
                for (int j = 0; j < arr.Length - 1 - i; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                        colorj = j + 1;
                        colorJ = j;
                        await Task.Delay(1);
                        panel1.Invalidate();
                        swapped = true;
                    }
                }
                if (!swapped)
                    break;
            }
        }


        private async void button1_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            cts = new CancellationTokenSource();
            button1.Enabled = false;
            try
            {
                await bubbleSort(numbers, cts.Token);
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            using var brush = new SolidBrush(Color.FromArgb(180, 190, 254));
            using var redBrush = new SolidBrush(Color.FromArgb(243, 139, 168));
            using var yellowBrush = new SolidBrush(Color.LightGoldenrodYellow);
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
                if (i == colorj)
                {
                    currentBrush = redBrush;
                }
                if (i == colorJ)
                {
                    currentBrush = yellowBrush;
                }
                int collumnHeight = numbers[i];
                float x = i * width;
                int y = panel1.Height - collumnHeight;

                e.Graphics.FillRectangle(currentBrush, x, y, drawCollumns, collumnHeight);
            }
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

        private void BubbleSort_Load(object sender, EventArgs e)
        {

        }
    }
}