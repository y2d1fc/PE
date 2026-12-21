using System;
using System.IO;
using System.Net;
using System.Diagnostics;
using System.Windows.Forms;
using System.Text;
using System.Xml;
using System.Collections;
using System.Globalization;

namespace Microsoft.Samples.AppUpdater
{
    //**************************************************************
    // WebFileLoader class
    // - Full of static helper methods for network & disk I/O
    //**************************************************************
    public class WebFileLoader
    {

        public static ICredentials Credentials;

        //**************************************************************
        // CheckForFileUpdate()	
        // - Checks to see if a newer file is on the server
        //**************************************************************
        public static bool CheckForFileUpdate(string url, string filePath)
        {
            HttpWebRequest Request = (HttpWebRequest)HttpWebRequest.Create(url);
            Request.Method = "HEAD";
            if (WebFileLoader.Credentials == null)
            {
              Request.Credentials = CredentialCache.DefaultCredentials;
            }
            else
            {
              Request.Credentials = Credentials;
            }
           

            //Set up the last modfied time header
            if (File.Exists(filePath))
                Request.IfModifiedSince = LastModFromDisk(filePath);

            HttpWebResponse Response;
            try
            {
              Response = Request.GetResponse() as HttpWebResponse;
            }
            catch (WebException e)
            {
                if (e.Response == null)
                {
                    Trace.WriteLine("Error accessing Url " + url);
                    throw;
                }

                HttpWebResponse errorResponse = (HttpWebResponse)e.Response;

                //if the file has not been modified
                if (errorResponse.StatusCode == HttpStatusCode.NotModified)
                {
                    e.Response.Close();
                    return false;
                }
                else
                {
                    e.Response.Close();
                    Trace.WriteLine("Error accessing Url " + url);
                    throw;
                }
            }
            //This case happens if no lastmodedate was specified, but the specified
            //file does exist on the server. 
            Response.Close();
            return true;
        }

        //**************************************************************
        // UpdateFile()	
        // - Copies the newer file on the server to the client
        //**************************************************************
        public static long UpdateFile(string url, string filePath)
        {
            HttpWebResponse Response;
            long fileLength = 0;

            //Retrieve the File
            HttpWebRequest Request = (HttpWebRequest)HttpWebRequest.Create(url);
            Request.Headers.Add("Translate: f");
            if (WebFileLoader.Credentials == null)
                Request.Credentials = CredentialCache.DefaultCredentials;
            else
                Request.Credentials = Credentials;
            //Set up the last modfied time header
            if (File.Exists(filePath))
                Request.IfModifiedSince = LastModFromDisk(filePath);

            try
            {
                Trace.Write(string.Format("Downloading {0}...", Path.GetFileName(filePath)));
                Response = Request.GetResponse() as HttpWebResponse;
            }
            catch (WebException e)
            {
                if (e.Response == null)
                {
                    Trace.WriteLine("Error accessing Url " + url);
                    throw;
                }

                HttpWebResponse errorResponse = (HttpWebResponse)e.Response;

                //if the file has not been modified
                if (errorResponse.StatusCode == HttpStatusCode.NotModified)
                {
                    e.Response.Close();
                    return fileLength;
                }
                else
                {
                    e.Response.Close();
                    Trace.WriteLine("Error accessing Url " + url);
                    throw;
                }
            }

            Stream respStream = null;
            fileLength = Response.ContentLength;

            try
            {
                respStream = Response.GetResponseStream();
                CopyStreamToDisk(respStream, filePath);

                DateTime d = System.Convert.ToDateTime(Response.GetResponseHeader("Last-Modified"));
                File.SetLastWriteTime(filePath, d);
            }
            catch (Exception)
            {
                Trace.WriteLine("APPMANAGER:  Error writing to:  " + filePath);
                throw;
            }
            finally
            {
                if (respStream != null)
                    respStream.Close();
                if (Response != null)
                    Response.Close();
            }

            return fileLength;
        }

