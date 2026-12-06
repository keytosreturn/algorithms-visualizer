using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace visualiserofsortings
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(22, 22, 30);
            foreach (var buttons in this.Controls.OfType<Button>())
            {
                buttons.BackColor = Color.FromArgb(180, 190, 254);
                buttons.ForeColor = Color.FromArgb(17, 17, 27);
                buttons.FlatStyle = FlatStyle.Flat;

            }
            button1.Text = "QuickSort";
            button2.Text = "BinarySearch";
            button3.Text = "SelectionSort";
            button4.Text = "InsertionSort";
            button5.Text = "BubbleSort";

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form quickSorting = new QuickSort();
            quickSorting.ShowDialog();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            Form binarySearch = new BinarySearch();
            binarySearch.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form selectionSort = new SelectionSort();
            selectionSort.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form insertionSort = new InsertionSort();
            insertionSort.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form bubbleSort = new BubbleSort();
            bubbleSort.ShowDialog();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }
    }
}
