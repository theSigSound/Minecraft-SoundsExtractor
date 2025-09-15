using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;


namespace MinecraftExtractor
{
    public partial class Form1 : Form
    {
        private string outputBaseDir;

        public Form1()
        {
            InitializeComponent();
            LoadIndexes();
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            outputBaseDir = Path.GetDirectoryName(Application.ExecutablePath);
            textBox1.Text = outputBaseDir;
        }


        private void LoadIndexes()
        {
            string indexesPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft", "assets", "indexes");
            if (Directory.Exists(indexesPath))
            {
                comboBox1.Items.Clear();
                foreach (string file in Directory.GetFiles(indexesPath, "*.json"))
                {
                    comboBox1.Items.Add(Path.GetFileName(file));
                }
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog fileDialog = new OpenFileDialog())
            {
                fileDialog.Filter = "JSON Files (*.json)|*.json";
                if (fileDialog.ShowDialog() == DialogResult.OK)
                {
                    comboBox1.Text = Path.GetFileName(fileDialog.FileName);
                }
            }
        }
        private void LoadExtensions()
        {
            string selectedIndexFile = comboBox1.Text;
            if (string.IsNullOrEmpty(selectedIndexFile)) return;

            string indexFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft", "assets", "indexes", selectedIndexFile);

            try
            {
                string jsonContent = File.ReadAllText(indexFilePath);
                JObject jsonObject = JObject.Parse(jsonContent);
                JObject objects = (JObject)jsonObject["objects"];

                HashSet<string> extensions = new HashSet<string>();
                foreach (var property in objects.Properties())
                {
                    string fileName = property.Name;
                    string extension = Path.GetExtension(fileName);
                    if (!string.IsNullOrEmpty(extension))
                    {
                        extensions.Add(extension);
                    }
                }

                comboBox3.Items.Clear();
                foreach (string ext in extensions.OrderBy(x => x))
                {
                    comboBox3.Items.Add(ext);
                }

                comboBox2.Items.Clear();
                foreach (var property in objects.Properties().OrderBy(p => p.Name))
                {
                    comboBox2.Items.Add(property.Name); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"JSONの読み込みエラー: {ex.Message}");
            }
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedIndexFile = comboBox1.Text;
            string selectedExtension = comboBox3.Text;

            if (string.IsNullOrEmpty(selectedIndexFile)) return;

            string indexFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft", "assets", "indexes", selectedIndexFile);

            try
            {
                string jsonContent = File.ReadAllText(indexFilePath);
                JObject jsonObject = JObject.Parse(jsonContent);
                JObject objects = (JObject)jsonObject["objects"];

                comboBox2.Items.Clear();
                foreach (var property in objects.Properties().OrderBy(p => p.Name))
                {
                    string fileName = property.Name;
                    string extension = Path.GetExtension(fileName);

                    if (extension == selectedExtension || string.IsNullOrEmpty(selectedExtension))
                    {
                        comboBox2.Items.Add(fileName);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"JSONの読み込みエラー: {ex.Message}");
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            string selectedIndexFile = comboBox1.Text;
            string selectedExtension = comboBox3.Text;
            bool processAll = checkBox1.Checked;

            if (string.IsNullOrEmpty(selectedIndexFile))
            {
                MessageBox.Show("JSONファイルを選択してください。");
                return;
            }

            if (!processAll && string.IsNullOrEmpty(comboBox2.Text))
            {
                MessageBox.Show("処理対象のファイルを選択してください。");
                return;
            }

            ProcessFiles(processAll, selectedExtension, comboBox2.Text);
        }

        private void ProcessFiles(bool processAll, string selectedExtension, string selectedFile)
        {
            string selectedIndexFile = comboBox1.Text;
            string objectsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft", "assets", "objects");

            // JSONファイル名をフォルダ名として使用
            string jsonFolderName = Path.GetFileNameWithoutExtension(selectedIndexFile);
            string outputDir = Path.Combine(outputBaseDir, jsonFolderName);

            string indexFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ".minecraft", "assets", "indexes", selectedIndexFile);

            try
            {
                string jsonContent = File.ReadAllText(indexFilePath);
                JObject jsonObject = JObject.Parse(jsonContent);
                JObject objects = (JObject)jsonObject["objects"];

                foreach (var property in objects.Properties())
                {
                    string fileName = property.Name;
                    string extension = Path.GetExtension(fileName);
                    string hash = objects[fileName]["hash"].ToString();

                    if (!processAll && fileName != selectedFile) continue; 
                    if (processAll && !string.IsNullOrEmpty(selectedExtension) && extension != selectedExtension) continue; 

                    string sourceFilePath = Path.Combine(objectsDir, hash.Substring(0, 2), hash);
                    string destFilePath = Path.Combine(outputDir, fileName.Replace('/', '\\'));

                    Directory.CreateDirectory(Path.GetDirectoryName(destFilePath));
                    File.Copy(sourceFilePath, destFilePath, true);
                }

                MessageBox.Show("出力が完了しました。");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ファイルコピーエラー: {ex.Message}");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadExtensions();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            comboBox2.Enabled = !checkBox1.Checked; 
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (var folderBrowser = new FolderBrowserDialog())
            {
                folderBrowser.Description = "出力先フォルダを選択してください";
                folderBrowser.SelectedPath = outputBaseDir;

                if (folderBrowser.ShowDialog() == DialogResult.OK)
                {
                    outputBaseDir = folderBrowser.SelectedPath;
                    textBox1.Text = outputBaseDir;
                }
            }
        }
    }
}
