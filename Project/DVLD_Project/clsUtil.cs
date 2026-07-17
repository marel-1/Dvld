using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project
{
    internal class clsUtil
    {
        static public bool CreateFolderIfNotExists(string folderName)
        {
            {
                if (Directory.Exists(folderName))
                {
                    return true;
                }


                try
                {


                    Directory.CreateDirectory(folderName);
                    return true;
                }
                catch
                {
                    return false;
                }

            }
        }

        public static string ReplaceFileNameWithGuid(string fileName)
        {
            FileInfo F = new FileInfo(fileName);
            string exn = F.Extension;
            Guid id = Guid.NewGuid();
            return (id.ToString() + exn);







        }

        static public bool CopyImageToProjectImagesFolder(ref string SourceImageFile)
        {
            string DFolder = @"c:\DVLD-people-Images\";


            if (!CreateFolderIfNotExists(DFolder))
            {
                return false;
            }
            string DFile = DFolder+ReplaceFileNameWithGuid(SourceImageFile);
            try
            {

                File.Copy(SourceImageFile, DFile, true);


            }
            catch(IOException iox)
            {
                MessageBox.Show(iox.Message, "Error", MessageBoxButtons.OK);
                return false;



            }
            SourceImageFile = DFile;
            return true;










        }
    }
}
