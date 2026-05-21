<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmHourly
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClearToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CalculateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PayrollToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.grpInputs = New System.Windows.Forms.GroupBox()
        Me.txtHourlyWage = New System.Windows.Forms.TextBox()
        Me.lblHourlyWage = New System.Windows.Forms.Label()
        Me.cboState = New System.Windows.Forms.ComboBox()
        Me.txtPriorYearlyGross = New System.Windows.Forms.TextBox()
        Me.txtHoursWorked = New System.Windows.Forms.TextBox()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.lblPriorYearlyGross = New System.Windows.Forms.Label()
        Me.lblHoursWorked = New System.Windows.Forms.Label()
        Me.lblState = New System.Windows.Forms.Label()
        Me.lblLastName = New System.Windows.Forms.Label()
        Me.lblFirstName = New System.Windows.Forms.Label()
        Me.grpOutputs = New System.Windows.Forms.GroupBox()
        Me.lblNetPay = New System.Windows.Forms.Label()
        Me.lblFederalTax = New System.Windows.Forms.Label()
        Me.lblStateTax = New System.Windows.Forms.Label()
        Me.lblFICA = New System.Windows.Forms.Label()
        Me.lblGrossPay = New System.Windows.Forms.Label()
        Me.lblNetPayTitle = New System.Windows.Forms.Label()
        Me.lblFederalTaxTitle = New System.Windows.Forms.Label()
        Me.lblStateTaxTitle = New System.Windows.Forms.Label()
        Me.lblFICATitle = New System.Windows.Forms.Label()
        Me.lblGrossPayTitle = New System.Windows.Forms.Label()
        Me.grpActions = New System.Windows.Forms.GroupBox()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.MenuStrip1.SuspendLayout()
        Me.grpInputs.SuspendLayout()
        Me.grpOutputs.SuspendLayout()
        Me.grpActions.SuspendLayout()
        Me.SuspendLayout()
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
        Me.ExitToolStripMenuItem.Text = "Exit"
        '
        'ClearToolStripMenuItem
        '
        Me.ClearToolStripMenuItem.Name = "ClearToolStripMenuItem"
        Me.ClearToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
        Me.ClearToolStripMenuItem.Text = "Clear"
        '
        'CalculateToolStripMenuItem
        '
        Me.CalculateToolStripMenuItem.Name = "CalculateToolStripMenuItem"
        Me.CalculateToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
        Me.CalculateToolStripMenuItem.Text = "Calculate"
        '
        'PayrollToolStripMenuItem
        '
        Me.PayrollToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CalculateToolStripMenuItem, Me.ClearToolStripMenuItem, Me.ExitToolStripMenuItem})
        Me.PayrollToolStripMenuItem.Name = "PayrollToolStripMenuItem"
        Me.PayrollToolStripMenuItem.Size = New System.Drawing.Size(67, 24)
        Me.PayrollToolStripMenuItem.Text = "Payroll"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.PayrollToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(462, 30)
        Me.MenuStrip1.TabIndex = 12
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'grpInputs
        '
        Me.grpInputs.Controls.Add(Me.txtHourlyWage)
        Me.grpInputs.Controls.Add(Me.lblHourlyWage)
        Me.grpInputs.Controls.Add(Me.cboState)
        Me.grpInputs.Controls.Add(Me.txtPriorYearlyGross)
        Me.grpInputs.Controls.Add(Me.txtHoursWorked)
        Me.grpInputs.Controls.Add(Me.txtLastName)
        Me.grpInputs.Controls.Add(Me.txtFirstName)
        Me.grpInputs.Controls.Add(Me.lblPriorYearlyGross)
        Me.grpInputs.Controls.Add(Me.lblHoursWorked)
        Me.grpInputs.Controls.Add(Me.lblState)
        Me.grpInputs.Controls.Add(Me.lblLastName)
        Me.grpInputs.Controls.Add(Me.lblFirstName)
        Me.grpInputs.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpInputs.Location = New System.Drawing.Point(12, 50)
        Me.grpInputs.Name = "grpInputs"
        Me.grpInputs.Size = New System.Drawing.Size(433, 265)
        Me.grpInputs.TabIndex = 15
        Me.grpInputs.TabStop = False
        Me.grpInputs.Text = "Employee Information"
        '
        'txtHourlyWage
        '
        Me.txtHourlyWage.Location = New System.Drawing.Point(217, 177)
        Me.txtHourlyWage.Name = "txtHourlyWage"
        Me.txtHourlyWage.Size = New System.Drawing.Size(179, 24)
        Me.txtHourlyWage.TabIndex = 4
        '
        'lblHourlyWage
        '
        Me.lblHourlyWage.Location = New System.Drawing.Point(29, 178)
        Me.lblHourlyWage.Name = "lblHourlyWage"
        Me.lblHourlyWage.Size = New System.Drawing.Size(154, 21)
        Me.lblHourlyWage.TabIndex = 10
        Me.lblHourlyWage.Text = "Hourly Wage:"
        '
        'cboState
        '
        Me.cboState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboState.FormattingEnabled = True
        Me.cboState.Items.AddRange(New Object() {"Ohio", "Kentucky", "Indiana"})
        Me.cboState.Location = New System.Drawing.Point(217, 103)
        Me.cboState.Name = "cboState"
        Me.cboState.Size = New System.Drawing.Size(179, 26)
        Me.cboState.TabIndex = 2
        '
        'txtPriorYearlyGross
        '
        Me.txtPriorYearlyGross.Location = New System.Drawing.Point(217, 213)
        Me.txtPriorYearlyGross.Name = "txtPriorYearlyGross"
        Me.txtPriorYearlyGross.Size = New System.Drawing.Size(179, 24)
        Me.txtPriorYearlyGross.TabIndex = 5
        '
        'txtHoursWorked
        '
        Me.txtHoursWorked.Location = New System.Drawing.Point(217, 141)
        Me.txtHoursWorked.Name = "txtHoursWorked"
        Me.txtHoursWorked.Size = New System.Drawing.Size(179, 24)
        Me.txtHoursWorked.TabIndex = 3
        '
        'txtLastName
        '
        Me.txtLastName.Location = New System.Drawing.Point(217, 67)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.Size = New System.Drawing.Size(179, 24)
        Me.txtLastName.TabIndex = 1
        '
        'txtFirstName
        '
        Me.txtFirstName.Location = New System.Drawing.Point(217, 31)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(179, 24)
        Me.txtFirstName.TabIndex = 0
        '
        'lblPriorYearlyGross
        '
        Me.lblPriorYearlyGross.Location = New System.Drawing.Point(29, 214)
        Me.lblPriorYearlyGross.Name = "lblPriorYearlyGross"
        Me.lblPriorYearlyGross.Size = New System.Drawing.Size(154, 21)
        Me.lblPriorYearlyGross.TabIndex = 4
        Me.lblPriorYearlyGross.Text = "Prior Yearly Gross:"
        '
        'lblHoursWorked
        '
        Me.lblHoursWorked.Location = New System.Drawing.Point(29, 142)
        Me.lblHoursWorked.Name = "lblHoursWorked"
        Me.lblHoursWorked.Size = New System.Drawing.Size(154, 21)
        Me.lblHoursWorked.TabIndex = 3
        Me.lblHoursWorked.Text = "Hours Worked:"
        '
        'lblState
        '
        Me.lblState.Location = New System.Drawing.Point(29, 106)
        Me.lblState.Name = "lblState"
        Me.lblState.Size = New System.Drawing.Size(154, 21)
        Me.lblState.TabIndex = 2
        Me.lblState.Text = "State:"
        '
        'lblLastName
        '
        Me.lblLastName.Location = New System.Drawing.Point(29, 70)
        Me.lblLastName.Name = "lblLastName"
        Me.lblLastName.Size = New System.Drawing.Size(154, 21)
        Me.lblLastName.TabIndex = 1
        Me.lblLastName.Text = "Last Name:"
        '
        'lblFirstName
        '
        Me.lblFirstName.Location = New System.Drawing.Point(29, 34)
        Me.lblFirstName.Name = "lblFirstName"
        Me.lblFirstName.Size = New System.Drawing.Size(154, 21)
        Me.lblFirstName.TabIndex = 0
        Me.lblFirstName.Text = "First Name:"
        '
        'grpOutputs
        '
        Me.grpOutputs.Controls.Add(Me.lblNetPay)
        Me.grpOutputs.Controls.Add(Me.lblFederalTax)
        Me.grpOutputs.Controls.Add(Me.lblStateTax)
        Me.grpOutputs.Controls.Add(Me.lblFICA)
        Me.grpOutputs.Controls.Add(Me.lblGrossPay)
        Me.grpOutputs.Controls.Add(Me.lblNetPayTitle)
        Me.grpOutputs.Controls.Add(Me.lblFederalTaxTitle)
        Me.grpOutputs.Controls.Add(Me.lblStateTaxTitle)
        Me.grpOutputs.Controls.Add(Me.lblFICATitle)
        Me.grpOutputs.Controls.Add(Me.lblGrossPayTitle)
        Me.grpOutputs.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpOutputs.Location = New System.Drawing.Point(12, 330)
        Me.grpOutputs.Name = "grpOutputs"
        Me.grpOutputs.Size = New System.Drawing.Size(433, 228)
        Me.grpOutputs.TabIndex = 16
        Me.grpOutputs.TabStop = False
        Me.grpOutputs.Text = "Payroll Summary"
        '
        'lblNetPay
        '
        Me.lblNetPay.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblNetPay.Location = New System.Drawing.Point(220, 174)
        Me.lblNetPay.Name = "lblNetPay"
        Me.lblNetPay.Size = New System.Drawing.Size(176, 21)
        Me.lblNetPay.TabIndex = 9
        Me.lblNetPay.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblFederalTax
        '
        Me.lblFederalTax.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblFederalTax.Location = New System.Drawing.Point(220, 139)
        Me.lblFederalTax.Name = "lblFederalTax"
        Me.lblFederalTax.Size = New System.Drawing.Size(176, 21)
        Me.lblFederalTax.TabIndex = 8
        Me.lblFederalTax.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblStateTax
        '
        Me.lblStateTax.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblStateTax.Location = New System.Drawing.Point(220, 104)
        Me.lblStateTax.Name = "lblStateTax"
        Me.lblStateTax.Size = New System.Drawing.Size(176, 21)
        Me.lblStateTax.TabIndex = 7
        Me.lblStateTax.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblFICA
        '
        Me.lblFICA.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblFICA.Location = New System.Drawing.Point(220, 69)
        Me.lblFICA.Name = "lblFICA"
        Me.lblFICA.Size = New System.Drawing.Size(176, 21)
        Me.lblFICA.TabIndex = 6
        Me.lblFICA.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblGrossPay
        '
        Me.lblGrossPay.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblGrossPay.Location = New System.Drawing.Point(220, 34)
        Me.lblGrossPay.Name = "lblGrossPay"
        Me.lblGrossPay.Size = New System.Drawing.Size(176, 21)
        Me.lblGrossPay.TabIndex = 5
        Me.lblGrossPay.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblNetPayTitle
        '
        Me.lblNetPayTitle.Location = New System.Drawing.Point(31, 176)
        Me.lblNetPayTitle.Name = "lblNetPayTitle"
        Me.lblNetPayTitle.Size = New System.Drawing.Size(154, 21)
        Me.lblNetPayTitle.TabIndex = 4
        Me.lblNetPayTitle.Text = "Net Pay:"
        '
        'lblFederalTaxTitle
        '
        Me.lblFederalTaxTitle.Location = New System.Drawing.Point(31, 140)
        Me.lblFederalTaxTitle.Name = "lblFederalTaxTitle"
        Me.lblFederalTaxTitle.Size = New System.Drawing.Size(154, 21)
        Me.lblFederalTaxTitle.TabIndex = 3
        Me.lblFederalTaxTitle.Text = "Federal Tax:"
        '
        'lblStateTaxTitle
        '
        Me.lblStateTaxTitle.Location = New System.Drawing.Point(31, 104)
        Me.lblStateTaxTitle.Name = "lblStateTaxTitle"
        Me.lblStateTaxTitle.Size = New System.Drawing.Size(154, 21)
        Me.lblStateTaxTitle.TabIndex = 2
        Me.lblStateTaxTitle.Text = "State Tax:"
        '
        'lblFICATitle
        '
        Me.lblFICATitle.Location = New System.Drawing.Point(31, 68)
        Me.lblFICATitle.Name = "lblFICATitle"
        Me.lblFICATitle.Size = New System.Drawing.Size(154, 21)
        Me.lblFICATitle.TabIndex = 1
        Me.lblFICATitle.Text = "FICA:"
        '
        'lblGrossPayTitle
        '
        Me.lblGrossPayTitle.Location = New System.Drawing.Point(31, 32)
        Me.lblGrossPayTitle.Name = "lblGrossPayTitle"
        Me.lblGrossPayTitle.Size = New System.Drawing.Size(154, 21)
        Me.lblGrossPayTitle.TabIndex = 0
        Me.lblGrossPayTitle.Text = "Gross Pay:"
        '
        'grpActions
        '
        Me.grpActions.Controls.Add(Me.btnExit)
        Me.grpActions.Controls.Add(Me.btnClear)
        Me.grpActions.Controls.Add(Me.btnCalculate)
        Me.grpActions.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpActions.Location = New System.Drawing.Point(12, 576)
        Me.grpActions.Name = "grpActions"
        Me.grpActions.Size = New System.Drawing.Size(433, 94)
        Me.grpActions.TabIndex = 17
        Me.grpActions.TabStop = False
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(297, 36)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(123, 39)
        Me.btnExit.TabIndex = 2
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(153, 36)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(123, 39)
        Me.btnClear.TabIndex = 1
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnCalculate
        '
        Me.btnCalculate.Location = New System.Drawing.Point(9, 36)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(123, 39)
        Me.btnCalculate.TabIndex = 0
        Me.btnCalculate.Text = "Calculate"
        Me.btnCalculate.UseVisualStyleBackColor = True
        '
        'frmHourly
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(462, 677)
        Me.Controls.Add(Me.grpActions)
        Me.Controls.Add(Me.grpOutputs)
        Me.Controls.Add(Me.grpInputs)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Name = "frmHourly"
        Me.Text = "Hourly Employee"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.grpInputs.ResumeLayout(False)
        Me.grpInputs.PerformLayout()
        Me.grpOutputs.ResumeLayout(False)
        Me.grpActions.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CalculateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents PayrollToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents grpInputs As GroupBox
    Friend WithEvents cboState As ComboBox
    Friend WithEvents txtPriorYearlyGross As TextBox
    Friend WithEvents txtHoursWorked As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents lblPriorYearlyGross As Label
    Friend WithEvents lblHoursWorked As Label
    Friend WithEvents lblState As Label
    Friend WithEvents lblLastName As Label
    Friend WithEvents lblFirstName As Label
    Friend WithEvents grpOutputs As GroupBox
    Friend WithEvents lblNetPay As Label
    Friend WithEvents lblFederalTax As Label
    Friend WithEvents lblStateTax As Label
    Friend WithEvents lblFICA As Label
    Friend WithEvents lblGrossPay As Label
    Friend WithEvents lblNetPayTitle As Label
    Friend WithEvents lblFederalTaxTitle As Label
    Friend WithEvents lblStateTaxTitle As Label
    Friend WithEvents lblFICATitle As Label
    Friend WithEvents lblGrossPayTitle As Label
    Friend WithEvents grpActions As GroupBox
    Friend WithEvents btnExit As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnCalculate As Button
    Friend WithEvents txtHourlyWage As TextBox
    Friend WithEvents lblHourlyWage As Label
End Class
