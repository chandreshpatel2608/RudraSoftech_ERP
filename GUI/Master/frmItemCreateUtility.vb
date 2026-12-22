#Region " Imports "

Imports Business
Imports Entities
Imports System.Collections.Generic

#End Region

Public Class frmItemCreateUtility

    Inherits frmParent

#Region " Private Properties & Methods "

    Dim oItemCategoryData As New Business.ItemCategory
    Dim oItemCategoryEnt As New Entities.ItemCategory

    Dim oDepartmentData As New Business.Department
    Dim oDepartmentEnt As New Entities.Department

    Dim oBrandData As New Business.Brand
    Dim oBrandEnt As New Entities.Brand

    Dim oStyleData As New Business.Style
    Dim oStyleEnt As New Entities.Style

    Dim oPatternData As New Business.Pattern
    Dim oPatternEnt As New Entities.Pattern

    Dim dtbItemCategory As New DataTable
    Dim dtbDepartment As New DataTable
    Dim dtbBrand As New DataTable
    Dim dtbStyle As New DataTable
    Dim dtbPattern As New DataTable

    Dim myDataView As DataView

    Dim intItemCategorySelected As Integer
    Dim intDepartmentSelected As Integer
    Dim intBrandSelected As Integer
    Dim intStyleSelected As Integer
    Dim intPatternSelected As Integer

    Dim intTotalRecords As Integer

    Dim oItemEnt As New Entities.Item
    Dim oItemData As New Business.Item


    Dim intItemCategoryLoop As Integer = 0
    Dim intDepartmentLoop As Integer = 0
    Dim intBrandLoop As Integer = 0
    Dim intStyleLoop As Integer = 0
    Dim intPatternLoop As Integer = 0

    Dim intCodeItemCategory As Integer
    Dim strItemCategoryShortName As String = String.Empty
    Dim strItemCategoryName As String = String.Empty

    Dim intCodeDepartment As Integer = 0
    Dim strDepartmentShortName As String = String.Empty
    Dim strDepartmentName As String = String.Empty

    Dim intCodeBrand As Integer = 0
    Dim strBrandShortName As String = String.Empty
    Dim strBrandName As String = String.Empty

    Dim intCodeStyle As Integer = 0
    Dim strStyleShortName As String = String.Empty
    Dim strStyleName As String = String.Empty

    Dim intCodePattern As Integer = 0
    Dim strPatterShortName As String = String.Empty
    Dim strPatternName As String = String.Empty


#End Region

#Region " Form_Load "

    Private Sub frmItemCreateUtility_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            Call GetData()
            Call ResetControls()
            Call ClearSelection()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

#Region " Set Default Name Details "
    Private Sub ResetControls()
        With Me
            .chkBrand.Checked = True
            .chkDepartment.Checked = True
            .chkItemCategory.Checked = True
            .chkPattern.Checked = True
            .chkStyle.Checked = True

            .txtItemCategorySequence.Text = 1
            .txtDeparmentSequence.Text = 2
            .txtBrandSequence.Text = 3
            .txtStyleSequence.Text = 4
            .txtPatternSequence.Text = 5
        End With
    End Sub
#End Region

