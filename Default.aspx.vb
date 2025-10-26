Imports System.IO
Imports System.Configuration
Imports System.Web.UI.WebControls.ListView
Imports System.Web.UI.HtmlControls.HtmlImage
Imports System.Net.Dns
Imports System.Net
Imports System.Web.UI.HtmlControls.HtmlInputText
Imports System.Text
Imports System.Net.Mail
Imports System.Net.Configuration
Imports System.Net.Mail.SmtpException
Imports System.Web
Imports System.Data
Imports System.Data.Sql
Imports System.Data.SqlClient
Imports System.Collections
Imports System.Collections.ArrayList



Partial Class _Default
    Inherits System.Web.UI.Page

    Public Ftcon As New SqlConnection()
    Public Rrset As SqlDataReader
    Public Srset As SqlDataReader
    Public Trset, Drset, Arset, Brset, IDrset, TXrset, GTrset As SqlDataReader
    Public DAdapter As SqlDataAdapter
    Public DataSet, DataSet1 As New DataSet
    Public DataRow As DataRow
    Public RCmd, DCmd, ACmd, BCmd, CCmd, ECmd, GCmd, GTCmd, ImgCmd As SqlCommand
    Public Sql, ssql, Pql, mCurUserID, mCurUserName, mCurDisplayUserName, UserCancel As String
    Public Admincancel, mCurUserProgramIds, mCurUserRegulationIds, mCurUserGroupIDs, mCurUserGraduationTypeIds As String
    Public afld(), vfld() As String
    Public DBname As String
    Public constr As String

    Public a, idd, LoanCropPrice, LA_U_Name As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitSQL()

        a = Session("Status")

        If (a = "A") Then
            Response.Redirect("Admin_Panel.aspx")
        Else
        End If

        Session("Chat") = "0"
        Session("Chat_Fertilizer") = "0"

    End Sub


    Protected Sub login(ByVal sender As Object, ByVal e As EventArgs)
        If (mail.Value.Trim = "") Then
            mail.Focus()
            Return
        End If

        If (pass.Value.ToString = "0") Then
            pass.Focus()
            Return
        End If



        If (mail.Value.ToString = "admin") Then

            If (pass.Value.ToString = "1234") Then
                Session("Status") = "A"
                Response.Redirect("Admin_Panel.aspx")
            Else
                Dim b As String = "Login Pass Wrong..,"
                Dim script As String = "window.onload = function() { Sucess('" & b & "'); };"
                ClientScript.RegisterStartupScript(Me.GetType(), "Sucess", script, True)
                Return
            End If
        Else
            Dim b As String = "Login Mail Wrong..,"
            Dim script As String = "window.onload = function() { Sucess('" & b & "'); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "Sucess", script, True)
            Return
        End If

    End Sub



    Public Sub InitSQL()
        Dim dbusr, dbpwd, Dbs As String

        DBname = "Crop_Recommended"
        dbusr = "sa"
        dbpwd = "admin"
        Dbs = "FAYIZFAHEE13"


        constr = "Persist Security Info=TRUE;MultipleActiveResultSets=true;User ID=" & dbusr & ";password=" & dbpwd & ";"
        constr = constr & "Initial Catalog=" & DBname & ";Data Source=" & Dbs
        If Ftcon.State = ConnectionState.Open Then Ftcon.Close()
        Ftcon = New SqlConnection(constr)
        Ftcon.Open()

        RCmd = New SqlCommand
        RCmd.Connection = Ftcon
        ACmd = New SqlCommand
        ACmd.Connection = Ftcon
    End Sub



End Class
