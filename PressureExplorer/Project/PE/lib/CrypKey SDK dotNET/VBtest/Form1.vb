Public Class Form1
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    Friend WithEvents Button1 As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(40, 8)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(104, 40)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Test"
        '
        'Form1
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
        Me.ClientSize = New System.Drawing.Size(192, 64)
        Me.Controls.AddRange(New System.Windows.Forms.Control() {Me.Button1})
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)

    End Sub

#End Region

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim license As New CrypKeyNET.CrypKey()
        Dim record As New CrypKeyNET.CrypKeyFloatRecord()

        ' do something that causes an error and read the error text
        Dim nError As Long
        Dim strError As String
        nError = license.CrypKeyVersion()
        strError = license.GetLastError()
        MessageBox.Show("This error is expected! GetLastErr: (" + nError.ToString() _
            + ") " + strError)

        ' Use this if program is 32 bit as V6 has different Masterkeys
        Dim MasterKey As String
        MasterKey = "f2c938d2d34678d2e9217c18d78ea6a8e466cf49520f92cdd1b6916"
        MasterKey = MasterKey & "bd460d60e7c7b4cc7cc1750bd7188f90ac132b915e82fc8fa60a1d2"
        MasterKey = MasterKey & "99da0f28ea3c66bd42db0be62149daaee4dba55c0e70ce1c13bd343"
        MasterKey = MasterKey & "f8b7573abc1e7da0695955ab2bd377f50a9be29a04cf816b30cd171"
        MasterKey = MasterKey & "e1509ad65100c999e52a35f45a215212a970"

        Dim UserKey As String
        UserKey = "D050 815C D1A2 A79D B1"

        ' initialize CrypKey properly
        nError = license.InitCrypKey("c:\com\example.exe", MasterKey, UserKey, 0, 300)
        MessageBox.Show("InitCrypKey: " + nError.ToString())

        ' get site code
        Dim strSiteCode As String
        strSiteCode = license.GetSiteCode2()
        MessageBox.Show("GetSiteCode: " + strSiteCode)

        ' try some other functions
        nError = license.CKChallenge(1, 2)
        MessageBox.Show("CKChallenge: " + nError.ToString())

        nError = license.CrypKeyVersion()
        MessageBox.Show("CrypKeyVersion: " + nError.ToString())

        nError = license.DirectTransfer("c:\")
        MessageBox.Show("DirectTransfer: " + nError.ToString())

        ' check AcquireLicense
        nError = license.AcquireLicense("c:\")
        MessageBox.Show("AcquireLicense: " + nError.ToString())

        ' check FloatingLicenseSnapshot
        Dim nEntries As Long
        nError = license.FloatingLicenseTakeSnapshot2()
        MessageBox.Show("FloatingLicenseTakeSnapshot2: " + nError.ToString())

        record.put_strComputerName("Test")
        nError = license.FloatingLicenseGetRecord(0, record)
        MessageBox.Show("FloatingLicenseGetRecord: (" + nError.ToString() _
            + ") (" + license.GetLastError() + ") (" + record.get_strComputerName() _
            + ")")
    End Sub
End Class
