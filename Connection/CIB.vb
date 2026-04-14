Imports System.Data.SqlClient

Public Class CIB
    Public Sub test()
        Dim FileNoLst As String() = {}
        Dim con As New SqlConnection
        CONACCDB(con)

        con.Open()
        If con.State = ConnectionState.Open Then

            'MsgBox("Success")

        End If
        con.Close()
    End Sub

    Public Function SearchCloseLoans() As String()
        Dim FileNoLst As String() = {}
        Dim con As New SqlConnection
        CONACCDB(con)

        con.Open()




        con.Close()

        Return FileNoLst
    End Function

    Private Sub CONACCDB(ByRef con As SqlConnection)
        'Dim con As New SqlConnection
        'Dim cmd As New SqlCommand

        Dim FRead As System.IO.StreamReader

        FRead = IO.File.OpenText(My.Application.Info.DirectoryPath + "\accdb.zkm")

        Dim DBInfo As String() = {"", "", "", ""}
        Static EncryptPass As String = "probesh chabi"
        Dim wrapper As New Encryption(EncryptPass)

        ' DecryptData throws if the wrong password is used.
        Dim i As Integer = 0
        While FRead.Peek <> -1
            Dim plainText As String = ""
            plainText = wrapper.DecryptData(FRead.ReadLine())
            DBInfo(i) = plainText
            i = i + 1
        End While

        con.ConnectionString = "Data Source=" + DBInfo(0) + ";Initial Catalog=" + DBInfo(1) _
                            + ";User ID=" + DBInfo(2) + ";password=" + DBInfo(3) + ";"
    End Sub
End Class