        //**************************************************************
        // CopyDirectory()	
        // Does a deep copy
        // Returns the number of files copied
        // If keys is null, validates assemblies copied have been signed
        // by one of the provided keys.
        //**************************************************************
        public static int CopyDirectory(string url, string filePath)
        {
            Resource currentResource;
            int FileCount = 0;
            string newFilePath;
            SortedList DirectoryList = WebFileLoader.GetDirectoryContents(url, false);

            foreach (Object r in DirectoryList)
            {
                currentResource = (Resource)(((DictionaryEntry)r).Value);

                //If the directory doesn't exist, create it first
                if (!Directory.Exists(filePath))
                    Directory.CreateDirectory(filePath);

                //If it's a file than copy the file.
                if (!currentResource.IsFolder)
                {
                    FileCount++;
                    newFilePath = filePath + currentResource.Name;

                    //only update the file if it doesn't exist or if the one on the server
                    //returned a newer last modtime than the one on disk
                    if (!File.Exists(newFilePath))
                        UpdateFile(currentResource.Url, newFilePath);
                    else
                        if (currentResource.LastModified > LastModFromDisk(newFilePath))
                            UpdateFile(currentResource.Url, newFilePath);

                }
                //If it's a folder, download the folder itself.
                else
                {
                    newFilePath = filePath + currentResource.Name + "\\";
                    FileCount += CopyDirectory(currentResource.Url, newFilePath);
                }
            }
            return FileCount;
        }

        //**************************************************************
        // GetDirectoryContents()	
        // - Uses HTTP/DAV to get a list of directories
        //**************************************************************
        public static SortedList GetDirectoryContents(string url, bool deep)
        {
            //Retrieve the File
            HttpWebRequest Request = (HttpWebRequest)HttpWebRequest.Create(url);
            Request.Headers.Add("Translate: f");
            if (WebFileLoader.Credentials == null)
                Request.Credentials = CredentialCache.DefaultCredentials;
            else
                Request.Credentials = Credentials;
            string requestString = "";
            //string requestString = "<?xml version=\"1.0\" encoding=\"utf-8\" ?>" +
            //    "<a:propfind xmlns:a=\"DAV:\">" +
            //    "<a:prop>" +
            //    "<a:displayname/>" +
            //    "<a:iscollection/>" +
            //    "<a:getlastmodified/>" +
            //    "<a:getcontenttype/>" +
            //    "<a:getcontentlength/>" +
            //    "</a:prop>" +
            //    "</a:propfind>";

            Request.Method = "PROPFIND";
            if (deep == true)
                Request.Headers.Add("Depth: infinity");
            else
                Request.Headers.Add("Depth: 1");
            Request.ContentLength = requestString.Length;
            Request.ContentType = "text/xml";

            Stream requestStream = Request.GetRequestStream();
            requestStream.Write(Encoding.ASCII.GetBytes(requestString), 0, Encoding.ASCII.GetBytes(requestString).Length);
            requestStream.Close();

            HttpWebResponse Response;
            StreamReader respStream;
            try
            {
              Response = Request.GetResponse() as HttpWebResponse;
                respStream = new StreamReader(Response.GetResponseStream());
            }
            catch (WebException e)
            {
                Trace.WriteLine("APPMANAGER:  Error accessing Url " + url);
                throw e;
            }

            StringBuilder SB = new StringBuilder();

            char[] respChar = new char[1024];
            int BytesRead = 0;

            BytesRead = respStream.Read(respChar, 0, 1024);

            while (BytesRead > 0)
            {
                SB.Append(respChar, 0, BytesRead);
                BytesRead = respStream.Read(respChar, 0, 1024);
            }
            respStream.Close();

            SortedList ResourceList = new SortedList();
            XmlDocument XmlDoc = new XmlDocument();
            XmlDoc.LoadXml(SB.ToString());

            //Create an XmlNamespaceManager for resolving namespaces.
            XmlNamespaceManager nsmgr = new XmlNamespaceManager(XmlDoc.NameTable);
            nsmgr.AddNamespace("a", "DAV:");

            XmlNode multistatus = XmlDoc.SelectSingleNode("//a:multistatus", nsmgr);

            XmlNode response = multistatus.FirstChild;
            while (response != null)
            {
                XmlNode lasModified = response.SelectSingleNode("a:propstat/a:prop/a:getlastmodified", nsmgr);
                XmlNode contentType = response.SelectSingleNode("a:propstat/a:prop/a:getcontenttype", nsmgr);
                XmlNode contentLength = response.SelectSingleNode("a:propstat/a:prop/a:getcontentlength", nsmgr);
                XmlNode relativePath = response.SelectSingleNode("a:href", nsmgr);
                UriBuilder ub = new UriBuilder(url);
                ub.Path = relativePath.InnerText;
             

                Resource tempResource = new Resource();
                tempResource.Url = ub.Uri.AbsoluteUri;
                tempResource.LastModified = Convert.ToDateTime(lasModified.InnerText);
                if (contentType == null)
                {
                    tempResource.ContentType = null;
                    tempResource.IsFolder = false;
                }
                else
                {
                    tempResource.ContentType = contentType.InnerText;
                    tempResource.IsFolder = tempResource.ContentType.ToLower() == @"httpd/unix-directory";
                }
                //simple url decoding
                string decodedPath = ub.Uri.LocalPath.Replace("%20", " ");
                if (tempResource.IsFolder)
                    tempResource.Name = new DirectoryInfo(decodedPath).Name;
                else
                    tempResource.Name = Path.GetFileName(decodedPath);
                tempResource.ContentLength = contentLength == null ? 0 : Convert.ToInt64(contentLength.InnerText);
                if (ub.Uri != new Uri(url))
                    ResourceList.Add(tempResource.Url, tempResource);
                response = response.NextSibling;
            }


            return ResourceList;
        }

