using System.ComponentModel;

namespace Tavstal.VideotonTestApp 
{
    public partial class Form1 : Form
    {
        private GetID.GetID getID;
        private bool isRunning = false;
        private bool isSaving = false;

        public Form1()
        {
            InitializeComponent();
            getID = new GetID.GetID();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            getID.ValueChanged += OnValueChanged;
        }

        private void StartBtn_Click(object sender, EventArgs e)
        {
            if (isRunning) // getID running váltózója mindig true, ezért külön kell kezelni
            {
                MessageBox.Show("A program már el van indítva.", "Figyelem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            getID.Go();
            isRunning = true;
            StopBtn.Enabled = true;
            StartBtn.Enabled = false;
        }

        private void StopBtn_Click(object sender, EventArgs e)
        {
            if (!isRunning)
            {
                MessageBox.Show("A program nincs elindítva.", "Figyelem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            getID.Stop();
            isRunning = false;
            StopBtn.Enabled = false;
            StartBtn.Enabled = true;
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            if (isSaving)
            {
                MessageBox.Show("Egy mentési folyamat már aktív.", "Figyelem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isSaving = true;
            SaveBtn.Enabled = false;
            // Asynchronous fájl mentés, hogy ne blokkolja az UI threadet
            Task.Run(async () => await FileManager.SaveToFileAsync(OutPutTB.Text))
            .ContinueWith(x =>
            {
                isSaving = false;
                SaveBtn.Invoke(() => SaveBtn.Enabled = true);
            });
        }

        private void OnValueChanged(object? sender, PropertyChangedEventArgs e)
        {
            string value = getID.Value;

            // Hosszúság ellenõrzése
            if (value.Length != 5)
            {
                AppendText($"{value} – Nem megfelelõ (hossz)");
                return;
            }

            // Elsõ karakter ellenõrzése, hogy nagy betû-e
            char c = value[0];
            if (!char.IsUpper(c) || !char.IsLetter(c))
            {
                AppendText($"{value} – Nem megfelelõ (elsõ karakter)");
                return;
            }

            // Maradék karakterek ellenõrzése, hogy számok-e
            char[] digits = value.Substring(1).ToCharArray();
            foreach (char d in digits)
            {
                if (!char.IsDigit(d))
                {
                    AppendText($"{value} – Nem megfelelõ (számok)");
                    return;
                }
            }

            AppendText($"{value} – Megfelelõ");

            // Memória felszabadítása 
            value = null;
            digits = null;
        }

        private void AppendText(string text)
        {
            // Thread-safe UI frissítés
            OutPutTB.Invoke(() => OutPutTB.AppendText(text + Environment.NewLine));
        }
    }
}
