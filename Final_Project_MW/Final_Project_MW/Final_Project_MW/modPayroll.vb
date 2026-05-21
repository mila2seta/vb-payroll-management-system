Module modPayroll

    ' --------------------------
    ' Declare Payroll Constants
    ' --------------------------

    Public Const dblSocialSecurityRate As Double = 0.062
    Public Const dblMedicareRate As Double = 0.0145
    Public Const dblSocialSecurityLimit As Double = 125000

    Public Const dblOhioTaxRate As Double = 0.065
    Public Const dblKentuckyTaxRate As Double = 0.06
    Public Const dblIndianaTaxRate As Double = 0.055

    ' --------------------------
    ' Declare Daily Totals
    ' --------------------------

    Public dblTotalGrossPay As Double
    Public dblTotalNetPay As Double

    ' --------------------------
    ' Calculate Social Security
    ' --------------------------

    Public Function Calculate_Social_Security(ByVal dblGrossPay As Double,
                                              ByVal dblPriorYearlyGross As Double) As Double

        If dblPriorYearlyGross >= dblSocialSecurityLimit Then
            Return 0
        Else
            If dblPriorYearlyGross + dblGrossPay <= dblSocialSecurityLimit Then
                Return dblGrossPay * dblSocialSecurityRate
            Else
                Return (dblSocialSecurityLimit - dblPriorYearlyGross) * dblSocialSecurityRate
            End If
        End If

    End Function

    ' --------------------------
    ' Calculate Medicare
    ' --------------------------

    Public Function Calculate_Medicare(ByVal dblGrossPay As Double) As Double
        Return dblGrossPay * dblMedicareRate
    End Function

    ' --------------------------
    ' Calculate FICA
    ' --------------------------

    Public Function Calculate_FICA(ByVal dblSocialSecurity As Double,
                                   ByVal dblMedicare As Double) As Double
        Return dblSocialSecurity + dblMedicare
    End Function

    ' --------------------------
    ' Calculate State Tax
    ' --------------------------

    Public Function Calculate_State_Tax(ByVal dblGrossPay As Double,
                                        ByVal strState As String) As Double

        If strState = "Ohio" Then
            Return dblGrossPay * dblOhioTaxRate
        Else
            If strState = "Kentucky" Then
                Return dblGrossPay * dblKentuckyTaxRate
            Else
                If strState = "Indiana" Then
                    Return dblGrossPay * dblIndianaTaxRate
                End If
            End If
        End If

        Return 0

    End Function

    ' --------------------------
    ' Calculate Federal Tax
    ' --------------------------

    Public Function Calculate_Federal_Tax(ByVal dblGrossPay As Double) As Double

        If dblGrossPay <= 50 Then
            Return 0
        Else
            If dblGrossPay <= 500 Then
                Return (dblGrossPay - 50) * 0.1
            Else
                If dblGrossPay <= 2500 Then
                    Return 45 + ((dblGrossPay - 500) * 0.15)
                Else
                    If dblGrossPay <= 5000 Then
                        Return 345 + ((dblGrossPay - 2500) * 0.2)
                    Else
                        Return 845 + ((dblGrossPay - 5000) * 0.25)
                    End If
                End If
            End If
        End If

    End Function

    ' --------------------------
    ' Calculate Net Pay
    ' --------------------------
    Public Function Calculate_Net_Pay(ByVal dblGrossPay As Double,
                                      ByVal dblFICA As Double,
                                      ByVal dblStateTax As Double,
                                      ByVal dblFederalTax As Double) As Double
        Return dblGrossPay - dblFICA - dblStateTax - dblFederalTax
    End Function

End Module