#Region " Get Data "
    Private Sub GetData()

        Dim intColCount As Integer
        Try


            dtbItemCategory = oItemCategoryData.GetListByName()
            dtbBrand = oBrandData.GetListByName()
            dtbDepartment = oDepartmentData.GetListByName()
            dtbPattern = oPatternData.GetListByName()
            dtbStyle = oStyleData.GetListByName()

            'Item Category
            '************************************************

            For Each column As DataColumn In dtbItemCategory.Columns
                dgItemCategory.Columns(intColCount).DataPropertyName = dtbItemCategory.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgItemCategory.DataSource = dtbItemCategory.DefaultView

            'Brand
            '************************************************
            intColCount = 0

            For Each column As DataColumn In dtbBrand.Columns
                dgBrand.Columns(intColCount).DataPropertyName = dtbBrand.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgBrand.DataSource = dtbBrand.DefaultView

            'Department
            '************************************************
            intColCount = 0

            For Each column As DataColumn In dtbDepartment.Columns
                dgDepartment.Columns(intColCount).DataPropertyName = dtbDepartment.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgDepartment.DataSource = dtbDepartment.DefaultView
            'Pattern
            '************************************************
            intColCount = 0

            For Each column As DataColumn In dtbPattern.Columns
                dgPattern.Columns(intColCount).DataPropertyName = dtbPattern.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgPattern.DataSource = dtbPattern.DefaultView


            'Style
            '************************************************
            intColCount = 0

            For Each column As DataColumn In dtbStyle.Columns
                dgStyle.Columns(intColCount).DataPropertyName = dtbStyle.Columns(intColCount).ToString
                intColCount += 1
            Next

            dgStyle.DataSource = dtbStyle.DefaultView


        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub
#End Region

    Private Sub dgItemCategory_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgItemCategory.SelectionChanged
        intItemCategorySelected = 0
        For intLoop As Integer = 0 To dgItemCategory.Rows.Count - 1
            If dgItemCategory.Rows(intLoop).Selected Then
                intItemCategorySelected += 1
            End If
        Next
        CalculateTotalItemCreated()
    End Sub

    Private Sub dgBrand_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgBrand.SelectionChanged
        intBrandSelected = 0
        For intLoop As Integer = 0 To dgBrand.Rows.Count - 1
            If dgBrand.Rows(intLoop).Selected Then
                intBrandSelected += 1
            End If
        Next
        CalculateTotalItemCreated()
    End Sub

    Private Sub dgDepartment_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgDepartment.SelectionChanged
        intDepartmentSelected = 0
        For intLoop As Integer = 0 To dgDepartment.Rows.Count - 1
            If dgDepartment.Rows(intLoop).Selected Then
                intDepartmentSelected += 1
            End If
        Next
        CalculateTotalItemCreated()
    End Sub

    Private Sub dgStyle_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgStyle.SelectionChanged
        intStyleSelected = 0
        For intLoop As Integer = 0 To dgStyle.Rows.Count - 1
            If dgStyle.Rows(intLoop).Selected Then
                intStyleSelected += 1
            End If
        Next
        CalculateTotalItemCreated()
    End Sub

    Private Sub dgPattern_SelectionChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgPattern.SelectionChanged
        intPatternSelected = 0
        For intLoop As Integer = 0 To dgPattern.Rows.Count - 1
            If dgPattern.Rows(intLoop).Selected Then
                intPatternSelected += 1
            End If
        Next
        CalculateTotalItemCreated()
    End Sub

    Private Sub CalculateTotalItemCreated()

        Try


            intTotalRecords = intItemCategorySelected * IIf(intBrandSelected = 0, 1, intBrandSelected) * IIf(intDepartmentSelected = 0, 1, intDepartmentSelected) * IIf(intStyleSelected = 0, 1, intStyleSelected) * IIf(intPatternSelected = 0, 1, intPatternSelected)
            lblInstructions.Text = "Total Items Will Be Crate : " & intTotalRecords



        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try

    End Sub

