using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Speech.Synthesis;  

namespace textToVoice
{
    public partial class Form1 : Form
    {
        SpeechSynthesizer voice = new SpeechSynthesizer();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnTalk_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace( txtText.Text))
            {
                voice.Rate = -2;
                voice.SpeakAsync(txtText.Text);
            }
            else
            {                 MessageBox.Show("hey please write somthing");
            }
        }
    }
}