        //**************************************************************
        // UpdateFileList()	
        // - A multi-file UpdateFile
        //**************************************************************
        public static void UpdateFileList(SortedList fileList, string sourceUrl, string destPath)
        {
            Resource currentResource;

            //If the directory doesn't exist, create it first
            if (!Directory.Exists(destPath))
                Directory.CreateDirectory(destPath);

            foreach (Object o in fileList)
            {
                currentResource = (Resource)(((DictionaryEntry)o).Value);

                string url = sourceUrl + currentResource.Name;
                string FilePath = destPath + currentResource.Name;
                WebFileLoader.UpdateFile(url, FilePath);
            }
        }

        //**************************************************************
        // GetLastModTime()	
        // - Gets the last mode time for a file on the server
        //**************************************************************
        public static DateTime GetLastModTime(string url)
        {
            HttpWebResponse Response = null;

            HttpWebRequest Request = (HttpWebRequest)HttpWebRequest.Create(url);
            Request.Method = "HEAD";
            if (WebFileLoader.Credentials == null)
                Request.Credentials = CredentialCache.DefaultCredentials;
            else
                Request.Credentials = Credentials;

              try
              {
                Response = Request.GetResponse() as HttpWebResponse;
              }
              catch (WebException e)
              {
                Trace.WriteLine("Error accessing Url " + url);
   
                throw;
              }
              finally
              {
                if (Response != null)
                  Response.Close();
              }

            DateTime d = System.Convert.ToDateTime(Response.GetResponseHeader("Last-Modified"));
            return d;

        }

        //**************************************************************
        // LoadFile()	
        // - Returns a stream to a file on a web server
        //**************************************************************
        public static Stream LoadFile(string url)
        {
            HttpWebResponse Response;

            //Retrieve the File
            HttpWebRequest Request = (HttpWebRequest)HttpWebRequest.Create(url);
            if (WebFileLoader.Credentials == null)
                Request.Credentials = CredentialCache.DefaultCredentials;
            else
                Request.Credentials = Credentials;

            try
            {
              Response = Request.GetResponse() as HttpWebResponse;
            }
            catch (WebException)
            {
                Trace.WriteLine("Error accessing Url " + url);
                throw;
            }

            return Response.GetResponseStream();
        }

