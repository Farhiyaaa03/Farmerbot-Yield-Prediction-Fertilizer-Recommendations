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


Partial Class Chatbox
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

        c = Session("Chat")

        If (c = "0") Then
            Que.InnerText = "Do U Want Crop Enquiry? type: YES or NO"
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
        c = Session("Chat")



        If (tx_msg.Value = "YES" Or tx_msg.Value = "yes" Or tx_msg.Value = "Yes" And c = "0") Then
            Que.InnerText = "Say Your Name Please..!"

            ACmd.CommandText = "INSERT INTO N_Enquiry (Enquiry) VALUES ('C')"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            tx_msg.Value = ""

            RCmd.CommandText = "Select  id  from N_Enquiry ORDER BY id DESC "
            Srset = RCmd.ExecuteReader()
            If Srset.Read Then
                Session("Chat_ID") = Srset("id")
            End If
            Srset.Close()


            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)



            Session("Chat") = "1"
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
            c_id = Session("Chat_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Your Name Please..!"
                Return
            End If
            Que.InnerText = "Minimum N Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET Name='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat") = "2"
            tx_msg.Value = ""
            Return
        End If

        'n value

        If (tx_msg.Value = "" And c = "2") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "2") Then

            c_id = Session("Chat_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Minimum N Value m ?"
                Return
            End If
            Que.InnerText = "Minimum P Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET N='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat") = "3"
            tx_msg.Value = ""
            Return
        End If



        'p value

        If (tx_msg.Value = "" And c = "3") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "3") Then

            c_id = Session("Chat_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Minimum P Value ?"
                Return
            End If
            Que.InnerText = "Minimum K Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET P='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat") = "4"
            tx_msg.Value = ""
            Return
        End If

        'K value

        If (tx_msg.Value = "" And c = "4") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "4") Then

            c_id = Session("Chat_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Minimum K Value ?"
                Return
            End If
            Que.InnerText = "Minimum Temperature Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET K='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat") = "5"
            tx_msg.Value = ""
            Return
        End If


        'Temperature value

        If (tx_msg.Value = "" And c = "5") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "5") Then

            c_id = Session("Chat_ID")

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
            Session("Chat") = "6"
            tx_msg.Value = ""
            Return
        End If


        'Humidity value

        If (tx_msg.Value = "" And c = "6") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "6") Then

            c_id = Session("Chat_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Minimum Humidity Value ?"
                Return
            End If
            Que.InnerText = "Minimum Ph Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET humidity='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat") = "7"
            tx_msg.Value = ""
            Return
        End If




        'pH value

        If (tx_msg.Value = "" And c = "7") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "7") Then

            c_id = Session("Chat_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Maximum ph Value ?"
                Return
            End If
            Que.InnerText = "Maximum N Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET ph='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat") = "8"
            tx_msg.Value = ""
            Return
        End If








        'n1 value

        If (tx_msg.Value = "" And c = "8") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "8") Then

            c_id = Session("Chat_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Maximum N Value ?"
                Return
            End If
            Que.InnerText = "Maximum P Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET N1='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat") = "9"
            tx_msg.Value = ""
            Return
        End If



        'p value

        If (tx_msg.Value = "" And c = "9") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "9") Then

            c_id = Session("Chat_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Maximum P Value ?"
                Return
            End If
            Que.InnerText = "Maximum K Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET P1='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat") = "10"
            tx_msg.Value = ""
            Return
        End If

        'K value

        If (tx_msg.Value = "" And c = "10") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "10") Then

            c_id = Session("Chat_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Maximum K Value ?"
                Return
            End If
            Que.InnerText = "Maximum Temperature Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET K1='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat") = "11"
            tx_msg.Value = ""
            Return
        End If


        'Temperature value

        If (tx_msg.Value = "" And c = "11") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "11") Then

            c_id = Session("Chat_ID")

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
            tx_msg.Value = ""
            Session("Chat") = "12"
            tx_msg.Value = ""
            Return
        End If


        'Humidity value

        If (tx_msg.Value = "" And c = "12") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "12") Then

            c_id = Session("Chat_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Minimum Humidity Value ?"
                Return
            End If
            Que.InnerText = "Maximum pH Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET humidity1='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat") = "13"
            tx_msg.Value = ""
            Return
        End If


        'pH value

        If (tx_msg.Value = "" And c = "13") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "13") Then

            c_id = Session("Chat_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Maximum pH Value ?"
                Return
            End If
            Que.InnerText = "Minimum Rainfall Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET ph1='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat") = "14"
            tx_msg.Value = ""
            Return

        End If



        'pH value

        If (tx_msg.Value = "" And c = "14") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "14") Then

            c_id = Session("Chat_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Minimum Rainfull Value ?"
                Return
            End If
            Que.InnerText = "Maximum Rainfall Value ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET rainfall='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat") = "15"
            tx_msg.Value = ""
            Return
        End If



        'pH value

        If (tx_msg.Value = "" And c = "15") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "15") Then

            c_id = Session("Chat_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Maximum Rainfull Value ?"
                Return
            End If
            Que.InnerText = "Your Location ?"
            ACmd.CommandText = "UPDATE N_Enquiry SET rainfall1='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Dim script As String = "window.onload = function() { openForm(); };"
            ClientScript.RegisterStartupScript(Me.GetType(), "openForm", script, True)
            Session("Chat") = "16"
            tx_msg.Value = ""
            Return
        End If




        'loc value

        If (tx_msg.Value = "" And c = "16") Then
            tx_msg.Value = ""
            Response.Redirect("Default.aspx")
        End If
        If (tx_msg.Value <> "" And c = "16") Then

            c_id = Session("Chat_ID")

            If (c_id = "" And c <> "0") Then
                Que.InnerText = ""
                tx_msg.Value = ""
                Response.Redirect("Default.aspx")
            End If
            If (tx_msg.Value = "") Then
                Que.InnerText = "Type Location Value ?"
                Return
            End If
            Que.InnerText = "Submit to Crop Recommented"
            ACmd.CommandText = "UPDATE N_Enquiry SET loc='" + tx_msg.Value.ToString + "'   Where id ='" + c_id.ToString + "'"
            Srset = ACmd.ExecuteReader()
            Srset.Close()
            Session("Chat") = "0"
            tx_msg.Value = ""
            send.Text = "Submit"
            Response.Redirect("OutResult_Crop.aspx?id=" + c_id)
            Return
        End If


    End Sub

    Protected Sub close_Click(sender As Object, e As EventArgs)
        tx_msg.Value = ""
        Response.Redirect("Default.aspx")
    End Sub


End Class
