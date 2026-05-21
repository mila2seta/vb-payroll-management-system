Public Class frmHourly

    ' ---------------------
    ' Declare Constants
    ' ---------------------

    Const dblRegularHours As Double = 40
    Const dblOvertimeRate As Double = 1.5


    ' ---------------------
    ' Calculate Button
    ' ---------------------

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click

        ' ---------------------
        ' Declare Variables
        ' ---------------------

        Dim strFirstName As String
        Dim strLastName As String
        Dim strState As String

        Dim dblHoursWorked As Double
        Dim dblHourlyWage As Double
        Dim dblPriorYearlyGross As Double

        Dim dblGrossPay As Double
        Dim dblSocialSecurity As Double
        Dim dblMedicare As Double
        Dim dblFICA As Double
        Dim dblStateTax As Double
        Dim dblFederalTax As Double
        Dim dblNetPay As Double

        Dim blnValidated As Boolean = True

        ' ------------------------
        ' Get and Validate Inputs
        ' ------------------------
        Call Get_Validate_Input(strFirstName, strLastName, strState,
                                dblHoursWorked, dblHourlyWage,
                                dblPriorYearlyGross, blnValidated)

        If blnValidated = True Then

            ' ---------------------
            ' Calculations
            ' ---------------------
            Call Calculate_Payroll(dblHoursWorked, dblHourlyWage,
                                   dblPriorYearlyGross, strState,
                                   dblGrossPay, dblSocialSecurity,
                                   dblMedicare, dblFICA, dblStateTax,
                                   dblFederalTax, dblNetPay)

            dblTotalGrossPay += dblGrossPay
            dblTotalNetPay += dblNetPay

            ' ---------------------
            ' Display Outputs
            ' ---------------------
            Call Display_Outputs(dblGrossPay, dblFICA, dblStateTax, dblFederalTax, dblNetPay)

        End If

    End Sub

    ' ------------------------
    ' Get and Validate Inputs
    ' ------------------------

    Private Sub Get_Validate_Input(ByRef strFirstName As String,
                                   ByRef strLastName As String,
                                   ByRef strState As String,
                                   ByRef dblHoursWorked As Double,
                                   ByRef dblHourlyWage As Double,
                                   ByRef dblPriorYearlyGross As Double,
                                   ByRef blnValidated As Boolean)

        Call Get_Validate_First_Name(strFirstName, blnValidated)

        If blnValidated Then
            Call Get_Validate_Last_Name(strLastName, blnValidated)
        End If

        If blnValidated Then
            Call Get_Validate_State(strState, blnValidated)
        End If

        If blnValidated Then
            Call Get_Validate_Hours_Worked(dblHoursWorked, blnValidated)
        End If

        If blnValidated Then
            Call Get_Validate_Hourly_Wage(dblHourlyWage, blnValidated)
        End If

        If blnValidated Then
            Call Get_Validate_Prior_Yearly_Gross(dblPriorYearlyGross, blnValidated)
        End If

    End Sub

    Private Sub Get_Validate_First_Name(ByRef strFirstName As String,
                                        ByRef blnValidated As Boolean)

        strFirstName = txtFirstName.Text.Trim()

        If strFirstName = "" Then
            MessageBox.Show("First Name Must Exist")
            txtFirstName.Focus()
            blnValidated = False
        End If

    End Sub

    Private Sub Get_Validate_Last_Name(ByRef strLastName As String,
                                       ByRef blnValidated As Boolean)

        strLastName = txtLastName.Text.Trim()

        If strLastName = "" Then
            MessageBox.Show("Last Name Must Exist")
            txtLastName.Focus()
            blnValidated = False
        End If

    End Sub

    Private Sub Get_Validate_State(ByRef strState As String,
                                   ByRef blnValidated As Boolean)

        strState = cboState.Text

        If strState = "" Then
            MessageBox.Show("State Must Be Selected")
            cboState.Focus()
            blnValidated = False
        End If

    End Sub

    Private Sub Get_Validate_Hours_Worked(ByRef dblHoursWorked As Double,
                                          ByRef blnValidated As Boolean)

        If Double.TryParse(txtHoursWorked.Text, dblHoursWorked) Then
            If dblHoursWorked <= 0 Then
                MessageBox.Show("Hours Worked Must Be Greater Than 0")
                txtHoursWorked.Focus()
                blnValidated = False
            End If
        Else
            MessageBox.Show("Hours Worked Must Exist and Must Be Numeric")
            txtHoursWorked.Focus()
            blnValidated = False
        End If

    End Sub

    Private Sub Get_Validate_Hourly_Wage(ByRef dblHourlyWage As Double,
                                         ByRef blnValidated As Boolean)

        If Double.TryParse(txtHourlyWage.Text, dblHourlyWage) Then
            If dblHourlyWage <= 0 Then
                MessageBox.Show("Hourly Wage Must Be Greater Than 0")
                txtHourlyWage.Focus()
                blnValidated = False
            End If
        Else
            MessageBox.Show("Hourly Wage Must Exist and Must Be Numeric")
            txtHourlyWage.Focus()
            blnValidated = False
        End If

    End Sub

    Private Sub Get_Validate_Prior_Yearly_Gross(ByRef dblPriorYearlyGross As Double,
                                                ByRef blnValidated As Boolean)

        If Double.TryParse(txtPriorYearlyGross.Text, dblPriorYearlyGross) Then
            If dblPriorYearlyGross < 0 Then
                MessageBox.Show("Prior Yearly Gross Must Be 0 or Greater")
                txtPriorYearlyGross.Focus()
                blnValidated = False
            End If
        Else
            MessageBox.Show("Prior Yearly Gross Must Exist and Must Be Numeric")
            txtPriorYearlyGross.Focus()
            blnValidated = False
        End If

    End Sub

    ' ---------------------
    ' Calculations
    ' ---------------------

    Private Sub Calculate_Payroll(ByVal dblHoursWorked As Double,
                                  ByVal dblHourlyWage As Double,
                                  ByVal dblPriorYearlyGross As Double,
                                  ByVal strState As String,
                                  ByRef dblGrossPay As Double,
                                  ByRef dblSocialSecurity As Double,
                                  ByRef dblMedicare As Double,
                                  ByRef dblFICA As Double,
                                  ByRef dblStateTax As Double,
                                  ByRef dblFederalTax As Double,
                                  ByRef dblNetPay As Double)

        dblGrossPay = Calculate_Gross_Pay(dblHoursWorked, dblHourlyWage)
        dblSocialSecurity = Calculate_Social_Security(dblGrossPay, dblPriorYearlyGross)
        dblMedicare = Calculate_Medicare(dblGrossPay)
        dblFICA = Calculate_FICA(dblSocialSecurity, dblMedicare)
        dblStateTax = Calculate_State_Tax(dblGrossPay, strState)
        dblFederalTax = Calculate_Federal_Tax(dblGrossPay)
        dblNetPay = Calculate_Net_Pay(dblGrossPay, dblFICA, dblStateTax, dblFederalTax)

    End Sub

    Private Function Calculate_Gross_Pay(ByVal dblHoursWorked As Double,
                                         ByVal dblHourlyWage As Double) As Double

        If dblHoursWorked > dblRegularHours Then
            Return (dblRegularHours * dblHourlyWage) +
                   ((dblHoursWorked - dblRegularHours) * dblHourlyWage * dblOvertimeRate)
        Else
            Return dblHoursWorked * dblHourlyWage
        End If

    End Function

    ' ---------------------
    ' Display Outputs
    ' ---------------------

    Private Sub Display_Outputs(ByVal dblGrossPay As Double,
                                ByVal dblFICA As Double,
                                ByVal dblStateTax As Double,
                                ByVal dblFederalTax As Double,
                                ByVal dblNetPay As Double)

        lblGrossPay.Text = dblGrossPay.ToString("C")
        lblFICA.Text = dblFICA.ToString("C")
        lblStateTax.Text = dblStateTax.ToString("C")
        lblFederalTax.Text = dblFederalTax.ToString("C")
        lblNetPay.Text = dblNetPay.ToString("C")

    End Sub

    ' ---------------------
    ' Clear Form Button
    ' ---------------------
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtFirstName.Clear()
        txtLastName.Clear()
        txtHoursWorked.Clear()
        txtHourlyWage.Clear()
        txtPriorYearlyGross.Clear()

        cboState.SelectedIndex = -1

        lblGrossPay.ResetText()
        lblFICA.ResetText()
        lblStateTax.ResetText()
        lblFederalTax.ResetText()
        lblNetPay.ResetText()

        txtFirstName.Focus()
    End Sub

    ' ---------------------
    ' Exit Button
    ' ---------------------
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub



    ' ---------------------
    ' Calculate (Menu)
    ' ---------------------
    Private Sub CalculateToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CalculateToolStripMenuItem.Click
        btnCalculate.PerformClick()
    End Sub

    ' ---------------------
    ' Clear Form (Menu)
    ' ---------------------
    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        btnClear.PerformClick()
    End Sub

    ' ---------------------
    ' Exit (Menu)
    ' ---------------------
    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Close()
    End Sub





End Class