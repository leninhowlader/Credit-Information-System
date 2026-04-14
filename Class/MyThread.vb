Public Class MyThread
    Public Shared Sub CheckUpdate()
        Try
            Dim wrapper As New Encryption(My.Application.StringType)
            Dim FRead As System.IO.StreamReader = IO.File.OpenText(My.Application.Info.DirectoryPath + "\download.enc")
            Dim downloadLocation As String = wrapper.DecryptData(FRead.ReadLine()) & "/Loan Management"

            Dim strDirectory As String = My.Application.Info.DirectoryPath & "\Update\Loan Management"
            If Not My.Computer.FileSystem.DirectoryExists(strDirectory) Then
                My.Computer.FileSystem.CreateDirectory(strDirectory)
            Else
                For Each foundFile As String In My.Computer.FileSystem.GetFiles(strDirectory, FileIO.SearchOption.SearchAllSubDirectories, "*.*")
                    My.Computer.FileSystem.DeleteFile(foundFile, FileIO.UIOption.OnlyErrorDialogs, FileIO.RecycleOption.DeletePermanently)
                Next
            End If

            Dim userName As String = wrapper.DecryptData(FRead.ReadLine())
            Dim password As String = wrapper.DecryptData(FRead.ReadLine())
            FRead.Close()

            My.Computer.Network.DownloadFile(downloadLocation & "\version.info", My.Application.Info.DirectoryPath & "\version.info", userName, password, False, 100000, True)
            FRead = IO.File.OpenText(My.Application.Info.DirectoryPath & "\version.info")
            Dim major As Integer = 0, minor As Integer = 0, build As Integer = 0, revision As Integer = 0
            Dim relDate As Date = "01/01/2012"
            FRead.ReadLine()
            FRead.ReadLine()
            major = CInt(FRead.ReadLine())
            minor = CInt(FRead.ReadLine())
            build = CInt(FRead.ReadLine())
            revision = CInt(FRead.ReadLine())
            FRead.ReadLine()
            relDate = FRead.ReadLine()
            FRead.Close()

            Dim updateRequired As Boolean = False

            If major > Version.Major Then
                updateRequired = True
            ElseIf major = Version.Major Then
                If minor > Version.Minor Then
                    updateRequired = True
                ElseIf minor = Version.Minor Then
                    If build > Version.Build Then
                        updateRequired = True
                    ElseIf build = Version.Build Then
                        If revision > Version.Revision Then
                            updateRequired = True
                        End If
                    End If
                End If
            End If

            If updateRequired Then
                If MsgBox("Update found. Do you want to install new updates?", MsgBoxStyle.YesNo, "Update") = MsgBoxResult.Yes Then
                    Dim fileReader As System.IO.StreamWriter = New System.IO.StreamWriter(My.Application.Info.DirectoryPath & "\Update\Loan Management\apppath.info")
                    fileReader.WriteLine(My.Application.Info.DirectoryPath)
                    fileReader.Close()

                    My.Computer.Network.DownloadFile(downloadLocation & "\updater.exe", My.Application.Info.DirectoryPath & "\Update\Loan Management\updater.exe", userName, password, False, 100000, True)
                    My.Computer.Network.DownloadFile(downloadLocation & "\files.info", My.Application.Info.DirectoryPath & "\Update\Loan Management\files.info", userName, password, False, 100000, True)
                    My.Computer.FileSystem.DeleteFile(My.Application.Info.DirectoryPath & "\version.info")

                    Dim TaskCID As Long = Shell(My.Application.Info.DirectoryPath & "\Update\Loan Management\updater.exe", vbNormalFocus)
                    frmHome.Close()
                End If
            Else
                MsgBox("No update found. Thank you.", MsgBoxStyle.Information, "Update")
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Information, "Update Failed")
        End Try
    End Sub
End Class
