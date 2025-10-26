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


Partial Class Fertilizer_Entry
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
    End Sub

    Protected Sub Delete(ByVal sender As Object, ByVal e As EventArgs)
        If (C_Edit.SelectedValue = "Select Fertilizer Name") Then
            Dim b As String = "Select Fertilizer To Delete..,"
            Dim script As String = "window.onload = function() { Sucess('" & b & "'); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "Sucess", script, True)
            Return
        Else
            ACmd.CommandText = "DELETE FROM N_Fertilizer WHERE id ='" + C_Edit.SelectedItem.Value + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            C_Message.Text = "Delete Sucessfully..."
            C_Name.Value = ""
            C_Des.Value = ""
            Response.Redirect("Fertilizer_Entry.aspx")
        End If
    End Sub

    Protected Sub Save(ByVal sender As Object, ByVal e As EventArgs)

        If (C_Name.Value = "") Then
            C_Name.Focus()
            Return
        End If
        If (C_Des.Value.ToString = "") Then
            C_Des.Focus()
            Return
        End If
        If (C_Edit.Text = "Select Fertilizer Name" Or C_Edit.Text = "") Then

            RCmd.CommandText = "Select * from N_Fertilizer where Fertilizer_Name='" + C_Name.Value.ToString + "'"
            Dim da As New SqlDataAdapter(RCmd)
            Dim dt As New DataTable()
            da.Fill(dt)
            If dt.Rows.Count < 1 Then
                ACmd.CommandText = "INSERT INTO N_Fertilizer (Fertilizer_Name , Fertilizer_Dec) VALUES ('" + C_Name.Value.ToString + "' , '" + C_Des.Value.ToString + "')"
                Srset = ACmd.ExecuteReader()
                Srset.Close()
                C_Message.Text = "Save Sucessfully..."
                C_Name.Value = ""
                C_Des.Value = ""
                Response.Redirect("Fertilizer_Entry.aspx")
            Else
                C_Name.Value = ""
                C_Des.Value = ""
                C_Message.Text = "This Fertilizer Details Are Already Exist..,"
            End If
        Else
            ACmd.CommandText = "UPDATE N_Fertilizer SET Fertilizer_Name='" + C_Name.Value.ToString + "' ,  Fertilizer_Dec='" + C_Des.Value.ToString + "'  Where id ='" + C_Edit.SelectedValue + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            C_Message.Text = "Update Sucessfully..."
            C_Name.Value = ""
            C_Des.Value = ""
            Response.Redirect("Fertilizer_Entry.aspx")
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

    Protected Sub C_Edit_TextChanged(sender As Object, e As EventArgs)
        RCmd.CommandText = "Select * from N_Fertilizer where id='" + C_Edit.SelectedValue.ToString + "'"
        Srset = RCmd.ExecuteReader()
        If Srset.Read Then
            C_Name.Value = Srset("Fertilizer_Name")
            C_Des.Value = Srset("Fertilizer_Dec")
            C_ID.Text = Srset("id")
        End If
        Srset.Close()
    End Sub

    Protected Sub qw_Click(sender As Object, e As EventArgs)
        RCmd.CommandText = "SELECT * FROM N_Fertilizer  "
        Using sdaa As New SqlDataAdapter(RCmd)
            Dim dtt As New DataTable()
            sdaa.Fill(dtt)
            C_Edit.DataSource = dtt
            C_Edit.DataBind()
            C_Edit.DataTextField = "Fertilizer_Name"
            C_Edit.DataValueField = "id"
            C_Edit.DataBind()
            C_Edit.Items.Insert(0, "Select Fertilizer Name")
        End Using
    End Sub

    Protected Sub View_Click(sender As Object, e As EventArgs)
        Response.Redirect("Admin_Crop_View.aspx?id=3")
    End Sub

End Class
