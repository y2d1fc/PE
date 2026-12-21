using System;
using System.Collections.Generic;
using System.Text;
using RWeb.Infrastructure.Security.Authorization.Interface.Services;

using CrypKeyNET6;

using PDSILicense_PE;   //ARS-20120922 ex ARS-20120430

namespace RWeb.Infrastructure.Security.RWeb6Security
{

    /// <summary>
    /// Represents RWeb5 license checking (utilize Crypkey lib).
    /// </summary>
    public class RWeb5License : ILicense
    {
        #region Constants for Crypkey

        private const string MasterKey = "1ce74739c412bf4b385ec3f7f42223b1eeef33d3b6fb961211f6e680aa7de1c9d595d29407834d6cedbec602142b373db33dad3acc4e52e682830a74ec760590fa013cb0bd898c07bb0fe9f4ffe4e1821f6a19d470959fe5fec81a033c106dabea0ed367b45f1a1237bb3268bf84ffa071db08b0aa095cd80e21fa0a51ff0e73";
        private const string UserKey = "D4AA 92B4 37F9 95C3 A1";

        #endregion

        #region ILicense Members

        //public void Authorize(RWebPermission p)
        //{
        //    try
        //    {
        //        // Instantiate license checking object
        //        CrypKeyNET6.CrypKey license = new CrypKeyNET6.CrypKey();

        //        // Initialize license
        //        string filePath = getLicensePath();
        //        CrypKeyNET6.CKInitErrorEnum result = license.InitCrypKey(filePath, MasterKey, UserKey, 0, 300); // 300 seconds

        //        // If not OK, just throw exception
        //        if (result != CrypKeyNET6.CKInitErrorEnum.CKInitOk)
        //        {
        //            string msg = "An error has occured in the licensing protection software. Please note the following error:\n" + license.ExplainErr(CrypKeyNET6.CKExplainEnum.CKAuthError, (int)result) + @"\nError Number:" + ((int)result).ToString();
        //            throw new RWeb5SecurityException(msg);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("License initialization was failed:\n" + ex.Message, ex);
        //    }
        //}

        //ARS-20120507 ex ARS-20120430
        //private void checkLicenseEx()
        //{
        //    try
        //    {
        //        string filePath = getLicensePath();
        //        PDSILicense.RWebLicenseManager licenseManager = new RWebLicenseManagerClass();
                
        //        string folderPath = System.IO.Path.GetDirectoryName(filePath);
        //        licenseManager.set_LocalExeFolder(ref folderPath);

        //        int result = licenseManager.Init(LicenseManagerTypeEnum.lmtClient, filePath);

        //        if (result != 0)    
        //        {
        //            if (result == -1)   //not authorized
        //            {
        //                while (!licenseManager.AuthorizationChanged)
        //                {
        //                    licenseManager.Authorize();

        //                    if (licenseManager.AuthorizationCancelled)
        //                        throw new RWeb5LicenseException("Authorization cancelled by user");
        //                        //Environment.Exit(-1);
        //                }
        //                //authorization success
        //            }
        //            else
        //            {
        //                throw new RWeb5LicenseException("An error has occured in the licensing protection software", new Exception("Please contact your vendor"));
        //            }
        //            //string msg = "An error has occured in the licensing protection software. Please note the following error:\n" + license.ExplainErr(CrypKeyNET6.CKExplainEnum.CKAuthError, (int)result) + @"\nError Number:" + ((int)result).ToString();
        //            //string msg = "An error has occured in the licensing protection software. Please note the following error:\n" +  @"\nError Number:" + ((int)result).ToString();
        //            //throw new RWeb5SecurityException(msg);
        //        }
                
        //    }
        //    catch (Exception ex)
        //    {
        //        string errmsg = ex.Message;
        //        //throw new Exception("License initialization was failed:\n" + ex.Message, ex);
        //    }
        //}

        
        public void CheckLicense()
        {
            bool isInitialized = RWeb5LicensingFacade.Instance.InitializeCrypkey();
            if (!isInitialized)
            {
                RWeb5LicensingFacade.Instance.EndCrypkey();
                throw new RWeb5LicenseException("Licensing module initialization failed.");
            }

            //just check authorization with decrementation of license limit
            //use IsAuthorized just to license check example: in Splash screen
            bool isAuthorized = RWeb5LicensingFacade.Instance.Authorize();
            if (!isAuthorized)
            {
                RWeb5LicensingFacade.Instance.EndCrypkey();
                throw new RWeb5LicenseException("Licensing module initialization failed.");
            }


            return;


            //ARS-20120502
            //remarked, now use CheckLicense2

            //try
            //{
            //    // Instantiate license checking object
            //    CrypKeyNET6.CrypKey license = new CrypKeyNET6.CrypKey();

            //    // Initialize license
            //    string filePath = getLicensePath();
            //    CrypKeyNET6.CKInitErrorEnum result = license.InitCrypKey(filePath, MasterKey, UserKey, 0, 300); // 300 seconds

            //    // If not OK, just throw exception
            //    if (result != CrypKeyNET6.CKInitErrorEnum.CKInitOk)
            //    {
            //        string msg = "An error has occured in the licensing protection software. Please note the following error:\n" + license.ExplainErr(CrypKeyNET6.CKExplainEnum.CKAuthError, (int)result) + @"\nError Number:" + ((int)result).ToString();
            //        throw new RWeb5SecurityException(msg);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    throw new Exception("License initialization was failed:\n" + ex.Message, ex);
            //}
        }

