using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ClsErrorLog
/// </summary>
public class ClsErrorLog
{
	public ClsErrorLog()
	{
		
	}
        public static string strPath = AppDomain.CurrentDomain.BaseDirectory;
        public static string strLogFileDirectory = strPath + @"ErrorLog\Errors";
        public static string strLogFilePath = strPath + @"ErrorLog\Errors\log_" + DateTime.Now.ToString("yyyy_MMMM") + ".txt";


        public void WriteToLog(string msg)
        {
            try
            {
            if (!Directory.Exists(strLogFileDirectory))
            {
                Directory.CreateDirectory(strLogFileDirectory);
            }
                if (!File.Exists(strLogFilePath))
                {
                    File.Create(strLogFilePath).Close();
                }
                using (StreamWriter w = File.AppendText(strLogFilePath))
                {
                   // w.WriteLine("\r<div classLog: ");
                    w.WriteLine( DateTime.Now.ToString(CultureInfo.InvariantCulture));
                    string err =  msg ;
                    w.WriteLine(err);
                    w.Flush();
                    w.Close();
                }
            }
            catch(Exception Ex)
            {
                //throw Ex;
            }

        }

        public string ReadLogFile()
        {
            try
            {
                string filePath = strLogFilePath;//string.Concat(Path.Combine(_templateDirectory, templateName), ".txt");

                StreamReader sr = new StreamReader(filePath);
                string body = sr.ReadToEnd();
                sr.Close();
                return body;
            }
            catch (Exception exp)
            {
                WriteToLog(exp.ToString());
                return "Error";
                //throw exp;
            }
        }

        public string getLogFileList()
        {
            try
            {
                string strPath = AppDomain.CurrentDomain.BaseDirectory;
                DirectoryInfo dinfo = new DirectoryInfo(strPath + @"ErrorLog\Errors");
                // What type of file do we want?...
                string logList = "";

                System.IO.FileInfo[] Files = dinfo.GetFiles("*.txt");
                // Iterate through each file, displaying only the name inside the listbox...


                foreach (System.IO.FileInfo file in Files)
                {
                    logList += file.Name + "/";
                }



                return logList.Substring(0, logList.Length - 1);
            }
            catch (Exception exp)
            {
                ClsErrorLog errlog = new ClsErrorLog();
                errlog.WriteToLog(exp.ToString());
                return "error";
                //throw exp;
            }

        }

        public string renameFile()
        {
            try
            {
                string strPath = AppDomain.CurrentDomain.BaseDirectory;
                // System.IO.File.Move(
                //System.IO.FileInfo fi = new System.IO.FileInfo(strPath + @"log\log.txt");

                //fi.MoveTo("log[" + DateTime.Now.ToString() + @"].txt");



                System.IO.File.Move(strPath + @"ErrorLog\Errors\log_" + DateTime.Now.ToString("yyyy_MMMM") + ".txt", strPath + @"ErrorLog\Errors\log(" + DateTime.Now.ToString().Replace('/', '-').Replace(':', '-') + ").txt");
                createNewLog();
                return "success";
            }
            catch (Exception exp)
            {
                ClsErrorLog errlog = new ClsErrorLog();
                errlog.WriteToLog(exp.ToString());
                return "failed";
                //throw exp;
            }

        }
        public void createNewLog()
        {
            try
            {
                string strPath = AppDomain.CurrentDomain.BaseDirectory;
            if (!Directory.Exists(strPath + @"ErrorLog/Errors"))
                {
                Directory.CreateDirectory(strPath + @"ErrorLog/Errors");
                }

            if (!System.IO.File.Exists(strPath + @"ErrorLog /Errors/log_" + DateTime.Now.ToString("yyyy_MMMM") + ".txt"))
            {
                System.IO.File.Create(strPath + @"ErrorLog/Errors/log_" + DateTime.Now.ToString("yyyy_MMMM") + ".txt");
                }

            }
            catch (Exception exp)
            {
                ClsErrorLog errlog = new ClsErrorLog();
                errlog.WriteToLog(exp.ToString());
                //throw exp;
            }
      
    }



 
}