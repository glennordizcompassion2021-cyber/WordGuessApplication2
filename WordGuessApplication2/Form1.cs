using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WordGuessApplication2
{
    public partial class Form1 : Form
    {
        private string[] words = { "Book", "Ballpen", "Paper" };
        private string wordToGuess;
        private StringBuilder displayWord;
        private Random rand = new Random();

        public Form1()
        {
            InitializeComponent();
            PickNewWord();
        }

        private void PickNewWord()
        {
            wordToGuess = words[rand.Next(words.Length)];

            displayWord = new StringBuilder();
            displayWord.Append(wordToGuess[0] + " ");
            for (int i = 1; i < wordToGuess.Length - 1; i++)
                displayWord.Append("* ");
            displayWord.Append(wordToGuess[wordToGuess.Length - 1]);

            lbl1.Text = displayWord.ToString();

            lb1.Items.Clear();
            button1.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string guess = tbx1.Text.Trim();

            if (guess.Equals(wordToGuess, StringComparison.OrdinalIgnoreCase))
            {
                lbl1.Text = wordToGuess;
                MessageBox.Show("Correct guess!");
                PickNewWord();
            }
            else
            {
                lb1.Items.Add(guess);
                MessageBox.Show("Wrong guess! Try again.");
            }

            tbx1.Clear();
            tbx1.Focus();
        }

    }
}