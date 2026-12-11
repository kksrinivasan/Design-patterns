// The author's email form is provided as a standalone source example. It uses
// the companion's runtime secret configuration and requires an SMTP server
// that supports STARTTLS. The Railway application does not open this form.
using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace EmailClient
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonAttachFile_Click(object sender, EventArgs e)
        {
            using (var files = new OpenFileDialog { Multiselect = true })
            {
                if (files.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                foreach (string path in files.FileNames)
                {
                    var item = new ListViewItem(path);
                    item.SubItems.Add(string.Format("{0:N0} KB", Math.Ceiling(new FileInfo(path).Length / 1024.0)));
                    listViewFiles.Items.Add(item);
                }
            }
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                for (int index = listViewFiles.SelectedItems.Count - 1; index >= 0; index--)
                {
                    listViewFiles.Items.Remove(listViewFiles.SelectedItems[index]);
                }
            }
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            try
            {
                SendEmail();
                MessageBox.Show(this, "Message sent.", "Email sample");
            }
            catch (Exception ex) when (
                ex is SmtpException || ex is ConfigurationErrorsException ||
                ex is FormatException || ex is ArgumentException ||
                ex is IOException || ex is UnauthorizedAccessException ||
                ex is InvalidOperationException)
            {
                MessageBox.Show(this, ex.Message, "Email could not be sent");
            }
        }

        private void SendEmail()
        {
            string password = CompanionConfiguration.GetRequiredEnvironmentVariable("COMPANION_RAILWAY_SMTP_PASSWORD");
            using (var message = new MailMessage())
            using (var client = new SmtpClient(textBoxHostname.Text.Trim(), (int)numericUpDownPort.Value))
            {
                message.From = new MailAddress(textBoxFrom.Text.Trim());
                message.To.Add(textBoxTo.Text.Trim());
                message.Subject = textBoxSubject.Text;
                message.Body = textBoxBody.Text;
                foreach (ListViewItem file in listViewFiles.Items)
                {
                    message.Attachments.Add(new Attachment(file.Text));
                }

                client.EnableSsl = true;
                client.Timeout = 15000;
                client.Credentials = new NetworkCredential(textBoxUsername.Text.Trim(), password);
                client.Send(message);
            }
        }
    }
}
