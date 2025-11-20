namespace Paperman
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void read_file_Click(object sender, MouseEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text Files | *.txt";
            ofd.ShowDialog();
            if (ofd.FileName != "")
            {
                richTextBox1.Text = File.ReadAllText(ofd.FileName);
            }
        }

        private void update_file_Click(object sender, MouseEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text Files | *.txt";
            ofd.ShowDialog();
            if (ofd.FileName != "")
            {
                File.AppendAllText(ofd.FileName, richTextBox1.Text);
            }
        }

        private void save_file_Click(object sender, MouseEventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text Files | *.txt";
            sfd.FileName = "Text";
            sfd.ShowDialog();
            if (sfd.FileName != "")
            {
                File.Create(sfd.FileName).Close();
                File.WriteAllText(sfd.FileName, richTextBox1.Text);
            }
        }

        private void remove_file_Click(object sender, MouseEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "All Files | *.*";
            ofd.ShowDialog();
            if (ofd.FileName != "")
            {
                File.Delete(ofd.FileName);
            }
        }

        private void copy_file_Click(object sender, MouseEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "All Files | *.*";
            ofd.ShowDialog();
            if (ofd.FileName != "")
            {
                int count = 1;
                string newfile_name = Path.GetFileNameWithoutExtension(ofd.FileName) + "_copy" + count + Path.GetExtension(ofd.FileName);
                string directory = Path.GetDirectoryName(ofd.FileName);
                newfile_name = Path.Combine(directory, newfile_name);
                while (File.Exists(newfile_name))
                {
                    count++;
                    newfile_name = Path.GetFileNameWithoutExtension(ofd.FileName) + "_copy" + count + Path.GetExtension(ofd.FileName);
                    newfile_name = Path.Combine(directory, newfile_name);
                }
                File.Copy(ofd.FileName, newfile_name);
            }
        }

    }
}
