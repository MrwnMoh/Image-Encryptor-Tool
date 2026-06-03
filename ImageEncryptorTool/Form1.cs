using ImageEncryptorTool.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImageEncryptorTool
{
    public partial class Form1 : Form
    {
        string doc = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string ImageExtension;

        string ImagePath = "";
        string encryptedFile = "";
        string decryptedFile = "";

        int ticks = 0;

        string Key = "1234567890123456";


        public Form1()
        {
            InitializeComponent();
            lblImagePath.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFile();
        }

        void SetEncryptedFile()
        {
            string time = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");
            string folder = Path.Combine(doc, "ImageEncryptorTool",$"Run_{time}");
            Directory.CreateDirectory(folder);

           encryptedFile = Path.Combine(folder, "encrypted.bin");
        }

        void SetDecryptedFile()
        {
            string time = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff");

            string folder = Path.GetDirectoryName(ImagePath);

            decryptedFile = Path.Combine(folder, $"decrypted_{time}.jpg");

        }

        void OpenFile()
        {
            openFileDialog1.Filter = "Images|*.jpg;*.png;*.bmp;*.jpeg|Encrypted Files|*.bin|All Files (*.*)|*.*";

            if (encryptedFile != "")
            {
                string path = Path.GetDirectoryName(encryptedFile);
                openFileDialog1.InitialDirectory = path;
                openFileDialog1.FilterIndex = 2;
            }
            else
            {
                openFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                openFileDialog1.FilterIndex = 1;

            }
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                ImagePath= openFileDialog1.FileName;
                lblImagePath.Text = Path.GetFileName( ImagePath);
                ImageExtension = Path.GetExtension(ImagePath).ToLower();
                SetSelectedImage();
                btnEncrypt.Enabled = true;
            }
        }

        void SetSelectedImage()
        {
            if (ImageExtension == ".png" || ImageExtension == ".bmp" || ImageExtension == ".jpg" || ImageExtension == ".jpeg")
                pbSelectedImaeg.ImageLocation = openFileDialog1.FileName;
            else
                pbSelectedImaeg.Image = Resources.image;
        }

        static void EncryptFile(string inputFile, string outputFile, string key)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = System.Text.Encoding.UTF8.GetBytes(key);

                byte[] iv = aes.IV;

                using (FileStream fsOut = new FileStream(outputFile, FileMode.Create))
                {
                    fsOut.Write(iv, 0, iv.Length);

                    using (ICryptoTransform enc = aes.CreateEncryptor())
                    using (CryptoStream cs = new CryptoStream(fsOut, enc, CryptoStreamMode.Write))
                    using (FileStream fsIn = new FileStream(inputFile, FileMode.Open))
                    {
                        fsIn.CopyTo(cs);
                    }
                }
            }
        }

        static void DecryptFile(string inputFile, string outputFile, string key)
        {
            using (FileStream fsIn = new FileStream(inputFile, FileMode.Open))
            {
                using (Aes aes = Aes.Create())
                {
                    aes.Key = System.Text.Encoding.UTF8.GetBytes(key);

                    byte[] iv = new byte[16];
                    fsIn.Read(iv, 0, iv.Length); 

                    aes.IV = iv;

                    using (ICryptoTransform dec = aes.CreateDecryptor())
                    using (CryptoStream cs = new CryptoStream(fsIn, dec, CryptoStreamMode.Read))
                    using (FileStream fsOut = new FileStream(outputFile, FileMode.Create))
                    {
                        cs.CopyTo(fsOut);
                    }
                }
            }
        }

        private void btnChooseimage_Click(object sender, EventArgs e)
        {
            OpenFile();
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            if (ImagePath != "")
            {

                if (ImageExtension == ".png" || ImageExtension == ".bmp" || ImageExtension == ".jpg" || ImageExtension == ".jpeg")
                {

                    OpenTimer();

                    SetEncryptedFile();
                    EncryptFile(ImagePath, encryptedFile, Key);
                    lblLastRun.Text = DateTime.Now.ToShortTimeString();
                }
                else
                {
                    MessageBox.Show(
                               "The selected file is not a supported image.\n\nSupported formats: PNG, JPG, JPEG, BMP.",
                               "Invalid File Format",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show(
                      "Please select an image before starting the encryption process.",
                      "No Image Selected",
                      MessageBoxButtons.OK,
                      MessageBoxIcon.Information);
            }
        }

        void OpenTimer()
        {
            timer1.Start();
            SetStat(true);
            btnEncrypt.Enabled = false;
            btnDecrypt.Enabled = false;

        }

        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            if (ImagePath != "")
            {

                if (ImageExtension == ".bin")
                {
                    OpenTimer();
                    SetDecryptedFile();
                    DecryptFile(ImagePath, decryptedFile, Key);
                }
                else
                {
                    MessageBox.Show(
     "Please select a valid encrypted file (.bin).",
     "Invalid Encrypted File",
     MessageBoxButtons.OK,
     MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show(
    "Please select an encrypted file before starting the decryption process.",
    "No Encrypted File Selected",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information);
            }
        }

        void SetStat(bool Wait = false)
        {
            if(Wait)
            {
                lblStatus.Text = "Wait";
                pbStatColor.FillColor = Color.IndianRed;
                pbStatColor.BackColor = Color.FromArgb(246, 229, 229);
                pbStatBackground.FillColor = Color.FromArgb(246, 229, 229);
            }
            else
            {
                lblStatus.Text = "Ready";
                pbStatColor.FillColor = Color.FromArgb(87, 199, 138);
                pbStatColor.BackColor = Color.FromArgb(229, 246, 238);
                pbStatBackground.FillColor = Color.FromArgb(229, 246, 238);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            ticks++;

            if(ticks >= 2)
            {
                btnEncrypt.Enabled = true;
                SetStat();
                ticks = 0;
                btnDecrypt.Enabled = true;
                timer1.Stop();
            }
        }
    }
}
