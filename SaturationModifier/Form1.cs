using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

// Upewnij siê, ¿e namespace zgadza siê z Twoim projektem!
namespace SaturationModifier
{
    public partial class Form1 : Form
    {
        // ==========================================================
        // IMPORTY BIBLIOTEK (DLL)
        // ==========================================================

        // 1. Biblioteka C++
        [DllImport("SaturationCpp.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern void ProcessImageCpp(
            IntPtr ptr,
            int width,
            int stride,
            int startRow,
            int endRow,
            float saturationScale
        );

        // 2. Biblioteka ASM (AVX) - NOWOŒÆ
        [DllImport("SaturationAsm.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern void ProcessImageAsm(
            IntPtr ptr,
            int width,
            int stride,
            int startRow,
            int endRow,
            float saturationScale
        );

        private Bitmap originalBitmap = null;

        public Form1()
        {
            InitializeComponent();

            // ==========================================================
            // KONFIGURACJA WYGL¥DU (UI)
            // ==========================================================

            // StretchImage: Obrazek wype³nia 100% ramki. 
            // Mo¿e byæ lekko sp³aszczony, ale nie ma bia³ych pasków.
            picOriginal.SizeMode = PictureBoxSizeMode.StretchImage;
            picResult.SizeMode = PictureBoxSizeMode.StretchImage;

            // Rêczne podpiêcie przycisku (dla pewnoœci)
            btnStart.Click += btnStart_Click;

            // Suwak nasycenia
            tbSaturation.Minimum = 0;
            tbSaturation.Maximum = 200;
            tbSaturation.Value = 100; // 100% = orygina³

            // Konfiguracja w¹tków
            numThreads.Minimum = 1;
            numThreads.Maximum = 64;

            // Domyœlnie tyle, ile rdzeni logicznych.
            // DLA CIEBIE (i5 14600K): Zmieñ rêcznie w programie na 12, 
            // ¿eby u¿ywaæ tylko szybkich rdzeni P-Cores.
            numThreads.Value = Environment.ProcessorCount;

            rbCpp.Checked = true; // Domyœlnie C++
            progressBar.Visible = false;
        }

        // Pusta metoda wymagana przez Designer (nie usuwaj)
        private void picResult_Click(object sender, EventArgs e)
        {
        }

        // Wczytywanie obrazka
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Pliki obrazów|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Kopiujemy do pamiêci, ¿eby nie blokowaæ pliku na dysku
                    using (var temp = new Bitmap(ofd.FileName))
                    {
                        originalBitmap = new Bitmap(temp);
                    }
                    picOriginal.Image = originalBitmap;
                    picResult.Image = null; // Czyœcimy stary wynik
                }
            }
        }

        // Przycisk START
        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (originalBitmap == null)
            {
                MessageBox.Show("Najpierw wczytaj obraz!");
                return;
            }

            // 1. Blokada interfejsu
            btnStart.Enabled = false;
            btnLoadImage.Enabled = false;
            progressBar.Visible = true;
            progressBar.Value = 0;

            // 2. Pobranie parametrów
            float saturationScale = tbSaturation.Value / 100.0f;
            int threadCount = (int)numThreads.Value;
            bool useCpp = rbCpp.Checked; // true = C++, false = ASM

            // 3. Kopia obrazu do edycji
            Bitmap resultBitmap = (Bitmap)originalBitmap.Clone();

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            try
            {
                // 4. Uruchomienie obliczeñ w tle
                await Task.Run(() =>
                {
                    ProcessBitmap(resultBitmap, saturationScale, threadCount, useCpp);
                });

                stopwatch.Stop();

                // 5. Wyœwietlenie wyniku
                picResult.Image = resultBitmap;

                string libraryName = useCpp ? "C++" : "ASM (AVX)";
                MessageBox.Show($"Gotowe!\nCzas: {stopwatch.ElapsedMilliseconds} ms\nBiblioteka: {libraryName}",
                    "Wynik", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (DllNotFoundException dllEx)
            {
                MessageBox.Show($"Nie znaleziono pliku DLL!\nUpewnij siê, ¿e plik '{dllEx.Message}' znajduje siê w folderze z plikiem .exe.\n\nSzczegó³y: {dllEx.Message}",
                    "Brak biblioteki", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Wyst¹pi³ b³¹d: " + ex.Message, "B³¹d", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // 6. Odblokowanie interfejsu
                btnStart.Enabled = true;
                btnLoadImage.Enabled = true;
                progressBar.Visible = false;
            }
        }

        // G³ówna funkcja przetwarzaj¹ca (Unsafe)
        private unsafe void ProcessBitmap(Bitmap bmp, float saturation, int threads, bool useCpp)
        {
            // Zablokowanie bitów w pamiêci
            Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);

            try
            {
                IntPtr ptr = bmpData.Scan0;
                int stride = bmpData.Stride;
                int width = bmp.Width;
                int height = bmp.Height;

                int rowsPerThread = height / threads;
                int threadsFinished = 0;

                // Równoleg³a pêtla
                Parallel.For(0, threads, i =>
                {
                    // Wyliczamy wiersze dla w¹tku
                    int startRow = i * rowsPerThread;
                    int endRow = (i == threads - 1) ? height : startRow + rowsPerThread;

                    if (useCpp)
                    {
                        // Wywo³anie C++
                        ProcessImageCpp(ptr, width, stride, startRow, endRow, saturation);
                    }
                    else
                    {
                        // Wywo³anie ASM
                        ProcessImageAsm(ptr, width, stride, startRow, endRow, saturation);
                    }

                    // Aktualizacja paska postêpu
                    Interlocked.Increment(ref threadsFinished);
                    this.Invoke((MethodInvoker)delegate
                    {
                        int progress = (int)((float)threadsFinished / threads * 100);
                        if (progress > 100) progress = 100;
                        progressBar.Value = progress;
                    });
                });
            }
            finally
            {
                // Zawsze odblokuj pamiêæ!
                bmp.UnlockBits(bmpData);
            }
        }

        private void resLabel_Click(object sender, EventArgs e)
        {

        }

        private void orgLabel_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}