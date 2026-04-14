Imports System.Data.SqlClient

Public Class frmAddress
    Private Shared db As New PrjDataBase
    Private pvtUser As User

    Public Property User() As User
        Get
            Return Me.pvtUser
        End Get
        Set(ByVal user As User)
            Me.pvtUser = user
        End Set
    End Property

    Private Sub frmAddress_dmn_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim dtTable As New DataTable

        dtTable = getCountryList()
        comCountry.DataSource = dtTable.DefaultView
        comCountry.DisplayMember = "Country"

        comCountry.SelectedIndex = -1
    End Sub

    Private Function getDistrictList(Optional ByRef CountryName As String = "") As DataTable
        Dim cmd As New SqlCommand
        Dim dtTable As New DataTable

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            If CountryName = "" Then
                cmd.CommandText = "Select distinct DistrictName from dmn_District order by DistrictName"
            Else
                cmd.CommandText = "Select distinct DistrictName from dmn_District where CountryCode = '" & getCountryCode(CountryName) & "' order by DistrictName"
            End If
            dtTable.Load(cmd.ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
        Finally
            db.Close()
        End Try
        Return dtTable
    End Function

    Private Function getCountryList() As DataTable
        Dim cmd As New SqlCommand
        Dim dtTable As New DataTable

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select Country from dmn_CountryCurrency order by Country"
            dtTable.Load(cmd.ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
        Finally
            db.Close()
        End Try
        Return dtTable
    End Function

    Private Function getCountryCode(ByRef CountryName As String) As String
        Dim CountryCode As String = ""
        Dim cmd As New SqlCommand
        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select CountryCode from dmn_CountryCurrency where " & _
                                "Country='" & Replace(comCountry.Text, "'", "") & "' "
            CountryCode = cmd.ExecuteScalar.ToString
        Catch ex As Exception
            CountryCode = ""
        End Try
        Return CountryCode
    End Function

    Private Function getPoliceStationList() As DataTable
        Dim cmd As New SqlCommand
        Dim dtTable As New DataTable

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = "Select distinct Thana from dmn_District where DistrictName='" & comDistrict.Text & "' order by Thana"
            dtTable.Load(cmd.ExecuteReader)
        Catch ex As Exception
            dtTable = Nothing
        Finally
            db.Close()
        End Try
        Return dtTable
    End Function

    Private Sub comPrmDist_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles comDistrict.SelectedIndexChanged
        Dim dtTable As New DataTable
        comThana.Items.Clear()
        dtTable = getPoliceStationList()
        comThana.DataSource = dtTable.DefaultView
        comThana.DisplayMember = "Thana"
        comThana.SelectedIndex = -1
    End Sub

    Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
        Close()
    End Sub

    Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSave.Click

        If comCountry.Text = "" Then
            MsgBox("Select a country name from the list", MsgBoxStyle.Information, "Info")
            comCountry.Focus()
        ElseIf comDistrict.Text = "" Then
            MsgBox("Enter district of city name", MsgBoxStyle.Information, "Info")
            comDistrict.Focus()
        ElseIf comCountry.Text = "Bangladesh" And comThana.Text = "" Then
            MsgBox("Enter thana or upzilla name", MsgBoxStyle.Information, "Info")
            comThana.Focus()
        ElseIf comCountry.Text = "Bangladesh" And txtPostOffice.Text = "" Then
            MsgBox("Enter appropriate post office name", MsgBoxStyle.Information, "Info")
            txtPostOffice.Focus()
        ElseIf txtPostCode.Text = "" Then
            MsgBox("Enter post code ", MsgBoxStyle.Information, "Info")
            txtPostCode.Focus()
        Else
            If ExistingDataCheck() Then
                MsgBox("Record found in database.", MsgBoxStyle.Critical, "Error")
            Else
                If SaveRecord(comCountry.Text.Trim, comDistrict.Text.Trim, comThana.Text.Trim, txtPostOffice.Text.Trim, txtPostCode.Text.Trim) Then
                    MsgBox("Data saved successfully", MsgBoxStyle.Information, "Info")
                Else
                    MsgBox("Data could not be saved due to some internal error. Please contact with vendor.", MsgBoxStyle.Critical, "Error!")
                End If
                comCountry.SelectedIndex = -1
                comDistrict.SelectedIndex = -1
                comThana.SelectedIndex = -1
                comThana.Text = ""
                comDistrict.Text = ""
                txtPostOffice.Text = ""
                txtPostCode.Text = ""
            End If
        End If
    End Sub

    Private Function ExistingDataCheck() As Boolean
        Dim excResult As Boolean = False
        Dim cmdText As String = ""
        Dim cmd As New SqlCommand

        If comCountry.Text = "Bangladesh" Then
            cmdText = "Select * from dmn_District where " _
                        & "CountryCode='" & getCountryCode(comCountry.Text.Trim) & "' and " _
                        & "DistrictName='" & comDistrict.Text & "' and " _
                        & "Thana='" & comThana.Text & "' and " _
                        & "PostOffice='" & txtPostOffice.Text & "'"
        Else
            cmdText = "Select * from dmn_District where " _
                        & "CountryCode='" & getCountryCode(comCountry.Text.Trim) & "' and " _
                        & "DistrictName='" & comDistrict.Text & "' and " _
                        & "Thana='N/A' and " _
                        & "PostOffice='" & txtPostCode.Text & "'"
        End If

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = cmdText
            If cmd.ExecuteNonQuery > 0 Then
                excResult = True
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            db.Close()
        End Try

        Return excResult
    End Function
    Private Function SaveRecord(ByVal CountryName As String, ByVal District As String, ByVal PoliceStation As String, _
                                ByVal PostOffice As String, ByVal PostCode As String) As Boolean

        Dim excResult As Boolean = False
        Dim cmdText As String = ""
        Dim cmd As New SqlCommand

        If comCountry.Text.Trim = "Bangladesh" Then
            cmdText = "INSERT INTO dmn_District(DistrictName, Thana, PostOffice, PostCode, CountryCode)" _
                                & " values ('" & District & "', '" & PoliceStation & "', " _
                                & "'" & PostOffice & "','" & PostCode & "','" & getCountryCode(CountryName) & "' )"
        Else
            cmdText = "INSERT INTO dmn_District(DistrictName, Thana, PostOffice, PostCode, CountryCode)" _
                                & " values ('" & District & "', 'N/A', " _
                                & "'" & PostCode & "','','" & getCountryCode(CountryName) & "' )"
        End If

        Try
            db.Connect()
            cmd.Connection = db.MyConnection
            cmd.CommandText = cmdText
            If cmd.ExecuteNonQuery > 0 Then
                excResult = True
            End If
        Catch ex As Exception
        Finally
            db.Close()
        End Try
        Return excResult
    End Function
    Private Sub comCountry_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles comCountry.SelectedIndexChanged
        Dim dtTable As New DataTable

        comDistrict.Items.Clear()
        dtTable = getDistrictList(comCountry.Text.Trim)
        If dtTable IsNot Nothing Then
            For i As Integer = 0 To dtTable.Rows.Count - 1
                comDistrict.Items.Add(dtTable.Rows(i).Item(0).ToString)
            Next
        End If
        comDistrict.SelectedIndex = -1
    End Sub
End Class