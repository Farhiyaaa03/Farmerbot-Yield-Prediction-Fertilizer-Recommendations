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


Partial Class Crop_Data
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

    Public a, idd, LoanCropPrice, LA_U_Name, crop_name As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitSQL()
    End Sub


    Protected Sub Delete(ByVal sender As Object, ByVal e As EventArgs)
        If (C_Edit.SelectedValue = "Select Soil Name") Then
            Dim b As String = "Select Soil To Delete..,"
            Dim script As String = "window.onload = function() { Sucess('" & b & "'); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "Sucess", script, True)
            Return
        Else

            ACmd.CommandText = "DELETE FROM N_Crop_Per_Details WHERE id ='" + C_Edit.SelectedItem.Value + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            C_Message.Text = "Delete Sucessfully..."
            Response.Redirect("Crop_Data.aspx")
        End If
    End Sub


    Protected Sub Save(ByVal sender As Object, ByVal e As EventArgs)

        If (C_Edit.Text = "" Or C_Edit.Text = "Select Data ID") Then





            ACmd.CommandText = "INSERT INTO N_Crop_Per_Details ( Crop_id , N , P ,  K , temperature , humidity , ph , rainfall) VALUES ('" + C_Name.SelectedValue.ToString + "' , '" + C_N.Value.ToString + "' , '" + C_P.Value.ToString + "', '" + C_K.Value.ToString + "', '" + c_t.Value.ToString + "', '" + C_H.Value.ToString + "', '" + C_PH.Value.ToString + "', '" + C_CR.Value.ToString + "')"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            C_Message.Text = "Save Sucessfully..."
            C_N.Value = ""
            C_P.Value = ""
            C_K.Value = ""
            c_t.Value = ""
            C_H.Value = ""
            C_PH.Value = ""
            C_CR.Value = ""
            Response.Redirect("Crop_Data.aspx")

        Else
            ACmd.CommandText = "UPDATE N_Crop_Per_Details SET Crop_id='" + C_Name.SelectedValue.ToString + "' ,  N='" + C_N.Value.ToString + "' , P='" + C_P.Value.ToString + "' ,  K='" + C_K.Value.ToString + "' ,  temperature='" + c_t.Value.ToString + "' ,  humidity='" + C_H.Value.ToString + "' ,  ph='" + C_PH.Value.ToString + "' ,  rainfall='" + C_CR.Value.ToString + "' Where id ='" + C_Edit.SelectedValue + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            C_Message.Text = "Update Sucessfully..."
            C_N.Value = ""
            C_P.Value = ""
            C_K.Value = ""
            c_t.Value = ""
            C_H.Value = ""
            C_PH.Value = ""
            C_CR.Value = ""
            Response.Redirect("Crop_Data.aspx")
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
        RCmd.CommandText = "Select * from N_Crop_Per_Details where id='" + C_Edit.SelectedValue.ToString + "'"
        Srset = RCmd.ExecuteReader()
        If Srset.Read Then
            C_Na.Text = Srset("Crop_id")
            C_ID.Text = Srset("id")
            C_N.Value = Srset("N")
            C_P.Value = Srset("P")
            C_K.Value = Srset("K")
            c_t.Value = Srset("temperature")
            C_H.Value = Srset("humidity")
            C_PH.Value = Srset("ph")
            C_CR.Value = Srset("rainfall")
        End If
        Srset.Close()

        RCmd.CommandText = "Select * from N_CropDetails where id='" + C_Na.Text + "'"
        Using sdaa As New SqlDataAdapter(RCmd)
            Dim dtt As New DataTable()
            sdaa.Fill(dtt)
            C_Name.DataSource = dtt
            C_Name.DataBind()
            C_Name.DataTextField = "Crop_Name"
            C_Name.DataValueField = "id"
            C_Name.DataBind()
        End Using






    End Sub

    Protected Sub qw_Click(sender As Object, e As EventArgs)
        RCmd.CommandText = "SELECT * FROM N_Crop_Per_Details  "
        Using sdaa As New SqlDataAdapter(RCmd)
            Dim dtt As New DataTable()
            sdaa.Fill(dtt)
            C_Edit.DataSource = dtt
            C_Edit.DataBind()
            C_Edit.DataTextField = "id"
            C_Edit.DataValueField = "id"
            C_Edit.DataBind()
            C_Edit.Items.Insert(0, "Select Data ID")
        End Using
    End Sub

    Protected Sub C_NAME_GET_Click(sender As Object, e As EventArgs)
        RCmd.CommandText = "SELECT * FROM N_CropDetails  "
        Using sdaa As New SqlDataAdapter(RCmd)
            Dim dtt As New DataTable()
            sdaa.Fill(dtt)
            C_Name.DataSource = dtt
            C_Name.DataBind()
            C_Name.DataTextField = "Crop_Name"
            C_Name.DataValueField = "id"
            C_Name.DataBind()
            C_Name.Items.Insert(0, "Select Crop Name")
        End Using
    End Sub

    Protected Sub View_Click(sender As Object, e As EventArgs)
        Response.Redirect("Admin_Crop_View.aspx?id=4")
    End Sub

End Class


