using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace visualiserofsortings
{
    public partial class BinarySearch : Form
    {
        public BinarySearch()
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
            label1.ForeColor = Color.FromArgb(17, 17, 27);
            label1.BackColor = Color.FromArgb(180, 190, 254);
            label1.FlatStyle = FlatStyle.Flat;

            generatedArray();

        }
        private CancellationTokenSource cts;

        int[] numbers;
        const int step = 2;
        const int collumnsWidth = 3;

        int colorMid = -1;
        private void generatedArray()
        {
            int count = panel1.Width / (collumnsWidth + step);
            numbers = new int[count];

            for (int i = 0; i < count; i++)
            {
                numbers[i] = i + 1;
            }
            panel1.Invalidate();
        }

        private async Task binarySearch(int[] arr, int target, CancellationToken token)
        {

            int left = 0;
            int right = arr.Length - 1;
            try
            {
                while (left <= right)
                {
                    token.ThrowIfCancellationRequested();
                    int mid = left + (right - left) / 2;

                    colorMid = mid;
                    panel1.Invalidate();
                    await Task.Delay(900);
                    if (arr[mid] == target)
                    {
                        MessageBox.Show("Найденное число = " + arr[mid]);
                    }
                    if (arr[mid] < target)
                    {
                        left = mid + 1;
                    }
                    else
                    {
                        right = mid - 1;
                    }
                    if(target > arr.Length)
                    {
                        MessageBox.Show("Число находится вне границ массива, введите число от 1 до " + arr.Length);
                        break;
                    }

                }
            }
            catch (OperationCanceledException ex) {
                
            }
        }
        private void BinarySearch_Load(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            cts = new CancellationTokenSource();
            try
            {
                if (int.TryParse(textBox1.Text, out int target) && textBox1.Text != null)
                {
                    await binarySearch(numbers, target, cts.Token);
                }
                else
                {
                    MessageBox.Show("Введите число");
                }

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
                if (i == colorMid)
                {
                    currentBrush = redBrush;
                }
                int collumnHeight = numbers[i];
                float x = i * width;
                int y = panel1.Height - collumnHeight;

                e.Graphics.FillRectangle(currentBrush, x, y, drawCollumns, collumnHeight);

            }
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
        }
    }
}
