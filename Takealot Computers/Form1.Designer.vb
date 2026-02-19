<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class form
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
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.txtSurname = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.checkComputer = New System.Windows.Forms.CheckBox()
        Me.checkMouse = New System.Windows.Forms.CheckBox()
        Me.checkKeyboard = New System.Windows.Forms.CheckBox()
        Me.checkMonitor = New System.Windows.Forms.CheckBox()
        Me.checkGraphics = New System.Windows.Forms.CheckBox()
        Me.lblOutput = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.pictureBack = New System.Windows.Forms.PictureBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.comboDDR = New System.Windows.Forms.ComboBox()
        Me.comboSSD = New System.Windows.Forms.ComboBox()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.checkPowerSupply = New System.Windows.Forms.CheckBox()
        Me.checkSpeackers = New System.Windows.Forms.CheckBox()
        Me.btnCalculate = New System.Windows.Forms.Button()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pictureBack, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtName
        '
        Me.txtName.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtName.Location = New System.Drawing.Point(189, 32)
        Me.txtName.Multiline = True
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(269, 40)
        Me.txtName.TabIndex = 1
        '
        'txtSurname
        '
        Me.txtSurname.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold)
        Me.txtSurname.Location = New System.Drawing.Point(189, 112)
        Me.txtSurname.Multiline = True
        Me.txtSurname.Name = "txtSurname"
        Me.txtSurname.Size = New System.Drawing.Size(269, 40)
        Me.txtSurname.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Black
        Me.Label1.Font = New System.Drawing.Font("OCR A Extended", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(29, 47)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(88, 23)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Name :"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Black
        Me.Label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label2.Font = New System.Drawing.Font("OCR A Extended", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(29, 127)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(127, 23)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Surname :"
        '
        'checkComputer
        '
        Me.checkComputer.BackColor = System.Drawing.Color.Black
        Me.checkComputer.Font = New System.Drawing.Font("OCR A Extended", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.checkComputer.ForeColor = System.Drawing.Color.White
        Me.checkComputer.Location = New System.Drawing.Point(33, 275)
        Me.checkComputer.Name = "checkComputer"
        Me.checkComputer.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.checkComputer.Size = New System.Drawing.Size(197, 47)
        Me.checkComputer.TabIndex = 5
        Me.checkComputer.Text = "Computer"
        Me.checkComputer.UseVisualStyleBackColor = True
        '
        'checkMouse
        '
        Me.checkMouse.BackColor = System.Drawing.Color.Black
        Me.checkMouse.Font = New System.Drawing.Font("OCR A Extended", 12.0!, System.Drawing.FontStyle.Bold)
        Me.checkMouse.ForeColor = System.Drawing.Color.White
        Me.checkMouse.Location = New System.Drawing.Point(33, 487)
        Me.checkMouse.Name = "checkMouse"
        Me.checkMouse.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.checkMouse.Size = New System.Drawing.Size(197, 47)
        Me.checkMouse.TabIndex = 7
        Me.checkMouse.Text = "Mouse"
        Me.checkMouse.UseVisualStyleBackColor = False
        '
        'checkKeyboard
        '
        Me.checkKeyboard.BackColor = System.Drawing.Color.Black
        Me.checkKeyboard.Font = New System.Drawing.Font("OCR A Extended", 12.0!, System.Drawing.FontStyle.Bold)
        Me.checkKeyboard.ForeColor = System.Drawing.Color.White
        Me.checkKeyboard.Location = New System.Drawing.Point(33, 434)
        Me.checkKeyboard.Name = "checkKeyboard"
        Me.checkKeyboard.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.checkKeyboard.Size = New System.Drawing.Size(197, 47)
        Me.checkKeyboard.TabIndex = 8
        Me.checkKeyboard.Text = "Keyboard"
        Me.checkKeyboard.UseVisualStyleBackColor = False
        '
        'checkMonitor
        '
        Me.checkMonitor.BackColor = System.Drawing.Color.Black
        Me.checkMonitor.Font = New System.Drawing.Font("OCR A Extended", 12.0!, System.Drawing.FontStyle.Bold)
        Me.checkMonitor.ForeColor = System.Drawing.Color.White
        Me.checkMonitor.Location = New System.Drawing.Point(33, 381)
        Me.checkMonitor.Name = "checkMonitor"
        Me.checkMonitor.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.checkMonitor.Size = New System.Drawing.Size(197, 47)
        Me.checkMonitor.TabIndex = 9
        Me.checkMonitor.Text = "Monitor"
        Me.checkMonitor.UseVisualStyleBackColor = False
        '
        'checkGraphics
        '
        Me.checkGraphics.BackColor = System.Drawing.Color.Black
        Me.checkGraphics.Font = New System.Drawing.Font("OCR A Extended", 12.0!, System.Drawing.FontStyle.Bold)
        Me.checkGraphics.ForeColor = System.Drawing.Color.White
        Me.checkGraphics.Location = New System.Drawing.Point(33, 328)
        Me.checkGraphics.Name = "checkGraphics"
        Me.checkGraphics.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.checkGraphics.Size = New System.Drawing.Size(237, 47)
        Me.checkGraphics.TabIndex = 10
        Me.checkGraphics.Text = "Graphics Card"
        Me.checkGraphics.UseVisualStyleBackColor = False
        '
        'lblOutput
        '
        Me.lblOutput.BackColor = System.Drawing.Color.Black
        Me.lblOutput.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblOutput.Font = New System.Drawing.Font("OCR A Extended", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOutput.ForeColor = System.Drawing.Color.White
        Me.lblOutput.Location = New System.Drawing.Point(347, 190)
        Me.lblOutput.Name = "lblOutput"
        Me.lblOutput.Padding = New System.Windows.Forms.Padding(15)
        Me.lblOutput.Size = New System.Drawing.Size(790, 523)
        Me.lblOutput.TabIndex = 11
        Me.lblOutput.Text = "YOUR QUOTATION WILL APPEAR HERE."
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Black
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.PictureBox1.Image = Global.Takealot_Computers.My.Resources.Resources.download
        Me.PictureBox1.Location = New System.Drawing.Point(624, 32)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(513, 134)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.PictureBox1.TabIndex = 12
        Me.PictureBox1.TabStop = False
        '
        'pictureBack
        '
        Me.pictureBack.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.pictureBack.Image = Global.Takealot_Computers.My.Resources.Resources.picture1
        Me.pictureBack.Location = New System.Drawing.Point(-2, -2)
        Me.pictureBack.Name = "pictureBack"
        Me.pictureBack.Size = New System.Drawing.Size(1153, 835)
        Me.pictureBack.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pictureBack.TabIndex = 0
        Me.pictureBack.TabStop = False
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label4.Font = New System.Drawing.Font("OCR A Extended", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(31, 172)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(259, 92)
        Me.Label4.TabIndex = 14
        Me.Label4.Text = "Please select what you would like to buy below."
        '
        'btnSave
        '
        Me.btnSave.AccessibleRole = System.Windows.Forms.AccessibleRole.Equation
        Me.btnSave.Enabled = False
        Me.btnSave.Font = New System.Drawing.Font("OCR A Extended", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Location = New System.Drawing.Point(545, 730)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(138, 47)
        Me.btnSave.TabIndex = 15
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Black
        Me.Label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label3.Font = New System.Drawing.Font("OCR A Extended", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(29, 665)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(156, 48)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "Addtional DDR3"
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.Black
        Me.Label5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Label5.Font = New System.Drawing.Font("OCR A Extended", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(29, 729)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(156, 48)
        Me.Label5.TabIndex = 17
        Me.Label5.Text = "Addtional SSD"
        '
        'comboDDR
        '
        Me.comboDDR.FormattingEnabled = True
        Me.comboDDR.Items.AddRange(New Object() {"1", "2", "3", "4"})
        Me.comboDDR.Location = New System.Drawing.Point(209, 689)
        Me.comboDDR.Name = "comboDDR"
        Me.comboDDR.Size = New System.Drawing.Size(81, 24)
        Me.comboDDR.TabIndex = 18
        Me.comboDDR.Text = "0"
        '
        'comboSSD
        '
        Me.comboSSD.FormattingEnabled = True
        Me.comboSSD.Items.AddRange(New Object() {"1", "2", "3", "4"})
        Me.comboSSD.Location = New System.Drawing.Point(209, 743)
        Me.comboSSD.Name = "comboSSD"
        Me.comboSSD.Size = New System.Drawing.Size(81, 24)
        Me.comboSSD.TabIndex = 19
        Me.comboSSD.Text = "0"
        '
        'btnClear
        '
        Me.btnClear.AccessibleRole = System.Windows.Forms.AccessibleRole.Equation
        Me.btnClear.Font = New System.Drawing.Font("OCR A Extended", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.Location = New System.Drawing.Point(768, 730)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(138, 47)
        Me.btnClear.TabIndex = 20
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.AccessibleRole = System.Windows.Forms.AccessibleRole.Equation
        Me.btnExit.Font = New System.Drawing.Font("OCR A Extended", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(999, 730)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(138, 47)
        Me.btnExit.TabIndex = 21
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'checkPowerSupply
        '
        Me.checkPowerSupply.BackColor = System.Drawing.Color.Black
        Me.checkPowerSupply.Font = New System.Drawing.Font("OCR A Extended", 12.0!, System.Drawing.FontStyle.Bold)
        Me.checkPowerSupply.ForeColor = System.Drawing.Color.White
        Me.checkPowerSupply.Location = New System.Drawing.Point(33, 540)
        Me.checkPowerSupply.Name = "checkPowerSupply"
        Me.checkPowerSupply.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.checkPowerSupply.Size = New System.Drawing.Size(237, 47)
        Me.checkPowerSupply.TabIndex = 22
        Me.checkPowerSupply.Text = "Power Supply"
        Me.checkPowerSupply.UseVisualStyleBackColor = False
        '
        'checkSpeackers
        '
        Me.checkSpeackers.BackColor = System.Drawing.Color.Black
        Me.checkSpeackers.Font = New System.Drawing.Font("OCR A Extended", 12.0!, System.Drawing.FontStyle.Bold)
        Me.checkSpeackers.ForeColor = System.Drawing.Color.White
        Me.checkSpeackers.Location = New System.Drawing.Point(33, 593)
        Me.checkSpeackers.Name = "checkSpeackers"
        Me.checkSpeackers.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.checkSpeackers.Size = New System.Drawing.Size(197, 47)
        Me.checkSpeackers.TabIndex = 23
        Me.checkSpeackers.Text = "Speakers"
        Me.checkSpeackers.UseVisualStyleBackColor = False
        '
        'btnCalculate
        '
        Me.btnCalculate.AccessibleRole = System.Windows.Forms.AccessibleRole.Equation
        Me.btnCalculate.Font = New System.Drawing.Font("OCR A Extended", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCalculate.Location = New System.Drawing.Point(347, 730)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(138, 47)
        Me.btnCalculate.TabIndex = 24
        Me.btnCalculate.Text = "Calculate"
        Me.btnCalculate.UseVisualStyleBackColor = True
        '
        'form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1149, 796)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.checkSpeackers)
        Me.Controls.Add(Me.checkPowerSupply)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.comboSSD)
        Me.Controls.Add(Me.comboDDR)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblOutput)
        Me.Controls.Add(Me.checkGraphics)
        Me.Controls.Add(Me.checkMonitor)
        Me.Controls.Add(Me.checkKeyboard)
        Me.Controls.Add(Me.checkMouse)
        Me.Controls.Add(Me.checkComputer)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtSurname)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.pictureBack)
        Me.Name = "form"
        Me.Text = "Form1"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pictureBack, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pictureBack As PictureBox
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtSurname As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents checkComputer As CheckBox
    Friend WithEvents checkMouse As CheckBox
    Friend WithEvents checkKeyboard As CheckBox
    Friend WithEvents checkMonitor As CheckBox
    Friend WithEvents checkGraphics As CheckBox
    Friend WithEvents lblOutput As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents comboDDR As ComboBox
    Friend WithEvents comboSSD As ComboBox
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents checkPowerSupply As CheckBox
    Friend WithEvents checkSpeackers As CheckBox
    Friend WithEvents btnCalculate As Button
End Class
