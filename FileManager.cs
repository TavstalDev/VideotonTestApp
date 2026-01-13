using System.Diagnostics;
using System.Text;

namespace Tavstal.VideotonTestApp
{
    internal static class FileManager
    {
        private static readonly string _targetDirectory = Path.Combine(Environment.CurrentDirectory, "output");

        public static async Task SaveToFileAsync(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                Debug.WriteLine("A menteni kívánt tartalom üres.");
                MessageBox.Show("A menteni kívánt tartalom üres.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (!Directory.Exists(_targetDirectory))
                {
                    DirectoryInfo result = Directory.CreateDirectory(_targetDirectory);
                    if (!result.Exists)
                    {
                        Debug.WriteLine("Nem sikerült létrehozni a célkönyvtárat.");
                        MessageBox.Show("Nem sikerült létrehozni a célkönyvtárat.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                string fileName = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".txt";
                string filePath = Path.Combine(_targetDirectory, fileName);
                if (File.Exists(filePath))
                {
                    Debug.WriteLine("A fájl már létezik: " + filePath);
                    MessageBox.Show("A fájl már létezik, próbáld újra.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                await File.WriteAllTextAsync(filePath, content, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Hiba a fájl mentése során: " + ex.Message);
                MessageBox.Show("Váratlan hiba történt a mentés során.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}