Option Strict Off
Option Explicit On

Public Class DataSync


    Public Event OnProgress(ByRef message As String, ByRef cancel As Boolean)
    Public Event OnError(ByRef message As String, ByRef cancel As Boolean)
    Public Event OnCompleted(ByRef message As String)

    Private bSynchronizing As Boolean

    Dim objServer As SQLDMO.SQLServer
    Dim sServer As String
    Dim sSubscriberDB As String
    Dim sMergeJobID As String

    Dim bCancelPressed As Boolean

    'Private _serverName As String
    'Private _subscriberDb As String
    'Private _userName As String
    'Private _password As String

    Public Sub New(ByVal serverName As String, ByVal subscriberDb As String, ByVal userName As String, ByVal password As String)

        init(serverName, subscriberDb, userName, password)

    End Sub

    Public Sub New(ByVal subscriberDb As String, ByVal connectionString As String)
        Dim serverName As Object
        Dim userName As Object
        Dim password As Object

        Dim csb As SqlClient.SqlConnectionStringBuilder = New SqlClient.SqlConnectionStringBuilder(connectionString)
        csb.TryGetValue("Server", serverName)
        csb.TryGetValue("User Id", userName)
        csb.TryGetValue("Password", password)

        init(serverName.ToString(), subscriberDb, userName.ToString(), password.ToString())

    End Sub



    Private Sub init(ByRef serverName As String, ByRef subscriberDb As String, ByRef userName As String, ByRef password As String)

        objServer = CreateObject("SQLDMO.SQLServer")
        sServer = serverName 'cnRweb.Properties("Data Source")
        sSubscriberDB = subscriberDb 'cnRweb.Properties("Initial Catalog")

        objServer.Connect(sServer, userName, password)

        sMergeJobID = objServer.Replication.ReplicationDatabases.Item(sSubscriberDB).MergePullSubscriptions.Item(1).MergeJobID

    End Sub

    Public Sub Start()
        Dim bMustExit As Boolean
        Dim objJob As SQLDMO.Job
        Dim objQryResult As SQLDMO.QueryResults
        Dim sErr As String = ""
        Dim sInitialMessage As String = ""
        Dim sMsg As String = ""
        Dim isCancel As Boolean

        bMustExit = False

        '    OKButton.Enabled = False

        '    Screen.MousePointer = vbHourglass

        '    CancelButton.MousePointer = vbDefault

        bSynchronizing = True

        On Error GoTo err_handler


        If objServer.JobServer.Status <> SQLDMO.SQLDMO_SVCSTATUS_TYPE.SQLDMOSvc_Running Then 'SQLDMOSvc_Running=1
            If objServer.JobServer.Status <> SQLDMO.SQLDMO_SVCSTATUS_TYPE.SQLDMOSvc_Starting Then 'SQLDMOSvc_Starting=4
                sMsg = "The SQLServerAgent is not currently running." & vbCrLf & vbCrLf & "Do you want to try and start it?"

                RaiseEvent OnError(sMsg, isCancel)

                'If MsgBox("The SQLServerAgent is not currently running." & vbCrLf & vbCrLf & "Do you want to try and start it?", vbQuestion + vbYesNo) = vbYes Then
                If Not isCancel Then
                    objServer.JobServer.Start()
                    bMustExit = True
                    GoTo exit_sub
                Else
                    bMustExit = True
                    GoTo exit_sub
                End If
            Else
                sMsg = "The SQLServerAgent is currently starting."
                'MsgBox "The SQLServerAgent is currently starting."
                bMustExit = True
                GoTo exit_sub
            End If
        End If

        isCancel = False

        '    lblInformation.Visible = False
        '
        '    Animation1.Visible = True
        '    lblProcess.Caption = "Synchronizing Database"
        '    lblProcess.Visible = True
        '    ProgressBar1.Visible = False 'True

        System.Windows.Forms.Application.DoEvents()

        On Error Resume Next
        '    Animation1.open App.Path & "\FileCopy.AVI"
        '    Animation1.Play
        On Error GoTo err_handler

        objJob = objServer.JobServer.GetJobByID(sMergeJobID)
        objJob.Refresh()

        'Set objQryResult = objJob.EnumHistory
        'On Error Resume Next
        If objJob.EnumHistory.Rows > 0 Then
            sInitialMessage = objJob.EnumHistory.GetColumnString(1, 8)
        End If
        'lblProcess.Caption = "Synchronizing Database"
        'lblProcess.Refresh
        RaiseEvent OnProgress("Synchronizing Database", isCancel)

        'SQLDMOJobExecution_Idle=4
        'SQLDMOJobExecution_Executing=1


        If objJob.CurrentRunStatus <> SQLDMO.SQLDMO_JOBEXECUTION_STATUS.SQLDMOJobExecution_Executing Then 'SQLDMOJobExecution_Executing=1
            objJob.Invoke()
            objJob.Refresh()
            System.Windows.Forms.Application.DoEvents()
        End If

        'make sure is running
        If objJob.CurrentRunStatus <> SQLDMO.SQLDMO_JOBEXECUTION_STATUS.SQLDMOJobExecution_Executing Then
            Do While objJob.CurrentRunStatus <> SQLDMO.SQLDMO_JOBEXECUTION_STATUS.SQLDMOJobExecution_Executing
                '            lblInformation.Caption = objJob.CurrentRunStatus
                objJob.Refresh()
                System.Windows.Forms.Application.DoEvents()
                'bMustExit = True
                'GoTo exit_sub
            Loop
        End If

        Do While objJob.CurrentRunStatus = SQLDMO.SQLDMO_JOBEXECUTION_STATUS.SQLDMOJobExecution_Executing
            objQryResult = objJob.EnumHistory
            If objQryResult.Rows > 0 And objQryResult.Columns > 8 Then
                sMsg = objQryResult.GetColumnString(1, 8)
                If sMsg <> sInitialMessage Then 'Get past last history
                    '                    lblProcess.Caption = sMsg
                    '                    lblProcess.Refresh
                    RaiseEvent OnProgress(sMsg, isCancel)
                    System.Windows.Forms.Application.DoEvents()
                End If
            End If

            System.Windows.Forms.Application.DoEvents()

            RaiseEvent OnProgress(sMsg, isCancel)

            'If bCancelPressed Then
            If isCancel Then
                objJob.Stop()
            End If

            objJob.Refresh()

            'Set objQryResult = objJob.EnumHistory
        Loop
        '  End If
        'End If

        On Error Resume Next
        '    Animation1.Stop
        On Error GoTo err_handler

        objJob.Refresh()
        objQryResult = objJob.EnumHistory
        If objQryResult.Rows > 0 And objQryResult.Columns > 8 Then
            sMsg = objQryResult.GetColumnString(1, 8)
            If sMsg <> sInitialMessage Then 'Get past last history
                '           lblProcess.Caption = sMsg
                '           lblProcess.Refresh
                RaiseEvent OnProgress(sMsg, isCancel)
                System.Windows.Forms.Application.DoEvents()
            End If
        End If

        System.Windows.Forms.Application.DoEvents()

        If objJob.LastRunOutcome <> SQLDMO.SQLDMO_JOBOUTCOME_TYPE.SQLDMOJobOutcome_Succeeded Then
            Select Case objJob.LastRunOutcome
                Case SQLDMO.SQLDMO_JOBOUTCOME_TYPE.SQLDMOJobOutcome_Cancelled : sErr = "[Cancelled]"
                Case SQLDMO.SQLDMO_JOBOUTCOME_TYPE.SQLDMOJobOutcome_Failed : sErr = "[Failed]"
                Case SQLDMO.SQLDMO_JOBOUTCOME_TYPE.SQLDMOJobOutcome_InProgress : sErr = "[InProgress]"
                Case SQLDMO.SQLDMO_JOBOUTCOME_TYPE.SQLDMOJobOutcome_Unknown : sErr = "[Unknown]"
            End Select

            sMsg = "Database synchronization outcome: " & sErr
            'MsgBox "Database synchronization outcome: " & sErr, vbInformation
            RaiseEvent OnCompleted(sMsg)
        Else
            sMsg = "Database has been synchronized."
            'MsgBox "Database has been synchronized.", vbInformation
            RaiseEvent OnCompleted(sMsg)
        End If

        'bMustExit = True
        'lblInformation.Caption = objJob.CurrentRunStep
        'GoTo exit_sub


        bSynchronizing = False
        Call cancel() 'CancelButton_Click

exit_sub:
        If bMustExit = True Then

            '        lblInformation.Visible = True
            '
            '        Animation1.Visible = False
            '        'lblProcess.Caption = "Synchronizing Database"
            ''        lblProcess.Visible = False
            '        ProgressBar1.Visible = False
            '
            bSynchronizing = False
            '        OKButton.Enabled = True
            'UPGRADE_WARNING: Screen property Screen.MousePointer has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
            'System.Windows.Forms.Cursor.Current = System.Windows.Forms.Cursors.Default
        End If

        Exit Sub

err_handler:
        bMustExit = True
        Resume exit_sub


    End Sub

    Private Sub cancel()
        On Error GoTo err_handler

        bCancelPressed = True

        If bSynchronizing = True Then
            '        Animation1.Stop
        End If

exit_sub:
        If Not bSynchronizing = True Then
            '        Screen.MousePointer = vbDefault
            bSynchronizing = False
            '        Unload Me
        End If

        Exit Sub

err_handler:
        bSynchronizing = False
        Resume exit_sub
    End Sub
End Class