        #endregion

        #region Utilities

        private static string getLicensePath()
        {
            // What about floating license??
            return RWeb5Setting.GetLicenseFolder() + @"\RWEB.EXE";
        }

        #endregion

        #region Crypkey Initialization in VB6 code taken from RWeb5

        /*
        Public Function InitializeCrypKey() As Boolean
        Dim sMsg As String
        Dim lStart As Long
        Dim lEnd As Long
        Dim szLicServerFixed As String * 255
        Dim nPathLen As Long

           On Error GoTo err_handler
           
           lStart = GetTickCount

           InitializeCrypKey = False
            
           'sUserKey = String(50, "0")
           'sMasterKey = String(50, "0")
           
           'Use for example only
           'sUserKey = "D050 815C D1A2 A79D B103"
           'sMasterKey = "2A5D 57C4 1B4C 135B F09E 17F7 600B 2D70 79E8 F275 C36A"
           
        '   sUserKey = String$(24, Chr$(0))
        '   sUserKey = "D4AA 92B4 37F9 95C3 A1" & String$(10, Chr$(0))
        '   sMasterKey = String$(56, Chr$(0))
        '   sMasterKey = "FA8D 57C4 024B F67B E819 155B DB7B 2855 D666 2855 A2C5" & String$(10, Chr$(0))
           
           sUserKey6 = "D4AA 92B4 37F9 95C3 A1" + Chr$(0) '& String$(10, Chr$(0))
           sMasterKey6 = "1ce74739c412bf4b385ec3f7f42223b1eeef33d3b6fb961211f6e680aa7de1c9d595d29407834d6cedbec602142b373db33dad3acc4e52e682830a74ec760590fa013cb0bd898c07bb0fe9f4ffe4e1821f6a19d470959fe5fec81a033c106dabea0ed367b45f1a1237bb3268bf84ffa071db08b0aa095cd80e21fa0a51ff0e73" + Chr$(0) ' & String$(10, Chr$(0))
            
           On Error Resume Next
           'Set CKey = CreateObject("CRYPKEYCOMLib.CrypKeySDK", "")
           'Set CKey = CreateObject("CRYPKEYCOMLib")
           'Set CKey = New CrypKeySDK  'CRYPKEYCOMLib.CrypKeySDK
           On Error GoTo 0
            
        'MsgBox "New CRYPKEYCOMLib.CrypKeySDK"
            'Set CKey = New CRYPKEYCOMLib.CrypKeySDK
        On Error Resume Next
           'Set CKey = CreateObject("CrypKey.SDK")
           'If CKey Is Nothing Then
           '   Set CKey = CreateObject("CrypKey.SDK6")
           '   bUsingCrypKey6 = True
           'End If
           Set CKey = New CRYPKEYCOMLib.CrypKeySDK
           'If CKey.CrypKeyVersion >= 60 Then
              bUsingCrypKey6 = True
           'End If
        On Error GoTo err_handler
            'Set CKeyObj = CreateObject("CRYPKEYCOMLib.CrypKeySDK", "CRYPKEYCOMLib")
            'Set CKeyObj = CreateObject("CRYPKEYCOM.CrypKeySDK", "")
            'Set CKeyObj = GetObject("", "CRYPKEYCOMLib.CrypKeySDK")
            'Set CKeyObj = CreateObject("CrypKeySDK", "CRYPKEYCOMLib")
            'Set CKeyObj = CreateObject("CrypKeySDK", "CRYPKEYCOMLib")
        'MsgBox "Finished New CRYPKEYCOMLib.CrypKeySDK"
            
            If (CKey Is Nothing) Then
                MsgBox "Authorization not installed properly." & vbCrLf & vbCrLf & "Please contact Petroleum Data Systems International Pty Ltd.", vbCritical + vbOKOnly, "Unexpected Error"
                Exit Function
            End If
            
            'rInit = CKey.InitCrypkey(App.Path & "\RWEB.EXE", _
                sMasterKey, _
                sUserKey, 0, 300)
            'rInit = CKey.InitCrypKey(App.Path & "\RWEB.EXE", _
                "FA8D 57C4 024B F67B E819 155B DB7B 2855 D666 2855 A2C5", _
                "D4AA 92B4 37F9 95C3 A1", 0, 300)
        'MsgBox "InitCrypKey" & " " & g_LicenseServer
            
           If g_LicenseServer = "" Then
              g_LicenseServer = App.Path
           End If
           
           On Error Resume Next
           nPathLen = Len(g_LicenseServer + "\RWEB.EXE") + 1
           If nPathLen < 255 Then
              szLicServerFixed = g_LicenseServer + "\RWEB.EXE" + Chr$(0)
           End If
           
        '   If Not bUsingCrypKey6 Then
        '      If nPathLen < 255 Then
        '         rInit = CKey.InitCrypKey(szLicServerFixed, sMasterKey, sUserKey, 0, 300)            '300seconds
        '      Else
        '         rInit = CKey.InitCrypKey(g_LicenseServer & "\RWEB.EXE", sMasterKey, sUserKey, 0, 300)           '300seconds
        '      End If
        '   Else
              If nPathLen < 255 Then
                 rInit = CKey.InitCrypKey(szLicServerFixed, sMasterKey6, sUserKey6, 0, 300)              '300seconds
              Else
                 rInit = CKey.InitCrypKey(g_LicenseServer & "\RWEB.EXE", sMasterKey6, sUserKey6, 0, 300)             '300seconds
              End If
        '   End If
            
            'rInit = CKey.InitCrypKey(g_LicenseServer & "\RWEB.EXE", _
                "FA8D 57C4 024B F67B E819 155B DB7B 2855 D666 2855 A2C5", _
                "D4AA 92B4 37F9 95C3 A1", 0, 300)   '300seconds
        'MsgBox "Finished InitCrypKey " & rInit
            
            
           If rInit <> CKInitOk Then
              If rInit = -1 Then ' CKInitFileNotFound Then
                 g_LicenseServer = App.Path
                 'rInit = CKey.InitCrypKey(g_LicenseServer & "\RWEB.EXE", "FA8D 57C4 024B F67B E819 155B DB7B 2855 D666 2855 A2C5", "D4AA 92B4 37F9 95C3 A1", 0, 300)   '300seconds
                 
                 nPathLen = Len(g_LicenseServer + "\RWEB.EXE") + 1
                 If nPathLen < 255 Then
                    szLicServerFixed = g_LicenseServer + "\RWEB.EXE" + Chr$(0)
                 End If
                       
        '         If Not bUsingCrypKey6 Then
        '            If nPathLen < 255 Then
        '               rInit = CKey.InitCrypKey(szLicServerFixed, sMasterKey, sUserKey, 0, 300)   '300seconds
        '            Else
        '               rInit = CKey.InitCrypKey(g_LicenseServer & "\RWEB.EXE", sMasterKey, sUserKey, 0, 300)   '300seconds
        '            End If
        '         Else
                    If nPathLen < 255 Then
                       rInit = CKey.InitCrypKey(szLicServerFixed, sMasterKey6, sUserKey6, 0, 300)    '300seconds
                    Else
                       rInit = CKey.InitCrypKey(g_LicenseServer & "\RWEB.EXE", sMasterKey6, sUserKey6, 0, 300)   '300seconds
                    End If
        '         End If
              End If
           End If
            
           If rInit <> CKInitOk Then
              'MsgBox CKey.GetLastError
              'LogError CLng(rInit), CKey.GetLastError, "RWebAuthorized"
              
              sMsg = CKey.ExplainErr(CKInitializeError, rInit) 'CKInitializeError=8
              'MsgBox "Authorization not installed properly." & vbCrLf & vbCrLf & "Please contact Petroleum Data Systems International Pty Ltd.", vbCritical + vbOKOnly, "Unexpected Error"
              MsgBox "An error has occured in the licensing protection software. Please note the following error:" & vbCrLf & vbCrLf & "Error Code: " & rInit & vbCrLf & sMsg, vbInformation
              If rInit = -209 Then
                 sMsg = sMsg & vbCr & vbCr & "Make sure the crp32001.ngn file is located in your license directory."
              End If
              If Not (objTextStream Is Nothing) Then
                 sMsg = Format$(Now(), "dd-Mmm-yyyy Hh:nn:ss") & " License Error (InitCrypKey): " & rInit & " " & CKey.ExplainErr(CKInitializeError, rInit)
                 objTextStream.WriteLine sMsg
              End If
              Exit Function
        '   Else
        '       MsgBox "CrypKey Version: " & CKey.CrypkeyVersion
           End If
            
           'If Not (objTextStream Is Nothing) Then
              If CKey.CrypKeyVersion > 0 Then
                 lEnd = GetTickCount
                 lTimeLicenseConnect = lEnd - lStart
                 'sMsg = Format$(Now(), "dd-Mmm-yyyy Hh:nn:ss") & " CrypKey Version: " & Format$(CKey.CrypKeyVersion / 10, "0.0") & ", Time: " & Format$((lEnd - lStart) / 1000, "0.0") & " secs"
                 'objTextStream.WriteLine sMsg
              End If
           'End If
            
           InitializeCrypKey = True
            
        exit_function:
           Exit Function
           
        err_handler:
           InitializeCrypKey = False
           Resume exit_function
        End Function
        */

        #endregion


 
    }
}
