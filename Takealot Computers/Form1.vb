Public Class form

    'DECLARING CONSTANT
    Const vatRate As Decimal = 0.15

    'DECLARING CONSTANT VALUES FOR PRICES

    Const computerPrice As Decimal = 7967
    Const graphicsCardPrice As Decimal = 1099
    Const monitorPrice As Decimal = 1569
    Const keybourdPrice As Decimal = 149
    Const mousePrice As Decimal = 179
    Const ramPrice As Decimal = 899
    Const hddPrice As Decimal = 1396
    Const powerSupplyPrice As Decimal = 1199
    Const speakerPrice As Decimal = 219

    'Declaring Non Constant Variables
    Dim total As Decimal
    Dim subTotal As Decimal
    Dim vatAmount As Decimal
    Dim additionalRamTotal As Decimal
    Dim additionalHDDTotal As Decimal


    'Declaring Variables for Calculating Thato's Profit
    Const computerProfit As Decimal = computerPrice * 0.4
    Const graphicsProfit As Decimal = graphicsCardPrice * 0.4
    Const monitorProfit As Decimal = monitorPrice * 0.4
    Const keybourdProfit As Decimal = keybourdPrice * 0.4
    Const mouseProfit As Decimal = mousePrice * 0.4
    Dim ramProfit As Decimal = additionalRamTotal * 0.4
    Dim hddProfit As Decimal = additionalHDDTotal * 0.4
    Const powerSupplyProfit As Decimal = powerSupplyPrice * 0.4
    Const speackerProfit As Decimal = speakerPrice * 0.4

    Dim selectedItems As Integer = 0

    'Adding components to sub total when chack boxes are check  and removing when unchecked
    Private Sub checkComputer_CheckedChanged(sender As Object, e As EventArgs) Handles checkComputer.CheckedChanged

        If checkComputer.Checked Then
            subTotal = subTotal + computerPrice + computerProfit
            selectedItems = selectedItems + 1
        Else
            subTotal = subTotal - computerPrice - computerProfit
            selectedItems = selectedItems - 1

        End If

    End Sub

    Private Sub checkGraphics_CheckedChanged(sender As Object, e As EventArgs) Handles checkGraphics.CheckedChanged
        If checkGraphics.Checked Then
            subTotal = subTotal + graphicsCardPrice + graphicsProfit
            selectedItems = selectedItems + 1

        Else
            subTotal = subTotal - graphicsCardPrice - graphicsProfit
            selectedItems = selectedItems - 1

        End If
    End Sub

    Private Sub checkMonitor_CheckedChanged(sender As Object, e As EventArgs) Handles checkMonitor.CheckedChanged
        If checkMonitor.Checked Then
            subTotal = subTotal + monitorPrice + monitorProfit
            selectedItems = selectedItems + 1
        Else
            subTotal = subTotal - monitorPrice - monitorProfit
            selectedItems = selectedItems - 1

        End If
    End Sub

    Private Sub checkKeyboard_CheckedChanged(sender As Object, e As EventArgs) Handles checkKeyboard.CheckedChanged

        If checkKeyboard.Checked Then
            subTotal = subTotal + keybourdPrice + keybourdProfit
            selectedItems = selectedItems + 1
        Else
            subTotal = subTotal - keybourdPrice - keybourdProfit
            selectedItems = selectedItems - 1

        End If

    End Sub

    Private Sub checkMouse_CheckedChanged(sender As Object, e As EventArgs) Handles checkMouse.CheckedChanged

        If checkMouse.Checked Then
            subTotal = subTotal + mousePrice + mouseProfit
            selectedItems = selectedItems + 1
        Else
            subTotal = subTotal - mousePrice - monitorProfit
            selectedItems = selectedItems - 1

        End If

    End Sub
    Private Sub checkPowerSupply_CheckedChanged(sender As Object, e As EventArgs) Handles checkPowerSupply.CheckedChanged
        If checkPowerSupply.Checked Then
            subTotal = subTotal + powerSupplyPrice + powerSupplyProfit
            selectedItems = selectedItems + 1
        Else
            subTotal = subTotal - powerSupplyPrice - powerSupplyProfit
            selectedItems = selectedItems - 1

        End If
    End Sub
    Private Sub checkSpeackers_CheckedChanged(sender As Object, e As EventArgs) Handles checkSpeackers.CheckedChanged
        If checkSpeackers.Checked Then
            subTotal = subTotal + speakerPrice + speackerProfit
            selectedItems = selectedItems + 1
        Else
            subTotal = subTotal - speakerPrice - speackerProfit
            selectedItems = selectedItems - 1

        End If
    End Sub



    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click

        'VALIDATING NAME AND SURNAME INPUT

        If String.IsNullOrEmpty(txtName.Text.Trim) Then
            MessageBox.Show("Please enter your name.")
            Return

        ElseIf IsNumeric(txtName.Text.Trim) Then
            MessageBox.Show("Please enter a valid name")
            Return

        ElseIf String.IsNullOrEmpty(txtSurname.Text.Trim) Then
            MessageBox.Show("Please enter your surname.")
            Return

        ElseIf IsNumeric(txtSurname.Text.Trim) Then
            MessageBox.Show("Please enter a valid name")
            Return

            'CONFIRMING IF ATLEAST 1 COMPONENT HAVE BEEN SELECTED
        ElseIf selectedItems < 1 Then
            MessageBox.Show("Please seleted the minimum of 1 items")
            Return
        Else
            'VALIDATING NUMBER OF ADDITIONAL RAM INPUT
            If Not String.IsNullOrEmpty(comboDDR.Text.Trim) AndAlso Not IsNumeric(comboDDR.Text.Trim) Then

                MessageBox.Show("Please enter a valid number of addtional DDR")

                Return
            ElseIf Not String.IsNullOrEmpty(comboDDR.Text.Trim) AndAlso IsNumeric(comboDDR.Text.Trim) AndAlso Convert.ToInt32(comboDDR.Text.Trim) > 4 Then
                MessageBox.Show("Please enter the min of 1 max of 4 additional DDR")
                Return
                'ADDING ADDITIONAL DDR TO SUBTOTAL INCLUDING PROFIT

            ElseIf Not String.IsNullOrEmpty(comboDDR.Text.Trim) AndAlso IsNumeric(comboDDR.Text.Trim) AndAlso Convert.ToInt32(comboDDR.Text.Trim) > 0 Then
                additionalRamTotal = ramPrice * Convert.ToDecimal(comboDDR.Text.Trim)
                subTotal = subTotal + additionalRamTotal + ramProfit

            End If

            'VALIDATING NUMBER OF ADDITIONAL HDD INPUT
            If Not String.IsNullOrEmpty(comboSSD.Text.Trim) AndAlso Not IsNumeric(comboSSD.Text.Trim) Then
                MessageBox.Show("Please enter a valid number of addtional SSD")
                Return
            ElseIf Not String.IsNullOrEmpty(comboSSD.Text.Trim) AndAlso IsNumeric(comboSSD.Text.Trim) AndAlso Convert.ToInt32(comboSSD.Text.Trim) > 4 Then
                MessageBox.Show("Please enter the minimum of 1 maximum of 4 additional HDD")
                Return

                'ADDING ADDITIONAL HDD TO SUBTOTAL INCLUDING PROFIT

            ElseIf Not String.IsNullOrEmpty(comboSSD.Text.Trim) AndAlso IsNumeric(comboSSD.Text.Trim) AndAlso Convert.ToInt32(comboSSD.Text.Trim) > 0 Then
                additionalHDDTotal = hddPrice * Convert.ToDecimal(comboSSD.Text.Trim)
                subTotal = subTotal + additionalHDDTotal + hddProfit


            End If

        End If

        'CALCULATING VAT AMOUNT AND ADDING TO TOTAL

        vatAmount = subTotal * vatRate
        total = subTotal + vatAmount

        'DISPLAYING QUOTATION TO THE USER

        displayData(lblOutput)

        'ENABLING SAVE BUTTON FOR NOW WE HAVE SOMETHING WE CAN SAVE

        btnSave.Enabled = True


    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        'REMOVING ALL USER RECENT INTERACTIONS AND INFORMATION AND OUTPUTS, RESETTING TOTALS AND ENABLING CALCULATE BUTTON
        clearData()



    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        'CLOSING THE APPLICATION

        Close()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        'SAVING USER QUOTATION AS TEXT FILE AND DISPLAYING THE MESSAGE TO THE USER
        Dim savingPath As String = "C:\Users\STUDENT\Desktop\quatation(" & txtName.Text.Trim & Space(1) & txtSurname.Text.Trim & ")" & ".txt"

        Try
            IO.File.WriteAllText(savingPath, lblOutput.Text.Trim)
            MessageBox.Show("Quotation saved at location : " & savingPath)
            Return
        Catch ex As Exception
            MessageBox.Show(ex.ToString)
            Return
        End Try

    End Sub

    Private Sub pictureBack_Click(sender As Object, e As EventArgs) Handles pictureBack.Click

    End Sub

    Function displayData(ByRef label As Label)

        label.Text = "QUOTATION FOR " & txtName.Text.Trim & " " & txtSurname.Text.Trim &
            vbNewLine & "----------------------------------------------------" & vbNewLine &
            If(checkComputer.Checked, vbNewLine & "Computer :" & Space(49) & "R" & (computerPrice + computerProfit).ToString("N2") &
            vbNewLine & Space(2) & "13th Gen Intel(R) Core(TM) i3-1315U (1.20 GHz)" &
            vbNewLine & Space(2) & "500 GB SSD" &
            vbNewLine & Space(2) & "16 GB RAM", Nothing) &
            If(Not String.IsNullOrEmpty(comboDDR.Text.Trim) AndAlso IsNumeric(comboDDR.Text.Trim) AndAlso Convert.ToInt32(comboDDR.Text.Trim) > 0,
            vbNewLine & "Additional DDR " & comboDDR.Text.Trim & " X " & (ramPrice + ramProfit).ToString("N2") & Space(34) & "R" & (Convert.ToInt32(comboDDR.Text.Trim) * ramPrice + ramProfit).ToString("N2"), Nothing) &
            If(Not String.IsNullOrEmpty(comboSSD.Text.Trim) AndAlso IsNumeric(comboSSD.Text.Trim) AndAlso Convert.ToInt32(comboSSD.Text.Trim) > 0,
            vbNewLine & "Additional HDD " & comboSSD.Text.Trim & " X " & (hddPrice + hddProfit).ToString("N2") & Space(32) & "R" & (Convert.ToInt32(comboSSD.Text.Trim) * hddPrice + hddProfit).ToString("N2"), Nothing) &
            If(checkGraphics.Checked, vbNewLine & "Graphics Card" & Space(46) & "R" & (graphicsCardPrice + graphicsProfit).ToString("N2"), Nothing) &
            If(checkMonitor.Checked, vbNewLine & "Monitor" & Space(52) & "R" & (monitorPrice + monitorProfit).ToString("N2"), Nothing) &
            If(checkKeyboard.Checked, vbNewLine & "Keyboard" & Space(51) & "R" & (keybourdPrice + keybourdProfit).ToString("N2"), Nothing) &
            If(checkMouse.Checked, vbNewLine & "Mouse" & Space(54) & "R" & (mousePrice + monitorProfit).ToString("N2"), Nothing) &
            If(checkPowerSupply.Checked, vbNewLine & "Power Supply" & Space(47) & "R" & (powerSupplyPrice + powerSupplyProfit).ToString("N2"), Nothing) &
            If(checkSpeackers.Checked, vbNewLine & "Speakers" & Space(51) & "R" & (speakerPrice + speackerProfit).ToString("N2"), Nothing) &
            vbNewLine & "----------------------------------------------------" & vbNewLine &
            vbNewLine & "Sub Total " & Space(49) & "R" & subTotal.ToString("N2") &
            vbNewLine & "VAT " & Space(55) & "R" & vatAmount.ToString("N2") &
            vbNewLine & "----------------------------------------------------" & vbNewLine &
            vbNewLine & "TOTAL" & Space(54) & "R" & total.ToString("N2")

    End Function

    Function clearData()
        txtName.Clear()
        txtSurname.Clear()
        lblOutput.Text = "YOUR QUOTATION WILL APPEAR HERE."
        checkComputer.Checked = False
        checkGraphics.Checked = False
        checkKeyboard.Checked = False
        checkMonitor.Checked = False
        checkMouse.Checked = False
        comboDDR.Text = Nothing
        comboSSD.Text = Nothing
        total = 0.00
        subTotal = 0.00
        vatAmount = 0.00
        additionalHDDTotal = 0.00
        additionalRamTotal = 0.00
        btnSave.Enabled = False
        btnCalculate.Enabled = True
    End Function


End Class
