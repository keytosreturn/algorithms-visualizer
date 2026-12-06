using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace visualiserofsortings
{

    public partial class QuickSort : Form
    {

        public QuickSort()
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

            InitSound();
            generatedArray();
        }

      



        private CancellationTokenSource cts;

        int[] numbers;
        const int step = 2;
        const int collumnsWidth = 3;

        int colorI = -1;
        int colorJ = -1;

        private const double MinFreq = 200.0;
        private const double MaxFreq = 1200.0;
        private const double Volume = 0.01;
        private const int StepDelayMs = 20;

        private WaveOutEvent? waveOut;
        private SignalGenerator? signal;
        private void InitSound()
        {
            signal = new SignalGenerator
            {
                Type = SignalGeneratorType.Triangle,
                Frequency = MinFreq,
                Gain = 0.0
            };

            waveOut = new WaveOutEvent();
            waveOut.Init(signal);
            waveOut.Play();
        }


        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            waveOut.Stop();
            waveOut.Dispose();

            Mute();
            base.OnFormClosing(e);
        }

        private void PlayValueTone(int value, int min, int max)
        {
            if (signal == null || max == min)
                return;

            double normalized = (double)(value - min) / (max - min);
            signal.Frequency = MinFreq + normalized * (MaxFreq - MinFreq);
            signal.Gain = Volume;
        }

        private void Mute()
        {
            if (signal != null)
            {
                signal.Gain = 0.0;
            }
        }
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

        private void Form1_Load(object sender, EventArgs e)
        {


        }

        private async Task quickSort(int[] arr, int left, int right, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (left >= right) return;

            int i = left;
            int j = right;
            int pivot = arr[(left + right) / 2];


            int minValue = arr.Min();
            int maxValue = arr.Max();


            while (i <= j)
            {

                while (arr[i] < pivot)
                {
                    PlayValueTone(arr[i], minValue, maxValue);
                    colorI = i;
                    panel1.Invalidate();
                    i++;
                }

                while (arr[j] > pivot)
                {
                    PlayValueTone(arr[j], minValue, maxValue);
                    colorI = j;
                    panel1.Invalidate();
                    j--;
                }

                if (i <= j)
                {
                    colorI = i;
                    colorJ = j;

                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                    panel1.Invalidate();
                    await Task.Delay(3);
                    i++;
                    j--;
                }
            }
            colorI = -1;
            colorJ = -1;
            panel1.Invalidate();

            if (left < j)
            {
                await quickSort(arr, left, j, token);
            }
            if (i < right)
            {
                await quickSort(arr, i, right, token);
            }
            Mute();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            using var brush = new SolidBrush(Color.FromArgb(180, 190, 254));
            using var redBrush = new SolidBrush(Color.FromArgb(243, 139, 168));
            using var yellowBrush = new SolidBrush(Color.FromArgb(255, 204, 153));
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
                if (i == colorI)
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


        private async void button1_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            cts = new CancellationTokenSource();
            buttons.Enabled = false;
            try
            {
                await quickSort(numbers, 0, numbers.Length - 1, cts.Token);
            }
            catch (OperationCanceledException)
            {

            }
            finally
            {

                buttons.Enabled = true;
            }
            panel1.Invalidate();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            generatedArray();

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            cts?.Cancel();
        }
    }
}

