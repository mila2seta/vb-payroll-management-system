<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.btnSalaried = New System.Windows.Forms.Button()
        Me.btnHourly = New System.Windows.Forms.Button()
        Me.btnShowTotals = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.mnuPayroll = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuSalaried = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuHourly = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuShowTotals = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnSalaried
        '
        Me.btnSalaried.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalaried.Location = New System.Drawing.Point(91, 68)
        Me.btnSalaried.Name = "btnSalaried"
        Me.btnSalaried.Size = New System.Drawing.Size(217, 57)
        Me.btnSalaried.TabIndex = 1
        Me.btnSalaried.Text = "Salaried Employee"
        Me.btnSalaried.UseVisualStyleBackColor = True
        '
        'btnHourly
        '
        Me.btnHourly.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHourly.Location = New System.Drawing.Point(91, 148)
        Me.btnHourly.Name = "btnHourly"
        Me.btnHourly.Size = New System.Drawing.Size(217, 57)
        Me.btnHourly.TabIndex = 2
        Me.btnHourly.Text = "Hourly Employee"
        Me.btnHourly.UseVisualStyleBackColor = True
        '
        'btnShowTotals
        '
        Me.btnShowTotals.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowTotals.Location = New System.Drawing.Point(91, 231)
        Me.btnShowTotals.Name = "btnShowTotals"
        Me.btnShowTotals.Size = New System.Drawing.Size(217, 57)
        Me.btnShowTotals.TabIndex = 3
        Me.btnShowTotals.Text = "Show Daily Totals"
        Me.btnShowTotals.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(110, 340)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(173, 52)
        Me.btnExit.TabIndex = 4
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuPayroll, Me.ExitToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(399, 30)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'mnuPayroll
        '
        Me.mnuPayroll.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuSalaried, Me.mnuHourly, Me.mnuShowTotals})
        Me.mnuPayroll.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.mnuPayroll.Name = "mnuPayroll"
        Me.mnuPayroll.Size = New System.Drawing.Size(67, 24)
        Me.mnuPayroll.Text = "Payroll"
        '
        'mnuSalaried
        '
        Me.mnuSalaried.Name = "mnuSalaried"
        Me.mnuSalaried.Size = New System.Drawing.Size(224, 26)
        Me.mnuSalaried.Text = "Salaried Employee"
        '
        'mnuHourly
        '
        Me.mnuHourly.Name = "mnuHourly"
        Me.mnuHourly.Size = New System.Drawing.Size(224, 26)
        Me.mnuHourly.Text = "Hourly Employee"
        '
        'mnuShowTotals
        '
        Me.mnuShowTotals.Name = "mnuShowTotals"
        Me.mnuShowTotals.Size = New System.Drawing.Size(224, 26)
        Me.mnuShowTotals.Text = "Show Daily Totals"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(47, 24)
        Me.ExitToolStripMenuItem.Text = "Exit"
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(399, 440)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnShowTotals)
        Me.Controls.Add(Me.btnHourly)
        Me.Controls.Add(Me.btnSalaried)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "frmMain"
        Me.Text = "Payroll System"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnSalaried As Button
    Friend WithEvents btnHourly As Button
    Friend WithEvents btnShowTotals As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents mnuPayroll As ToolStripMenuItem
    Friend WithEvents mnuSalaried As ToolStripMenuItem
    Friend WithEvents mnuHourly As ToolStripMenuItem
    Friend WithEvents mnuShowTotals As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
End Class
