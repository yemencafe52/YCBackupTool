namespace YCBackupTool
{
    using System;
    using System.Windows.Forms;
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "YemenCafee Database Backup|*.BAK";
            var r = saveFileDialog.ShowDialog();
            /*********************************/
            if (r == DialogResult.OK)
            {
                if (!(CUtilities.Backup(saveFileDialog.FileName)))
                {
                    MessageBox.Show("تعذر النسخ الاحتياطي لقاعدة البيانات", "أداة النسخ الأحتياطي لنظام يمن كافي", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                else
                {
                    MessageBox.Show("تم عمل نسخة قاعدة بيانات احتياطية بنجاح.", "اداة النسخ الاحتياطي لنظام يمن كافي", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("هل تريد استعادة نسخة احتياطية فعلاً؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading);
            if (res == DialogResult.Yes)
            {
                OpenFileDialog o = new OpenFileDialog();
                o.Filter = "YemenCafee Database Backup|*.BAK";
                var r = o.ShowDialog();
                /*********************/
                if (r == DialogResult.OK)
                {
                    if (!(new CUtilities().RestoreDatabase(o.FileName)))
                    {
                        MessageBox.Show("تعذر استعادة النسخة الاحتياطية .", "اداة النسخ الاحتياطي لنظام يمن كافي", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("تم استعادة نسخة قاعدة بيانات احتياطية بنجاح.", "اداة النسخ الاحتياطي لنظام يمن كافي", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                return;
            }
        }
    }
}
