using System;
using System.Windows.Forms;

namespace LLMNotebook
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            string prompt = txtPrompt.Text.Trim().ToLower();
            string response = "";

            if (string.IsNullOrWhiteSpace(prompt))
            {
                MessageBox.Show("Lütfen bir prompt girin.");
                return;
            }

            if (prompt.Contains("nedir"))
            {
                response = "Bu uygulama, LLM (Large Language Model) mantığını kural tabanlı olarak simüle eden basit bir notebook sistemidir.";
            }
            else if (prompt.Contains("nasıl"))
            {
                response = "Kullanıcı girdisi analiz edilir, anahtar kelimelere göre uygun bir yanıt üretilir ve not defterine kaydedilir.";
            }
            else if (prompt.Contains("örnek"))
            {
                response = "Örnek prompt: 'LLM nedir?' → Sistem tanımsal bir yanıt üretir.";
            }
            else
            {
                response = "Bu konu hakkında temel bir açıklama üretilebilir.";
            }

            txtResponse.Text = response;

            lstNotebook.Items.Add("Prompt: " + txtPrompt.Text);
            lstNotebook.Items.Add("Yanıt: " + response);
            lstNotebook.Items.Add("--------------------------------");
        }
    }
}
