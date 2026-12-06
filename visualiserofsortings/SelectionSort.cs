using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Text;
using System.Windows.Forms;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace visualiserofsortings
{
    public partial class SelectionSort : Form
    {
        public SelectionSort()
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

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {

            var result = MessageBox.Show(
        "Вы уверены, что хотите закрыть окно?",
        "Подтверждение выхода",
        MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }

            cts?.Cancel();
            Mute();
            waveOut?.Stop();
            waveOut?.Dispose();
            base.OnFormClosing(e);
        }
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
                signal.Gain = 0.0;
        }

        private CancellationTokenSource cts;

        int[] numbers;
        const int step = 2;
        const int collumnsWidth = 3;

        int colorI = -1;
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


        private async Task selectionSort(int[] arr, CancellationToken token)
        {
            int minValue = arr.Min();
            int maxValue = arr.Max();
            for (int i = 0; i < arr.Length - 1; i++)
            {

                token.ThrowIfCancellationRequested();
                int minIndex = i;

                for (int j = i + 1; j < arr.Length; j++)
                {

                    if (arr[j] < arr[minIndex])
                    {

                        PlayValueTone(arr[j], minValue, maxValue);
                        minIndex = j;
                        colorI = i;
                        colorJ = j;
                        panel1.Invalidate();
                    }
                }

                if (minIndex != i)
                {
                    (arr[i], arr[minIndex]) = (arr[minIndex], arr[i]);

                    await Task.Delay(5);
                    panel1.Invalidate();
                }
                Mute();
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

        private void button3_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            generatedArray();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            cts = new CancellationTokenSource();
            button1.Enabled = false;
            try
            {
                await selectionSort(numbers, cts.Token);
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
    }
}