        //**************************************************************
        // CheckForFileUpdate()	
        // - Checks if the file on the server is newer than the given date
        //**************************************************************
        public static bool CheckForFileUpdate(string url, DateTime lastModeTime)
        {
            HttpWebRequest Request = (HttpWebRequest)HttpWebRequest.Create(url);
            Request.Method = "HEAD";

            Request.IfModifiedSince = lastModeTime;
            if (WebFileLoader.Credentials == null)
                Request.Credentials = CredentialCache.DefaultCredentials;
            else
                Request.Credentials = Credentials;

            HttpWebResponse Response;
            try
            {
              Response = Request.GetResponse() as HttpWebResponse;
            }
            catch (WebException e)
            {
                if (e.Response == null)
                {
                    Trace.WriteLine("Error accessing Url " + url);
                    throw;
                }

                HttpWebResponse errorResponse = (HttpWebResponse)e.Response;

                //if the file has not been modified
                if (errorResponse.StatusCode == HttpStatusCode.NotModified)
                {
                    e.Response.Close();
                    return false;
                }
                else
                {
                    e.Response.Close();
                    Trace.WriteLine("Error accessing Url " + url);
                    throw;
                }
            }
            //This case happens if no lastmodedate was specified, but the specified
            //file does exist on the server. 
            Response.Close();
            return true;
        }

        //**************************************************************
        // GetFileCount()	
        // - Gets the list of files on the server.  Useful when downloading
        // many files and you need the file count for a progress indicator
        //**************************************************************
        public static int GetFileCount(string filePath)
        {

            string[] directories = Directory.GetDirectories(filePath);
            string[] files = Directory.GetFiles(filePath);
            string name;

            int count = 0;
            count = files.Length + directories.Length;

            foreach (string directory in directories)
            {
                name = directory.Remove(0, directory.LastIndexOf("\\") + 1);

                count = count + GetFileCount(filePath + name + "\\");
            }

            return count;
        }

        //**************************************************************
        // CopyStreamToDisk()	
        //**************************************************************
        private static void CopyStreamToDisk(Stream responseStream, String filePath)
        {
            byte[] buffer = new byte[4096];
            int length;

            //Copy to a temp file first so that if anything goes wrong with the network
            //while downloading the file, we don't actually update the real on file disk
            //This essentially gives us transaction like semantics.
            Random Rand = new Random();
            string tempPath = Environment.GetEnvironmentVariable("temp") + "\\";
            tempPath += filePath.Remove(0, filePath.LastIndexOf("\\") + 1);
            tempPath += Rand.Next(10000).ToString() + ".tmp";

            FileStream AFile = File.Open(tempPath, FileMode.Create, FileAccess.ReadWrite);

            length = responseStream.Read(buffer, 0, 4096);
            while (length > 0)
            {
                AFile.Write(buffer, 0, length);
                length = responseStream.Read(buffer, 0, 4096);
            }
            AFile.Close();

            if (File.Exists(filePath))
                File.Delete(filePath);
            File.Move(tempPath, filePath);
        }

        //**************************************************************
        // LastModFromDisk()	
        //**************************************************************
        public static DateTime LastModFromDisk(string filePath)
        {
            FileInfo f = new FileInfo(filePath);
            return (f.LastWriteTime);
        }

        //**************************************************************
        // CopyAndRename()	
        //**************************************************************
        public static void CopyAndRename(string source, string dest)
        {
            string[] directories = Directory.GetDirectories(source);
            string[] files = Directory.GetFiles(source);
            string name;

            //If the directory doesn't exist, create it first
            if (!Directory.Exists(dest))
                Directory.CreateDirectory(dest);

            foreach (string file in files)
            {
                name = file.Remove(0, file.LastIndexOf("\\") + 1);
                //MessageBox.Show(name);

                if (File.Exists(dest + name))
                    File.Delete(dest + name);

                File.Move(file, dest + name);
            }

            foreach (string directory in directories)
            {
                name = directory.Remove(0, directory.LastIndexOf("\\") + 1);
                //MessageBox.Show(name);

                if (!Directory.Exists(dest + name + "\\"))
                    Directory.CreateDirectory(dest + name + "\\");

                CopyAndRename(source + name + "\\", dest + name + "\\");
            }

            Directory.Delete(source, true);
        }

        //**************************************************************
        // CreateHttpsUrl()	
        //**************************************************************
        public static string CreateHttpsUrl(string url)
        {
            url = url.ToLower(new CultureInfo("en-US"));
            if (url.StartsWith("https"))
                return url;
            else
            {
                return url.Insert(4, "s");
            }
        }

    }
}