#Region " Generate Item "

    Private Sub btnGenerateItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGenerateItem.Click

        Dim lstItemCategorylist As New List(Of Integer)
        Dim lstBrandlist As New List(Of Integer)
        Dim lstDepartmentlist As New List(Of Integer)
        Dim lstStylelist As New List(Of Integer)
        Dim lstPatternlist As New List(Of Integer)

        Dim objDBError As New Business.DBError

        Try
            'Add ItemCategory Code To List
            For intItemCategoryLoop = 0 To dgItemCategory.Rows.Count - 1
                If dgItemCategory.Rows(intItemCategoryLoop).Selected Then
                    lstItemCategorylist.Add(dgItemCategory.Item(0, intItemCategoryLoop).Value)
                End If
            Next

            'Add Department Code To List
            For intDepartmentLoop = 0 To dgDepartment.Rows.Count - 1
                If dgDepartment.Rows(intDepartmentLoop).Selected Then
                    lstDepartmentlist.Add(dgDepartment.Item(0, intDepartmentLoop).Value)
                End If
            Next

            'Add Brand Code To List
            For intBrandLoop = 0 To dgBrand.Rows.Count - 1
                If dgBrand.Rows(intBrandLoop).Selected Then
                    lstBrandlist.Add(dgBrand.Item(0, intBrandLoop).Value)
                End If
            Next

            'Add Style Code To List
            For intStyleLoop = 0 To dgStyle.Rows.Count - 1
                If dgStyle.Rows(intStyleLoop).Selected Then
                    lstStylelist.Add(dgStyle.Item(0, intStyleLoop).Value)
                End If
            Next

            'Add Pattern Code To List
            For intPatternLoop = 0 To dgPattern.Rows.Count - 1
                If dgPattern.Rows(intPatternLoop).Selected Then
                    lstPatternlist.Add(dgPattern.Item(0, intPatternLoop).Value)
                End If
            Next

            Dim maxRecords As Integer

            'maxRecords = Math.Max(Math.Max(Math.Max(Math.Max(Math.Max(lstItemCategorylist.Count, lstBrandlist.Count), lstDepartmentlist.Count), lstBrandlist.Count), lstStylelist.Count), lstPatternlist.Count)
            maxRecords = Math.Max(Math.Max(Math.Max(Math.Max(lstItemCategorylist.Count, lstBrandlist.Count), lstDepartmentlist.Count), lstStylelist.Count), lstPatternlist.Count)

            'Add Brand
            For intLoop As Integer = lstBrandlist.Count To maxRecords - 1
                lstBrandlist.Add(0)
            Next

            'Add Department
            For intLoop As Integer = lstDepartmentlist.Count To maxRecords - 1
                lstDepartmentlist.Add(0)
            Next

            'Add Style
            For intLoop As Integer = lstStylelist.Count To maxRecords - 1
                lstStylelist.Add(0)
            Next

            'Add Pattern
            For intLoop As Integer = lstPatternlist.Count To maxRecords - 1
                lstPatternlist.Add(0)
            Next


            'For intLoop As Integer = 0 To intTotalRecords - 1

            '    lblProcess.Text = "Item " & intLoop + 1 & " Created Successfully..!"

            '    Item(Category)
            '    oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(lstItemCategorylist.Item(0))
            '    If oItemCategoryEnt IsNot Nothing Then
            '        strItemCategoryShortName = oItemCategoryEnt.ShortName
            '        strItemCategoryName = oItemCategoryEnt.Name
            '    Else
            '        strItemCategoryShortName = ""
            '        strItemCategoryName = ""
            '    End If

            '    Department()
            '    oDepartmentEnt = oDepartmentData.SelectSingleRecord(lstDepartmentlist.Item(intLoop))
            '    If oDepartmentEnt IsNot Nothing Then
            '        strDepartmentShortName = ""
            '        strDepartmentName = oDepartmentEnt.Name
            '    Else
            '        strDepartmentShortName = ""
            '        strDepartmentName = ""
            '    End If

            '    Brand()
            '    oBrandEnt = oBrandData.SelectSingleRecord(lstBrandlist.Item(intLoop))
            '    If oBrandEnt IsNot Nothing Then
            '        strBrandShortName = oBrandEnt.ShortName
            '        strBrandName = oBrandEnt.Name
            '    Else
            '        strBrandShortName = ""
            '        strBrandName = ""
            '    End If

            '    Style()
            '    oStyleEnt = oStyleData.SelectSingleRecord(lstStylelist.Item(intLoop))
            '    If oStyleEnt IsNot Nothing Then
            '        strStyleShortName = oStyleEnt.ShortName
            '        strStyleName = oStyleEnt.Name
            '    Else
            '        strStyleShortName = ""
            '        strStyleName = ""
            '    End If

            '    Pattern()
            '    oPatternEnt = oPatternData.SelectSingleRecord(lstPatternlist.Item(intLoop))
            '    If oPatternEnt IsNot Nothing Then
            '        strPatterShortName = oPatternEnt.ShortName
            '        strPatternName = oPatternEnt.Name
            '    Else
            '        strPatterShortName = ""
            '        strPatternName = ""
            '    End If

            '    Dim strItemName As New System.Text.StringBuilder
            '    Dim strItemShortName As New System.Text.StringBuilder

            '    For intText As Integer = 1 To 5

            '        Select Case intText

            '            Case 1

            '                If txtItemCategorySequence.Text = intText And chkItemCategory.Checked Then
            '                    strItemName.Append(strItemCategoryName)
            '                    strItemShortName.Append(strItemCategoryShortName)
            '                End If
            '                If txtDeparmentSequence.Text = intText And chkDepartment.Checked Then
            '                    strItemName.Append(strDepartmentName)
            '                    strItemShortName.Append(strDepartmentShortName)
            '                End If
            '                If txtBrandSequence.Text = intText And chkBrand.Checked Then
            '                    strItemName.Append(strBrandName)
            '                    strItemShortName.Append(strBrandShortName)
            '                End If
            '                If txtStyleSequence.Text = intText And chkStyle.Checked Then
            '                    strItemName.Append(strStyleName)
            '                    strItemShortName.Append(strStyleShortName)
            '                End If
            '                If txtPatternSequence.Text = intText And chkPattern.Checked Then
            '                    strItemName.Append(strPatternName)
            '                    strItemShortName.Append(strPatterShortName)
            '                End If

            '            Case 2

            '                If txtItemCategorySequence.Text = intText And chkItemCategory.Checked Then
            '                    strItemName.Append(" " & strItemCategoryName)
            '                    strItemShortName.Append(" " & strItemCategoryShortName)
            '                End If
            '                If txtDeparmentSequence.Text = intText And chkDepartment.Checked Then
            '                    strItemName.Append(" " & strDepartmentName)
            '                    strItemShortName.Append(" " & strDepartmentShortName)
            '                End If
            '                If txtBrandSequence.Text = intText And chkBrand.Checked Then
            '                    strItemName.Append(" " & strBrandName)
            '                    strItemShortName.Append(" " & strBrandShortName)
            '                End If
            '                If txtStyleSequence.Text = intText And chkStyle.Checked Then
            '                    strItemName.Append(" " & strStyleName)
            '                    strItemShortName.Append(" " & strStyleShortName)
            '                End If
            '                If txtPatternSequence.Text = intText And chkPattern.Checked Then
            '                    strItemName.Append(" " & strPatternName)
            '                    strItemShortName.Append(" " & strPatterShortName)
            '                End If

            '            Case 3
            '                If txtItemCategorySequence.Text = intText And chkItemCategory.Checked Then
            '                    strItemName.Append(" " & strItemCategoryName)
            '                    strItemShortName.Append(" " & strItemCategoryShortName)
            '                End If
            '                If txtDeparmentSequence.Text = intText And chkDepartment.Checked Then
            '                    strItemName.Append(" " & strDepartmentName)
            '                    strItemShortName.Append(" " & strDepartmentShortName)
            '                End If
            '                If txtBrandSequence.Text = intText And chkBrand.Checked Then
            '                    strItemName.Append(" " & strBrandName)
            '                    strItemShortName.Append(" " & strBrandShortName)
            '                End If
            '                If txtStyleSequence.Text = intText And chkStyle.Checked Then
            '                    strItemName.Append(" " & strStyleName)
            '                    strItemShortName.Append(" " & strStyleShortName)
            '                End If
            '                If txtPatternSequence.Text = intText And chkPattern.Checked Then
            '                    strItemName.Append(" " & strPatternName)
            '                    strItemShortName.Append(" " & strPatterShortName)
            '                End If
            '            Case 4
            '                If txtItemCategorySequence.Text = intText And chkItemCategory.Checked Then
            '                    strItemName.Append(" " & strItemCategoryName)
            '                    strItemShortName.Append(" " & strItemCategoryShortName)
            '                End If
            '                If txtDeparmentSequence.Text = intText And chkDepartment.Checked Then
            '                    strItemName.Append(" " & strDepartmentName)
            '                    strItemShortName.Append(" " & strDepartmentShortName)
            '                End If
            '                If txtBrandSequence.Text = intText And chkBrand.Checked Then
            '                    strItemName.Append(" " & strBrandName)
            '                    strItemShortName.Append(" " & strBrandShortName)
            '                End If
            '                If txtStyleSequence.Text = intText And chkStyle.Checked Then
            '                    strItemName.Append(" " & strStyleName)
            '                    strItemShortName.Append(" " & strStyleShortName)
            '                End If
            '                If txtPatternSequence.Text = intText And chkPattern.Checked Then
            '                    strItemName.Append(" " & strPatternName)
            '                    strItemShortName.Append(" " & strPatterShortName)
            '                End If
            '            Case 5
            '                If txtItemCategorySequence.Text = intText And chkItemCategory.Checked Then
            '                    strItemName.Append(" " & strItemCategoryName)
            '                    strItemShortName.Append(" " & strItemCategoryShortName)
            '                End If
            '                If txtDeparmentSequence.Text = intText And chkDepartment.Checked Then
            '                    strItemName.Append(" " & strDepartmentName)
            '                    strItemShortName.Append(" " & strDepartmentShortName)
            '                End If
            '                If txtBrandSequence.Text = intText And chkBrand.Checked Then
            '                    strItemName.Append(" " & strBrandName)
            '                    strItemShortName.Append(" " & strBrandShortName)
            '                End If
            '                If txtStyleSequence.Text = intText And chkStyle.Checked Then
            '                    strItemName.Append(" " & strStyleName)
            '                    strItemShortName.Append(" " & strStyleShortName)
            '                End If
            '                If txtPatternSequence.Text = intText And chkPattern.Checked Then
            '                    strItemName.Append(" " & strPatternName)
            '                    strItemShortName.Append(" " & strPatterShortName)
            '                End If
            '        End Select
            '    Next

            '    With oItemEnt
            '        .BrandCode = lstBrandlist.Item(intLoop)
            '        .DefaultMRP = 0
            '        .DepartmentCode = lstDepartmentlist.Item(intLoop)
            '        .DiscountPercentage = 0
            '        .ItemCategoryCode = lstItemCategorylist.Item(0)
            '        .MinSellQuantity = 1
            '        .Name = strItemName.ToString.Trim
            '        .PatternCode = lstPatternlist.Item(intLoop)
            '        .ShortName = strItemShortName.ToString.Trim
            '        .StyleCode = lstStylelist.Item(intLoop)
            '        .UserCode = ObjInfoCtl.UserCode
            '    End With

            '    objDBError = oItemData.InsertRecord(oItemEnt)
            '    If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
            '        Call MsgBox(objDBError.ErrorDesc)
            '    End If

            'Next

            For intBrandLoop = 0 To lstBrandlist.Count - 1
                For intDepartmentLoop = 0 To lstDepartmentlist.Count - 1
                    For intStyleLoop = 0 To lstStylelist.Count - 1
                        For intPatternLoop = 0 To lstPatternlist.Count - 1

                            oItemCategoryEnt = oItemCategoryData.SelectSingleRecord(lstItemCategorylist.Item(0))
                            If oItemCategoryEnt IsNot Nothing Then
                                strItemCategoryShortName = oItemCategoryEnt.ShortName
                                strItemCategoryName = oItemCategoryEnt.Name
                            Else
                                strItemCategoryShortName = ""
                                strItemCategoryName = ""
                            End If

                            'Department
                            oDepartmentEnt = oDepartmentData.SelectSingleRecord(lstDepartmentlist.Item(intDepartmentLoop))
                            If oDepartmentEnt IsNot Nothing Then
                                strDepartmentShortName = ""
                                strDepartmentName = oDepartmentEnt.Name
                            Else
                                strDepartmentShortName = ""
                                strDepartmentName = ""
                            End If

                            'Brand
                            oBrandEnt = oBrandData.SelectSingleRecord(lstBrandlist.Item(intBrandLoop))
                            If oBrandEnt IsNot Nothing Then
                                strBrandShortName = oBrandEnt.ShortName
                                strBrandName = oBrandEnt.Name
                            Else
                                strBrandShortName = ""
                                strBrandName = ""
                            End If

                            'Style
                            oStyleEnt = oStyleData.SelectSingleRecord(lstStylelist.Item(intStyleLoop))
                            If oStyleEnt IsNot Nothing Then
                                strStyleShortName = oStyleEnt.ShortName
                                strStyleName = oStyleEnt.Name
                            Else
                                strStyleShortName = ""
                                strStyleName = ""
                            End If

                            'Pattern
                            oPatternEnt = oPatternData.SelectSingleRecord(lstPatternlist.Item(intPatternLoop))
                            If oPatternEnt IsNot Nothing Then
                                strPatterShortName = oPatternEnt.ShortName
                                strPatternName = oPatternEnt.Name
                            Else
                                strPatterShortName = ""
                                strPatternName = ""
                            End If

                            Dim strItemName As New System.Text.StringBuilder
                            Dim strItemShortName As New System.Text.StringBuilder

                            For intText As Integer = 1 To 5

                                Select Case intText

                                    Case 1

                                        If txtItemCategorySequence.Text = intText And chkItemCategory.Checked Then
                                            strItemName.Append(strItemCategoryName)
                                            strItemShortName.Append(strItemCategoryShortName)
                                        End If
                                        If txtDeparmentSequence.Text = intText And chkDepartment.Checked Then
                                            strItemName.Append(strDepartmentName)
                                            strItemShortName.Append(strDepartmentShortName)
                                        End If
                                        If txtBrandSequence.Text = intText And chkBrand.Checked Then
                                            strItemName.Append(strBrandName)
                                            strItemShortName.Append(strBrandShortName)
                                        End If
                                        If txtStyleSequence.Text = intText And chkStyle.Checked Then
                                            strItemName.Append(strStyleName)
                                            strItemShortName.Append(strStyleShortName)
                                        End If
                                        If txtPatternSequence.Text = intText And chkPattern.Checked Then
                                            strItemName.Append(strPatternName)
                                            strItemShortName.Append(strPatterShortName)
                                        End If

                                    Case 2

                                        If txtItemCategorySequence.Text = intText And chkItemCategory.Checked Then
                                            strItemName.Append(" " & strItemCategoryName)
                                            strItemShortName.Append(" " & strItemCategoryShortName)
                                        End If
                                        If txtDeparmentSequence.Text = intText And chkDepartment.Checked Then
                                            strItemName.Append(" " & strDepartmentName)
                                            strItemShortName.Append(" " & strDepartmentShortName)
                                        End If
                                        If txtBrandSequence.Text = intText And chkBrand.Checked Then
                                            strItemName.Append(" " & strBrandName)
                                            strItemShortName.Append(" " & strBrandShortName)
                                        End If
                                        If txtStyleSequence.Text = intText And chkStyle.Checked Then
                                            strItemName.Append(" " & strStyleName)
                                            strItemShortName.Append(" " & strStyleShortName)
                                        End If
                                        If txtPatternSequence.Text = intText And chkPattern.Checked Then
                                            strItemName.Append(" " & strPatternName)
                                            strItemShortName.Append(" " & strPatterShortName)
                                        End If

                                    Case 3
                                        If txtItemCategorySequence.Text = intText And chkItemCategory.Checked Then
                                            strItemName.Append(" " & strItemCategoryName)
                                            strItemShortName.Append(" " & strItemCategoryShortName)
                                        End If
                                        If txtDeparmentSequence.Text = intText And chkDepartment.Checked Then
                                            strItemName.Append(" " & strDepartmentName)
                                            strItemShortName.Append(" " & strDepartmentShortName)
                                        End If
                                        If txtBrandSequence.Text = intText And chkBrand.Checked Then
                                            strItemName.Append(" " & strBrandName)
                                            strItemShortName.Append(" " & strBrandShortName)
                                        End If
                                        If txtStyleSequence.Text = intText And chkStyle.Checked Then
                                            strItemName.Append(" " & strStyleName)
                                            strItemShortName.Append(" " & strStyleShortName)
                                        End If
                                        If txtPatternSequence.Text = intText And chkPattern.Checked Then
                                            strItemName.Append(" " & strPatternName)
                                            strItemShortName.Append(" " & strPatterShortName)
                                        End If
                                    Case 4
                                        If txtItemCategorySequence.Text = intText And chkItemCategory.Checked Then
                                            strItemName.Append(" " & strItemCategoryName)
                                            strItemShortName.Append(" " & strItemCategoryShortName)
                                        End If
                                        If txtDeparmentSequence.Text = intText And chkDepartment.Checked Then
                                            strItemName.Append(" " & strDepartmentName)
                                            strItemShortName.Append(" " & strDepartmentShortName)
                                        End If
                                        If txtBrandSequence.Text = intText And chkBrand.Checked Then
                                            strItemName.Append(" " & strBrandName)
                                            strItemShortName.Append(" " & strBrandShortName)
                                        End If
                                        If txtStyleSequence.Text = intText And chkStyle.Checked Then
                                            strItemName.Append(" " & strStyleName)
                                            strItemShortName.Append(" " & strStyleShortName)
                                        End If
                                        If txtPatternSequence.Text = intText And chkPattern.Checked Then
                                            strItemName.Append(" " & strPatternName)
                                            strItemShortName.Append(" " & strPatterShortName)
                                        End If
                                    Case 5
                                        If txtItemCategorySequence.Text = intText And chkItemCategory.Checked Then
                                            strItemName.Append(" " & strItemCategoryName)
                                            strItemShortName.Append(" " & strItemCategoryShortName)
                                        End If
                                        If txtDeparmentSequence.Text = intText And chkDepartment.Checked Then
                                            strItemName.Append(" " & strDepartmentName)
                                            strItemShortName.Append(" " & strDepartmentShortName)
                                        End If
                                        If txtBrandSequence.Text = intText And chkBrand.Checked Then
                                            strItemName.Append(" " & strBrandName)
                                            strItemShortName.Append(" " & strBrandShortName)
                                        End If
                                        If txtStyleSequence.Text = intText And chkStyle.Checked Then
                                            strItemName.Append(" " & strStyleName)
                                            strItemShortName.Append(" " & strStyleShortName)
                                        End If
                                        If txtPatternSequence.Text = intText And chkPattern.Checked Then
                                            strItemName.Append(" " & strPatternName)
                                            strItemShortName.Append(" " & strPatterShortName)
                                        End If
                                End Select
                            Next

                            With oItemEnt
                                .BrandCode = lstBrandlist.Item(intBrandLoop)
                                .DefaultMRP = 0
                                .DepartmentCode = lstDepartmentlist.Item(intDepartmentLoop)
                                .DiscountPercentage = 0
                                .ItemCategoryCode = lstItemCategorylist.Item(0)
                                .MinSellQuantity = 1
                                .Name = strItemName.ToString.Trim
                                .ItemNameGujarati = ""
                                .PatternCode = lstPatternlist.Item(intPatternLoop)
                                .ShortName = strItemShortName.ToString.Trim
                                .StyleCode = lstStylelist.Item(intStyleLoop)
                                .UserCode = ObjInfoCtl.UserCode
                            End With

                            objDBError = oItemData.InsertRecord(oItemEnt)
                            If objDBError.ErrorCode <> AXS_DEFAULT_ERRORCODE Then
                                Call MsgBox(objDBError.ErrorDesc)
                            End If

                        Next
                    Next
                Next
            Next

            lblProcess.Text = ""
            Call MsgBox("Items Created Successfully....!")
            Call ClearSelection()
            'Call ResetControls()

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
       
    End Sub

