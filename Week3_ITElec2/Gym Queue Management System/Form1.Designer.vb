<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        components = New System.ComponentModel.Container()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.grpAdd = New System.Windows.Forms.GroupBox()
        Me.lblHint = New System.Windows.Forms.Label()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblName = New System.Windows.Forms.Label()
        Me.grpQueue = New System.Windows.Forms.GroupBox()
        Me.lblQueueHint = New System.Windows.Forms.Label()
        Me.btnRemove = New System.Windows.Forms.Button()
        Me.lstQueue = New System.Windows.Forms.ListBox()
        Me.lblStatusCaption = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblCount = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        Me.grpAdd.SuspendLayout()
        Me.grpQueue.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(35, 72, 105)
        Me.pnlHeader.Controls.Add(Me.lblSubtitle)
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(760, 92)
        Me.pnlHeader.TabIndex = 0
        '
        'lblSubtitle
        '
        Me.lblSubtitle.AutoSize = True
        Me.lblSubtitle.ForeColor = System.Drawing.Color.WhiteSmoke
        Me.lblSubtitle.Location = New System.Drawing.Point(28, 54)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(383, 17)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "Add visitors, manage the line, and keep everyone informed."
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(24, 14)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(266, 32)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Gym Queue Prototype"
        '
        'grpAdd
        '
        Me.grpAdd.Controls.Add(Me.lblHint)
        Me.grpAdd.Controls.Add(Me.btnAdd)
        Me.grpAdd.Controls.Add(Me.txtName)
        Me.grpAdd.Controls.Add(Me.lblName)
        Me.grpAdd.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.grpAdd.Location = New System.Drawing.Point(28, 116)
        Me.grpAdd.Name = "grpAdd"
        Me.grpAdd.Size = New System.Drawing.Size(704, 142)
        Me.grpAdd.TabIndex = 1
        Me.grpAdd.TabStop = False
        Me.grpAdd.Text = "Add to queue"
        '
        'lblHint
        '
        Me.lblHint.AutoSize = True
        Me.lblHint.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblHint.ForeColor = System.Drawing.Color.DimGray
        Me.lblHint.Location = New System.Drawing.Point(25, 92)
        Me.lblHint.Name = "lblHint"
        Me.lblHint.Size = New System.Drawing.Size(347, 15)
        Me.lblHint.TabIndex = 3
        Me.lblHint.Text = "Use letters, spaces, apostrophes, or hyphens (2-40 characters)."
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.FromArgb(35, 120, 75)
        Me.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdd.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdd.ForeColor = System.Drawing.Color.White
        Me.btnAdd.Location = New System.Drawing.Point(522, 49)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(145, 36)
        Me.btnAdd.TabIndex = 2
        Me.btnAdd.Text = "Add visitor"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'txtName
        '
        Me.txtName.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtName.Location = New System.Drawing.Point(25, 51)
        Me.txtName.MaxLength = 40
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(470, 27)
        Me.txtName.TabIndex = 1
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblName.Location = New System.Drawing.Point(25, 30)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(104, 19)
        Me.lblName.TabIndex = 0
        Me.lblName.Text = "Visitor name *"
        '
        'grpQueue
        '
        Me.grpQueue.Controls.Add(Me.lblQueueHint)
        Me.grpQueue.Controls.Add(Me.btnRemove)
        Me.grpQueue.Controls.Add(Me.lstQueue)
        Me.grpQueue.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.grpQueue.Location = New System.Drawing.Point(28, 278)
        Me.grpQueue.Name = "grpQueue"
        Me.grpQueue.Size = New System.Drawing.Size(704, 236)
        Me.grpQueue.TabIndex = 2
        Me.grpQueue.TabStop = False
        Me.grpQueue.Text = "Current queue"
        '
        'lblQueueHint
        '
        Me.lblQueueHint.AutoSize = True
        Me.lblQueueHint.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblQueueHint.ForeColor = System.Drawing.Color.DimGray
        Me.lblQueueHint.Location = New System.Drawing.Point(25, 205)
        Me.lblQueueHint.Name = "lblQueueHint"
        Me.lblQueueHint.Size = New System.Drawing.Size(247, 15)
        Me.lblQueueHint.TabIndex = 2
        Me.lblQueueHint.Text = "Select a visitor before choosing Remove."
        '
        'btnRemove
        '
        Me.btnRemove.BackColor = System.Drawing.Color.FromArgb(175, 65, 55)
        Me.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRemove.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnRemove.ForeColor = System.Drawing.Color.White
        Me.btnRemove.Location = New System.Drawing.Point(522, 183)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(145, 36)
        Me.btnRemove.TabIndex = 4
        Me.btnRemove.Text = "Remove selected"
        Me.btnRemove.UseVisualStyleBackColor = False
        '
        'lstQueue
        '
        Me.lstQueue.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.lstQueue.FormattingEnabled = True
        Me.lstQueue.ItemHeight = 20
        Me.lstQueue.Location = New System.Drawing.Point(25, 32)
        Me.lstQueue.Name = "lstQueue"
        Me.lstQueue.Size = New System.Drawing.Size(642, 144)
        Me.lstQueue.TabIndex = 3
        '
        'lblStatusCaption
        '
        Me.lblStatusCaption.AutoSize = True
        Me.lblStatusCaption.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatusCaption.Location = New System.Drawing.Point(28, 538)
        Me.lblStatusCaption.Name = "lblStatusCaption"
        Me.lblStatusCaption.Size = New System.Drawing.Size(48, 15)
        Me.lblStatusCaption.TabIndex = 3
        Me.lblStatusCaption.Text = "Status:"
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(35, 72, 105)
        Me.lblStatus.Location = New System.Drawing.Point(82, 538)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(183, 15)
        Me.lblStatus.TabIndex = 4
        Me.lblStatus.Text = "Ready. Add a visitor to begin."
        '
        'lblCount
        '
        Me.lblCount.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCount.AutoSize = True
        Me.lblCount.ForeColor = System.Drawing.Color.DimGray
        Me.lblCount.Location = New System.Drawing.Point(638, 538)
        Me.lblCount.Name = "lblCount"
        Me.lblCount.Size = New System.Drawing.Size(94, 15)
        Me.lblCount.TabIndex = 5
        Me.lblCount.Text = "0 visitor(s)"
        '
        'Form1
        '
        Me.AcceptButton = Me.btnAdd
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(760, 580)
        Me.Controls.Add(Me.lblCount)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.lblStatusCaption)
        Me.Controls.Add(Me.grpQueue)
        Me.Controls.Add(Me.grpAdd)
        Me.Controls.Add(Me.pnlHeader)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.MinimumSize = New System.Drawing.Size(700, 600)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Gym Queue Management System - Week 3 Prototype"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.grpAdd.ResumeLayout(False)
        Me.grpAdd.PerformLayout()
        Me.grpQueue.ResumeLayout(False)
        Me.grpQueue.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents grpAdd As GroupBox
    Friend WithEvents lblName As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents lblHint As Label
    Friend WithEvents grpQueue As GroupBox
    Friend WithEvents lstQueue As ListBox
    Friend WithEvents btnRemove As Button
    Friend WithEvents lblQueueHint As Label
    Friend WithEvents lblStatusCaption As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblCount As Label
End Class
