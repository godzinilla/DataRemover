using System;
using System.IO;
using System.Threading;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DataRemover
{
    public partial class DataRemover : Form
    {
        /* VARIABLES */
        #region variables
        static string userName = Environment.UserName;
        static string s4nMainDir = @"C:\SilkTest\Projects\";
        static string uiaMainDir = @"C:\ATFramework\UIAFramework\";
        static string tipMainDir = @"C:\SilkTest\Projects\GENZ\Utils\Utils\java\Tip\";
        string s4nResults_dir = s4nMainDir + @"Silk4Net\TestResults";
        string uiaResults_dir = uiaMainDir + @"TestResults";
        string tipResults_dir = tipMainDir + @"TestResults";
        //string s4n417XTR_Dir = s4nMainDir + @"Silk4Net_4_1_7_X\TestResults";
        //string s4n4110XTR_Dir = s4nMainDir + @"Silk4Net_4_1_10_X\TestResults";
        //string s4n4111XTR_Dir = s4nMainDir + @"Silk4Net_4_1_11_X\TestResults";
        //string s4n4112XTR_Dir = s4nMainDir + @"Silk4Net_4_1_12_X\TestResults";
        List<string> appData_dirs = new List<string>()
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Silk"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SoftComputer"),
            @"C:\Users\" + userName + @"\AppData\Roaming\Silk\SilkTest\logs",
            @"C:\Users\" + userName + @"\AppData\Local\Silk\SilkTest\logs"
        };
        List<string> temp_dirs = new List<string>()
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Temp"),
            @"C:\Temp"
        };

        List<string> foldersToClear = new List<string>();

        double size = 0;
        string unit = string.Empty;
        List<string> lockedFiles = new List<string>();
        //bool folderLocked = false;
        #endregion

        /* INITIALIZER */
        #region initializer
        public DataRemover()
        {
            InitializeComponent();
        }
        #endregion

        /* MAIN LOADER */
        #region main loader
        private void DataRemover_Load(object sender, EventArgs e)
        {
            this.ttAppData.SetToolTip(this.cbAppData, String.Join("\n", appData_dirs));
            this.ttTemporary.SetToolTip(this.cbTemporary, String.Join("\n", temp_dirs));
            this.ttS4N.SetToolTip(this.cbS4N, s4nResults_dir);
            this.ttUIA.SetToolTip(this.cbUIA, uiaResults_dir);
            this.ttTIP.SetToolTip(this.cbTIP, tipResults_dir);
            //this.ttS4N_4110X.SetToolTip(this.cbS4N_4110X, s4n4110XTR_Dir);
            //this.ttS4N_4111X.SetToolTip(this.cbS4N_4111X, s4n4111XTR_Dir);
            //this.ttS4N_4112X.SetToolTip(this.cbS4N_4112X, s4n4112XTR_Dir);
        }
        #endregion

        /* POPUPS */
        #region popups
        private void ttAppData_Popup(object sender, PopupEventArgs e)
        {

        }

        private void ttTemporary_Popup(object sender, PopupEventArgs e)
        {

        }

        private void ttS4N_Popup(object sender, PopupEventArgs e)
        {

        }

        private void ttUIA_Popup(object sender, PopupEventArgs e)
        {

        }

        private void ttTIP_Popup(object sender, PopupEventArgs e)
        {

        }

        //private void ttS4N_4110X_Popup(object sender, PopupEventArgs e)
        //{

        //}

        //private void ttS4N_4111X_Popup(object sender, PopupEventArgs e)
        //{

        //}

        //private void ttS4N_4112X_Popup(object sender, PopupEventArgs e)
        //{

        //}


        #endregion

        /* CHECKERS */
        #region checkers
        private void cbAll_CheckedChanged(object sender, EventArgs e)
        {
            if (cbAll.Checked)
            {
                cbAppData.Checked = true;
                cbTemporary.Checked = true;
                cbS4N.Checked = true;
                cbUIA.Checked = true;
                cbTIP.Checked = true;
                //cbS4N_4110X.Checked = true;
                //cbS4N_4111X.Checked = true;
                //cbS4N_4112X.Checked = true;
            }
            else
            {
                cbAppData.Checked = false;
                cbTemporary.Checked = false;
                cbS4N.Checked = false;
                cbUIA.Checked = false;
                cbAll.Checked = false;
                cbTIP.Checked = false;
                //cbS4N_4110X.Checked = false;
                //cbS4N_4111X.Checked = false;
                //cbS4N_4112X.Checked = false;
            }
            btnClearChecked_Status();
        }

        private void cbAppData_CheckedChanged(object sender, EventArgs e)
        {
            btnClearChecked_Status();
        }

        private void cbTemporary_CheckedChanged(object sender, EventArgs e)
        {
            btnClearChecked_Status();
        }

        private void cbS4N_CheckedChanged(object sender, EventArgs e)
        {
            btnClearChecked_Status();
        }

        private void cbUIA_CheckedChanged(object sender, EventArgs e)
        {
            btnClearChecked_Status();
        }

        private void cbTIP_CheckedChanged(object sender, EventArgs e)
        {
            btnClearChecked_Status();
        }

        //private void cbS4N_4110X_CheckedChanged(object sender, EventArgs e)
        //{
        //    btnClearChecked_Status();
        //}

        //private void cbS4N_4111X_CheckedChanged(object sender, EventArgs e)
        //{
        //    btnClearChecked_Status();
        //}

        //private void cbS4N_4112X_CheckedChanged(object sender, EventArgs e)
        //{
        //    btnClearChecked_Status();
        //}
        #endregion

        /* BUTTON ENABLING/DISABLING */
        #region button enabling/disalbing
        private void btnClearChecked_Status()
        {
            //if (!cbAppData.Checked && !cbTemporary.Checked && !cbS4N.Checked && !cbUIA.Checked && !cbS4N_4110X.Checked && !cbS4N_4111X.Checked && !cbS4N_4112X.Checked && !cbTIP.Checked)
            //{
            //    btnClearChecked.Enabled = false;
            //    cbAll.Checked = false;
            //}
            //else if (cbAppData.Checked && cbTemporary.Checked && cbS4N.Checked && cbUIA.Checked && cbS4N_4110X.Checked && cbS4N_4111X.Checked && cbS4N_4112X.Checked && cbTIP.Checked)
            //{
            //    cbAll.Checked = true;
            //}
            //else
            //{
            //    btnClearChecked.Enabled = true;
            //}
            if (!cbAppData.Checked && !cbTemporary.Checked && !cbS4N.Checked && !cbUIA.Checked && !cbTIP.Checked)
            {
                btnClearChecked.Enabled = false;
                cbAll.Checked = false;
            }
            else if (cbAppData.Checked && cbTemporary.Checked && cbS4N.Checked && cbUIA.Checked && cbTIP.Checked)
            {
                cbAll.Checked = true;
            }
            else
            {
                btnClearChecked.Enabled = true;
            }
        }
        #endregion

        /* BUTTON */
        #region button click
        System.Media.SoundPlayer czysciutko = new System.Media.SoundPlayer(Properties.Resources.czysciutko);
        private void btnClearChecked_Click(object sender, EventArgs e)
        {
            lockedFiles.Clear();
            foldersToClear.Clear();
            if (cbAppData.Checked)
            {
                foldersToClear.AddRange(appData_dirs);
                //foldersToClear.Add(appDataLocal_dir);
                //foldersToClear.Add(appDataRoaming_dir);
            }
            if (cbTemporary.Checked)
            {
                foldersToClear.AddRange(temp_dirs);
                //foldersToClear.Add(tempAppData_dir);
                //foldersToClear.Add(tempC_dir);
            }
            if (cbS4N.Checked)
            {
                foldersToClear.Add(s4nResults_dir);
            }
            if (cbUIA.Checked)
            {
                foldersToClear.Add(uiaResults_dir);
            }
            if (cbTIP.Checked)
            {
                foldersToClear.Add(tipResults_dir);
            }
            //if (cbS4N_4110X.Checked)
            //{
            //    foldersToClear.Add(s4n4110XTR_Dir);
            //}
            //if (cbS4N_4111X.Checked)
            //{
            //    foldersToClear.Add(s4n4111XTR_Dir);
            //}
            //if (cbS4N_4112X.Checked)
            //{
            //    foldersToClear.Add(s4n4112XTR_Dir);
            //}

            foreach (string folder in foldersToClear)
            {
                if (Directory.Exists(folder))
                {
                    try
                    {
                        //size += Directory.GetFiles(folder, "*", SearchOption.AllDirectories).Sum(t => (new FileInfo(t).Length));
                        size += clearFolder(folder);
                    }
                    catch { }
                }
            }

            if (size >= 1024 && size < 1048576)
            {
                size = size / 1024;
                unit = "KB";
            }
            else if (size >= 1048576 && size < 1073741824)
            {
                size = size / 1048576;
                unit = "MB";
            }
            else if (size >= 1073741824 && size < 1099511628000)
            {
                size = size / 1073741824;
                unit = "GB";
            }
            else if (size >= 1099511628000)
            {
                size = size / 1099511628000;
                unit = "TB";
            }
            else if (size < 1024)
            {
                unit = "B";
            }

            size = Math.Round(size, 2);

            if (size <= 0)
            {
                czysciutko.Play();
                MessageBox.Show("There are no files to delete (excluding ones which currently are in use)");
                size = 0;
                unit = string.Empty;
            }
            else
            {
                czysciutko.Play();
                MessageBox.Show("Deleted " + size + " " + unit + " of files");
                size = 0;
                unit = string.Empty;
            }
        }
        #endregion

        /* CLEAR FOLDER FUNCTION */
        #region clearing function
        private long clearFolder(string folderPath)
        {
            long deletedSize = 0;
            DirectoryInfo dir = new DirectoryInfo(folderPath);

            foreach (FileInfo fi in dir.GetFiles())
            {
                Cursor.Current = Cursors.WaitCursor;
                try
                {
                    fi.IsReadOnly = false;
                    if (!IsFileLocked(fi))
                    {
                        deletedSize += fi.Length;
                        fi.Delete();
                    }
                    else
                    {
                        lockedFiles.Add(fi.FullName);
                    }
                }
                catch
                {
                    lockedFiles.Add(fi.FullName);
                }
            }
            foreach (DirectoryInfo di in dir.GetDirectories())
            {
                try
                {
                    deletedSize += clearFolder(di.FullName);
                    if (!lockedFiles.Any(p => p.StartsWith(di.FullName, StringComparison.OrdinalIgnoreCase)))
                    {
                        di.Delete(true);
                    }
                }
                catch { }
            }
            Cursor.Current = Cursors.Arrow;
            return deletedSize;
        }
        #region old
        //private void clearFolder(string folderPath)
        //{
        //    DirectoryInfo dir = new DirectoryInfo(folderPath);
        //    int counter = 1; // 10
        //    foreach (FileInfo fi in dir.GetFiles())
        //    {
        //        Cursor.Current = Cursors.WaitCursor;
        //        while (IsFileLocked(fi) && counter > 0)
        //        {
        //            counter--;
        //        }
        //        if (counter != 0)
        //        {
        //            try
        //            {
        //                fi.Delete();
        //                counter = 1; //10
        //                Cursor.Current = Cursors.Arrow;
        //            }
        //            catch
        //            {
        //                counter = 0;
        //            }
        //        }
        //        else
        //        {
        //            counter = 1; //10
        //            Cursor.Current = Cursors.Arrow;
        //            GC.Collect();
        //            GC.WaitForPendingFinalizers();
        //            size = size - fi.Length;
        //            continue;
        //        }
        //    }

        //    foreach (DirectoryInfo di in dir.GetDirectories())
        //    {
        //        try
        //        {
        //            Cursor.Current = Cursors.WaitCursor;
        //            clearFolder(di.FullName);
        //            foreach (string path in lockedFiles)
        //            {
        //                if (path.Contains(di.FullName))
        //                {
        //                    folderLocked = true;
        //                    break;
        //                }
        //            }
        //            if (folderLocked == false)
        //            {
        //                try
        //                {
        //                    di.Delete(true);
        //                }
        //                catch 
        //                {
        //                    folderLocked = false;
        //                }
        //            }
        //            else
        //            {
        //                folderLocked = false;
        //                continue;
        //            }
        //            Cursor.Current = Cursors.Arrow;
        //        }
        //        catch (IOException) { }
        //    }
        //}
        #endregion
        #endregion

        /* FILE LOCKED CHECKER */
        #region file locked checker
        protected virtual bool IsFileLocked(FileInfo file)
        {
            FileStream stream = null;

            try
            {
                stream = file.Open(FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException)
            {
                if (!lockedFiles.Contains(file.FullName))
                {
                    lockedFiles.Add(file.FullName);
                    return true;
                }
                else
                {
                    return true;
                }
            }
            finally
            {
                if (stream != null)
                    stream.Close();
            }

            return false;
        }
        #endregion
    }
}

