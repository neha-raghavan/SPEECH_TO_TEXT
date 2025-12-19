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
using System.Speech.Recognition;

namespace SPEECH_TO_TEXT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //SpeechSynthesizer synth=new SpeechSynthesizer();
            //synth.Volume =trackBar1.Value;
            //synth.Speak(textBox1.Text);
            SpeechRecognitionEngine sr = new SpeechRecognitionEngine();
            Grammar words = new DictationGrammar();
            sr.LoadGrammar(words);
            try
            {
                sr.SetInputToDefaultAudioDevice();
                RecognitionResult rr = sr.Recognize();
                textBox1.Text = rr.Text;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                sr.UnloadAllGrammars();
            }
        }
    }
}
