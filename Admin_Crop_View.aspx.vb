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


Partial Class Admin_View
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
    Dim c1, c2, c3, c4, c5, c6, c7, c8, c9, c10, c11, c12, c13, c14, T_Name, f1, f2, f3, f4, f5, f6, f7, f8, f9, f10, f11, f12 As String
    Dim r As Integer


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        InitSQL()

        idd = Request.QueryString("id").ToString



        If (idd = 1) Then
            C_Message.Text = "Crop List"
            T_Name = "N_CropDetails"
            f1 = "Crop_Name"
            f2 = "Crop_Des"
            Call Crop_Apply_GV_List()
            CropApply.Visible = True
            DataApply.Visible = False
            FertApply.Visible = False

        ElseIf (idd = 2) Then
            C_Message.Text = "Soil List"
            T_Name = "N_Soil_Type"
            f1 = "Soil_Name"
            f2 = "Soil_Des"
            Call Crop_Apply_GV_List()
            CropApply.Visible = True
            DataApply.Visible = False
            FertApply.Visible = False

        ElseIf (idd = 3) Then
            C_Message.Text = "Fertilizer List"
            T_Name = "N_Fertilizer"
            f1 = "Fertilizer_Name"
            f2 = "Fertilizer_Dec"
            Call Crop_Apply_GV_List()
            CropApply.Visible = True
            DataApply.Visible = False
            FertApply.Visible = False

        ElseIf (idd = 4) Then
            C_Message.Text = "Crop Data List"
            CropApply.Visible = False
            DataApply.Visible = True
            FertApply.Visible = False
            T_Name = "N_Crop_Per_Details"
            f1 = "Crop_id"
            f2 = "N"
            f3 = "P"
            f4 = "K"
            f5 = "temperature"
            f6 = "humidity"
            f7 = "ph"
            f8 = "Phosphorous"
            f9 = "Crop_Rec"
            Call Data_Apply_GV_List()

        ElseIf (idd = 5) Then
            C_Message.Text = "Fertilizer Data List"
            CropApply.Visible = False
            DataApply.Visible = False
            FertApply.Visible = True
            T_Name = "N_Crop_Fertilizer"
            f1 = "Crop_id"
            f2 = "Temparature"
            f3 = "Humidity"
            f4 = "Moisture"
            f5 = "Soil_id"
            f6 = "Nitrogen"
            f7 = "Potassium"
            f8 = "Phosphorous"
            Call Fert_Apply_GV_List()
        End If





    End Sub

    Public Sub Crop_Apply_GV_List()


        idd = Request.QueryString("id").ToString

        If (idd = 1) Then
            C_Message.Text = "Crop List"
            T_Name = "N_CropDetails"
            f1 = "Crop_Name"
            f2 = "Crop_Des"


        ElseIf (idd = 2) Then
            C_Message.Text = "Soil List"
            T_Name = "N_Soil_Type"
            f1 = "Soil_Name"
            f2 = "Soil_Des"


        ElseIf (idd = 3) Then
            C_Message.Text = "Fertilizer List"
            T_Name = "N_Fertilizer"
            f1 = "Fertilizer_Name"
            f2 = "Fertilizer_Dec"
        End If



        c1 = "ID"
        c2 = "Name"
        c3 = "Describution"
        c4 = "No"

        Dim dat As New DataTable()

        dat.Columns.Add(c1)
        dat.Columns.Add(c2)
        dat.Columns.Add(c3)
        dat.Columns.Add(c4)


        ACmd.CommandText = "Select * from " + T_Name + ""
        Drset = ACmd.ExecuteReader()
        Do While Drset.Read = True
            Dim row = dat.NewRow()
            r = r + 1

            row(c1) = Drset("ID")
            row(c2) = Drset(f1)
            row(c3) = Drset(f2)
            row(c4) = r
            dat.Rows.Add(row)
        Loop
        Drset.Close()
        Crop_Apply_GV.DataSource = dat
        Crop_Apply_GV.DataBind()

    End Sub



    Protected Sub OnPageCropApply(sender As Object, e As PagePropertiesChangingEventArgs)
        TryCast(Crop_Apply_GV.FindControl("DataCropApply"), DataPager).SetPageProperties(e.StartRowIndex, e.MaximumRows, False)
        Crop_Apply_GV_List()
    End Sub



    Public Sub Data_Apply_GV_List()


        idd = Request.QueryString("id").ToString


            C_Message.Text = "Crop Data List"
            T_Name = "N_Crop_Per_Details"
            f1 = "Crop_id"
            f2 = "N"
            f3 = "P"
            f4 = "K"
            f5 = "temperature"
            f6 = "humidity"
            f7 = "ph"
        f8 = "Crop_Rec"


            c1 = "ID"
            c2 = "Crop_id"
            c3 = "N"
            c4 = "P"
            c5 = "K"
            c6 = "TEMPERATURE"
            c7 = "HUMIDITY"
            c8 = "PH"
            c9 = "Crop_Rec"
            c10 = "No"

            Dim dat As New DataTable()

            dat.Columns.Add(c1)
            dat.Columns.Add(c2)
            dat.Columns.Add(c3)
            dat.Columns.Add(c4)
            dat.Columns.Add(c5)
            dat.Columns.Add(c6)
            dat.Columns.Add(c7)
            dat.Columns.Add(c8)
            dat.Columns.Add(c9)
            dat.Columns.Add(c10)


            ACmd.CommandText = "Select * from " + T_Name + ""
            Drset = ACmd.ExecuteReader()
            Do While Drset.Read = True
                Dim row = dat.NewRow()
                r = r + 1



            BCmd.CommandText = "Select * from N_CropDetails where id='" + Drset(f1) + "'"
            Brset = BCmd.ExecuteReader()
            If Brset.Read Then
                row(c2) = Brset("Crop_Name")
            End If
            Brset.Close()




                row(c1) = Drset("id")
                row(c3) = Drset(f2)
                row(c4) = Drset(f3)
                row(c5) = Drset(f4)
                row(c6) = Drset(f5)
            row(c7) = Drset(f6)
            row(c8) = Drset(f7)
            row(c9) = Drset(f8)
                row(c10) = r
                dat.Rows.Add(row)
            Loop
            Drset.Close()
            Data_Apply_GV.DataSource = dat
            Data_Apply_GV.DataBind()

    End Sub



    Protected Sub OnPageDataApply(sender As Object, e As PagePropertiesChangingEventArgs)
        TryCast(Data_Apply_GV.FindControl("DataDataApply"), DataPager).SetPageProperties(e.StartRowIndex, e.MaximumRows, False)
        Data_Apply_GV_List()
    End Sub

    Public Sub Fert_Apply_GV_List()

        idd = Request.QueryString("id").ToString
        C_Message.Text = "Fertilizer Data List"
        T_Name = "N_Crop_Fertilizer"
        f1 = "Crop_id"
        f2 = "Temparature"
        f3 = "Humidity"
        f4 = "Moisture"
        f5 = "Soil_id"
        f6 = "Nitrogen"
        f7 = "Potassium"
        f8 = "Phosphorous"
        f9 = "Fertilizer"


        c1 = "Crop_id"
        c2 = "Temparature"
        c3 = "Humidity"
        c4 = "Moisture"
        c5 = "Soil_id"
        c6 = "Nitrogen"
        c7 = "Potassium"
        c8 = "Phosphorous"
        c9 = "ID"
        c10 = "No"
        c11 = "Fertilizer"

        Dim dat As New DataTable()

        dat.Columns.Add(c1)
        dat.Columns.Add(c2)
        dat.Columns.Add(c3)
        dat.Columns.Add(c4)
        dat.Columns.Add(c5)
        dat.Columns.Add(c6)
        dat.Columns.Add(c7)
        dat.Columns.Add(c8)
        dat.Columns.Add(c9)
        dat.Columns.Add(c10)
        dat.Columns.Add(c11)


        ACmd.CommandText = "Select * from " + T_Name + ""
        Drset = ACmd.ExecuteReader()
        Do While Drset.Read = True
            Dim row = dat.NewRow()
            r = r + 1

            RCmd.CommandText = "Select * from N_CropDetails where id='" + Drset(f1) + "'"
            Srset = RCmd.ExecuteReader()
            If Srset.Read Then
                row(c1) = Srset("Crop_Name")
            End If
            Srset.Close()


            RCmd.CommandText = "Select * from N_Soil_Type where id='" + Drset(f5) + "'"
            Srset = RCmd.ExecuteReader()
            If Srset.Read Then
                row(c5) = Srset("Soil_Name")
            End If
            Srset.Close()


            RCmd.CommandText = "Select * from N_Fertilizer where id='" + Drset(f9) + "'"
            Srset = RCmd.ExecuteReader()
            If Srset.Read Then
                row(c11) = Srset("Fertilizer_Name")
            End If
            Srset.Close()



            row(c2) = Drset(f2)
            row(c3) = Drset(f3)
            row(c4) = Drset(f4)
            row(c6) = Drset(f6)
            row(c7) = Drset(f7)
            row(c8) = Drset(f8)
            row(c9) = Drset("id")
            row(c10) = r
            dat.Rows.Add(row)
        Loop
        Drset.Close()
        Fert_Apply_GV.DataSource = dat
        Fert_Apply_GV.DataBind()

    End Sub



    Protected Sub OnPageFertApply(sender As Object, e As PagePropertiesChangingEventArgs)
        TryCast(Fert_Apply_GV.FindControl("FertFertApply"), DataPager).SetPageProperties(e.StartRowIndex, e.MaximumRows, False)
        Fert_Apply_GV_List()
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