#End Region

#Region " Clear Selection "


    Private Sub ClearSelection()
        For intItemCategoryLoop = 0 To dgItemCategory.Rows.Count - 1
            dgItemCategory.Rows(intItemCategoryLoop).Selected = False
        Next

        'Add Department Code To List
        For intDepartmentLoop = 0 To dgDepartment.Rows.Count - 1
            dgDepartment.Rows(intDepartmentLoop).Selected = False
        Next

        'Add Brand Code To List
        For intBrandLoop = 0 To dgBrand.Rows.Count - 1
            dgBrand.Rows(intBrandLoop).Selected = False
        Next

        'Add Style Code To List
        For intStyleLoop = 0 To dgStyle.Rows.Count - 1
            dgStyle.Rows(intStyleLoop).Selected = False
        Next

        'Add Pattern Code To List
        For intPatternLoop = 0 To dgPattern.Rows.Count - 1
            dgPattern.Rows(intPatternLoop).Selected = False
        Next

    End Sub

#End Region

#Region " Button Add Masters "

    Private Sub btnAddItemCategory_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddItemCategory.Click
        Dim dlgResult As DialogResult
        Dim frmMaster As System.Windows.Forms.Form
        Try
            frmMaster = New frmItemCategory
            dlgResult = frmMaster.ShowDialog()

            If dlgResult = Windows.Forms.DialogResult.OK Then
                Call GetData()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnDepartmentAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDepartmentAdd.Click
        Dim dlgResult As DialogResult
        Dim frmMaster As System.Windows.Forms.Form
        Try
            frmMaster = New frmDepartment
            dlgResult = frmMaster.ShowDialog()
            If dlgResult = Windows.Forms.DialogResult.OK Then
                Call GetData()
            End If

        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnBrandAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBrandAdd.Click
        Dim dlgResult As DialogResult
        Dim frmMaster As System.Windows.Forms.Form
        Try
            frmMaster = New frmNarration
            dlgResult = frmMaster.ShowDialog()

            If dlgResult = Windows.Forms.DialogResult.OK Then
                Call GetData()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnStyleAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnStyleAdd.Click
        Dim dlgResult As DialogResult
        Dim frmMaster As System.Windows.Forms.Form
        Try
            frmMaster = New frmStyle
            dlgResult = frmMaster.ShowDialog()

            If dlgResult = Windows.Forms.DialogResult.OK Then

                Call GetData()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnPatternAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPatternAdd.Click
        Dim dlgResult As DialogResult
        Dim frmMaster As System.Windows.Forms.Form
        Try
            frmMaster = New frmPattern
            dlgResult = frmMaster.ShowDialog()

            If dlgResult = Windows.Forms.DialogResult.OK Then
              
                Call GetData()
            End If
        Catch ex As Exception
            Call MsgBox(ex.Message)
        End Try
    End Sub

#End Region

    
    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click
        Me.Close()
        Me.Dispose()
    End Sub
End Class