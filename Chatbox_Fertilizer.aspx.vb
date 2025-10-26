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


Partial Class Chatbox_Fertilizer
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

    Public a, c, c_id, idd, LoanCropPrice, LA_U_Name As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitSQL()

        c = Session("Chat_Fertilizer")

        If (c = "0") Then
            Que.InnerText = "Do U Want Fertilizer Recommented? type: YES or NO"
        End If
        msg.InnerText = "Click Chatbox to" + Que.InnerText.ToString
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

    Protected Sub send_Click(sender As Object, e As EventArgs)

        c = Session("Chat_Fertilizer")

        If (tx_msg.Value = "YES" Or tx_msg.Value = "yes" And tx_msg.Value = "Yes" And c = "0") Then
            Que.InnerText = "Say Your Name Please..!"

            ACmd.CommandText = "INSERT INTO N_Enquiry (Enquiry) VALUES ('F')"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            tx_msg.Value = ""

            RCmd.CommandText = "Select  id  from N_Enquiry ORDER BY id DESC "
            Srset = RCmd.ExecuteReader()
            If Srset.Read Then
                Session("Chat_Fertilizer_ID") = Srset("id")
            End If
            Srset.Close()

            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)

            Session("Chat_Fertilizer") = "1"
            tx_msg.Focus()

            Return
        ElseIf (tx_msg.Value = "NO" Or tx_msg.Value = "no" Or tx_msg.Value = "nO" Or tx_msg.Value = "No" Or tx_msg.Value <> "" And c = "0") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If


        'name
        If (tx_msg.Value = "" And c = "1") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "1") Then
            c_id = Session("Chat_Fertilizer_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Your Name Please..!"
                Return
            End If
            Que.InnerText = "Minimum Temparature Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET Name='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat_Fertilizer") = "2"
            tx_msg.Focus()
            tx_msg.Value = ""

            Return
        End If

        'n value

        If (tx_msg.Value = "" And c = "2") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "2") Then

            c_id = Session("Chat_Fertilizer_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Minimum Temperature Value ?"
                Return
            End If
            Que.InnerText = "Minimum Humidity Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET temperature='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat_Fertilizer") = "3"
            tx_msg.Focus()
            tx_msg.Value = ""
            Return
        End If



        'p value

        If (tx_msg.Value = "" And c = "3") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "3") Then

            c_id = Session("Chat_Fertilizer_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Minimum Humidity Value ?"
                Return
            End If
            Que.InnerText = "Minimum Moisture Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET humidity='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat_Fertilizer") = "4"
            tx_msg.Focus()
            tx_msg.Value = ""
            Return
        End If

        'p value

        If (tx_msg.Value = "" And c = "4") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "4") Then

            c_id = Session("Chat_Fertilizer_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Minimum Moisture Value ?"
                Return
            End If
            Que.InnerText = "Minimum Nitrogen Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET Moisture='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat_Fertilizer") = "5"
            tx_msg.Focus()
            tx_msg.Value = ""
            Return
        End If


        'p value

        If (tx_msg.Value = "" And c = "5") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "5") Then

            c_id = Session("Chat_Fertilizer_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Minimum Nitrogen Value ?"
                Return
            End If
            Que.InnerText = "Minimum Potassium Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET Nitrogen='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat_Fertilizer") = "6"
            tx_msg.Focus()
            tx_msg.Value = ""
            Return
        End If


        'p value

        If (tx_msg.Value = "" And c = "6") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "6") Then

            c_id = Session("Chat_Fertilizer_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Minimum Potassium Value ?"
                Return
            End If
            Que.InnerText = "Minimum Phosphorous Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET Potassium='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat_Fertilizer") = "7"
            tx_msg.Focus()
            tx_msg.Value = ""
            Return
        End If


        'p value

        If (tx_msg.Value = "" And c = "7") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "7") Then

            c_id = Session("Chat_Fertilizer_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Minimum Phosphorous Value ?"
                Return
            End If
            Que.InnerText = "Your Location  ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET Phosphorous='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat_Fertilizer") = "8"
            tx_msg.Focus()
            tx_msg.Value = ""
            Return
        End If

        'n value

        If (tx_msg.Value = "" And c = "8") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "8") Then

            c_id = Session("Chat_Fertilizer_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Maximum Temperature Value ?"
                Return
            End If
            Que.InnerText = "Maximum Humidity Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET temperature1='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat_Fertilizer") = "9"
            tx_msg.Focus()
            tx_msg.Value = ""
            Return
        End If



        'p value

        If (tx_msg.Value = "" And c = "9") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "9") Then

            c_id = Session("Chat_Fertilizer_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Maximum Humidity Value ?"
                Return
            End If
            Que.InnerText = "Maximum Moisture Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET humidity1='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat_Fertilizer") = "10"
            tx_msg.Focus()
            tx_msg.Value = ""
            Return
        End If

        'p value

        If (tx_msg.Value = "" And c = "10") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "10") Then

            c_id = Session("Chat_Fertilizer_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Maximum Moisture Value ?"
                Return
            End If
            Que.InnerText = "Maximum Nitrogen Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET Moisture1='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat_Fertilizer") = "11"
            tx_msg.Focus()
            tx_msg.Value = ""
            Return
        End If


        'p value

        If (tx_msg.Value = "" And c = "11") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "11") Then

            c_id = Session("Chat_Fertilizer_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Maximum Nitrogen Value ?"
                Return
            End If
            Que.InnerText = "Maximum Potassium Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET Nitrogen1='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat_Fertilizer") = "12"
            tx_msg.Focus()
            tx_msg.Value = ""


            Return
        End If


        'p value

        If (tx_msg.Value = "" And c = "12") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "12") Then

            c_id = Session("Chat_Fertilizer_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Maximum Potassium Value ?"
                Return
            End If
            Que.InnerText = "Maximum Phosphorous Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET Potassium1='" + tx_msg.Value.ToString + "'    Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat_Fertilizer") = "13"
            tx_msg.Focus()
            tx_msg.Value = ""

            RCmd.CommandText = "SELECT * FROM N_CropDetails"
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

            RCmd.CommandText = "SELECT * FROM N_Soil_Type"
            Using sdaa As New SqlDataAdapter(RCmd)
                Dim dtt As New DataTable()
                sdaa.Fill(dtt)
                DDST.DataSource = dtt
                DDST.DataBind()
                DDST.DataTextField = "Soil_Name"
                DDST.DataValueField = "id"
                DDST.DataBind()
                DDST.Items.Insert(0, "Select Soil Name")
            End Using

            combo.Visible = True

            Return
        End If


        'p value

        If (tx_msg.Value = "" And c = "13") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "13") Then

            c_id = Session("Chat_Fertilizer_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Maximum Phosphorous Value ?"
                Return
            End If
            Que.InnerText = "Your Location  ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET Phosphorous1='" + tx_msg.Value.ToString + "' , Crop_ID = '" + C_Name.SelectedValue + "' , Seed_ID = '" + DDST.SelectedValue + "'  Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            tx_msg.Value = ""
            send.Text = "Submit"
            Session("Chat_Fertilizer") = "0"
            combo.Visible = False
            Response.Redirect("OutResult_Crop.aspx?id=" + c_id)
            Return
        End If


        msg.InnerText = "Click Chatbox to" + Que.InnerText.ToString
    End Sub

    Protected Sub close_Click(sender As Object, e As EventArgs)
        tx_msg.Value = ""
        Response.Redirect("Default.aspx")
    End Sub




End Class
