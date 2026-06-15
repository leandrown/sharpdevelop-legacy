'
' Created by SharpDevelop.
' User: LEANDRO VIEIRA
' Date: 24/4/2005
' Time: 23:31
'
' To change this template use Tools | Options | Coding | Edit Standard Headers.
'
Imports System
Imports System.Drawing
Imports System.Windows.Forms

Namespace Teste
    Public Class MainForm
        Inherits System.Windows.Forms.Form
        Private components As System.ComponentModel.IContainer
        Private toolBar1 As System.Windows.Forms.ToolBar
        Private toolTip1 As System.Windows.Forms.ToolTip
        Private dateTimePicker1 As System.Windows.Forms.DateTimePicker
        Private mnuFechar As System.Windows.Forms.MenuItem
        Private linkLabel1 As System.Windows.Forms.LinkLabel
        Private menuItem1 As System.Windows.Forms.MenuItem
        Private oleDbConnection1 As System.Data.OleDb.OleDbConnection
        Private cmdTeste As System.Windows.Forms.Button
        Private oleDbDataAdapter1 As System.Data.OleDb.OleDbDataAdapter
        Private menuItem3 As System.Windows.Forms.MenuItem
        Private menuItem2 As System.Windows.Forms.MenuItem
        Private dataGrid1 As System.Windows.Forms.DataGrid
        Private contextMenu1 As System.Windows.Forms.ContextMenu
        Private mnuDialogo As System.Windows.Forms.MenuItem
        Private toolBarButton2 As System.Windows.Forms.ToolBarButton
        Private toolBarButton3 As System.Windows.Forms.ToolBarButton
        Private toolBarButton1 As System.Windows.Forms.ToolBarButton
        Private label1 As System.Windows.Forms.Label
        Private toolBarButton4 As System.Windows.Forms.ToolBarButton
        Private mnuExecutar As System.Windows.Forms.MenuItem
        Private btnSair As System.Windows.Forms.Button
        Private imageList1 As System.Windows.Forms.ImageList

        Public Shared Sub Main()
            Dim fMainForm As New MainForm
            fMainForm.ShowDialog()
        End Sub

        Public Sub New()
            MyBase.New
            '
            ' The Me.InitializeComponent call is required for Windows Forms designer support.
            '
            Me.InitializeComponent()
            '
            ' TODO : Add constructor code after InitializeComponents
            '
        End Sub

#Region " Windows Forms Designer generated code "
        ' This method is required for Windows Forms designer support.
        ' Do not change the method contents inside the source code editor. The Forms designer might
        ' not be able to load this method if it was changed manually.
        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container
            Me.imageList1 = New System.Windows.Forms.ImageList(Me.components)
            Me.btnSair = New System.Windows.Forms.Button
            Me.mnuExecutar = New System.Windows.Forms.MenuItem
            Me.toolBarButton4 = New System.Windows.Forms.ToolBarButton
            Me.label1 = New System.Windows.Forms.Label
            Me.toolBarButton1 = New System.Windows.Forms.ToolBarButton
            Me.toolBarButton3 = New System.Windows.Forms.ToolBarButton
            Me.toolBarButton2 = New System.Windows.Forms.ToolBarButton
            Me.mnuDialogo = New System.Windows.Forms.MenuItem
            Me.contextMenu1 = New System.Windows.Forms.ContextMenu
            Me.dataGrid1 = New System.Windows.Forms.DataGrid
            Me.menuItem2 = New System.Windows.Forms.MenuItem
            Me.menuItem3 = New System.Windows.Forms.MenuItem
            Me.oleDbDataAdapter1 = New System.Data.OleDb.OleDbDataAdapter
            Me.cmdTeste = New System.Windows.Forms.Button
            Me.oleDbConnection1 = New System.Data.OleDb.OleDbConnection
            Me.menuItem1 = New System.Windows.Forms.MenuItem
            Me.linkLabel1 = New System.Windows.Forms.LinkLabel
            Me.mnuFechar = New System.Windows.Forms.MenuItem
            Me.dateTimePicker1 = New System.Windows.Forms.DateTimePicker
            Me.toolTip1 = New System.Windows.Forms.ToolTip(Me.components)
            Me.toolBar1 = New System.Windows.Forms.ToolBar
            CType(Me.dataGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'imageList1
            '
            Me.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth24Bit
            Me.imageList1.ImageSize = New System.Drawing.Size(16, 16)
            Me.imageList1.TransparentColor = System.Drawing.Color.Transparent
            '
            'btnSair
            '
            Me.btnSair.Anchor = System.Windows.Forms.AnchorStyles.None
            Me.btnSair.ContextMenu = Me.contextMenu1
            Me.btnSair.Dock = System.Windows.Forms.DockStyle.None
            Me.btnSair.Enabled = True
            Me.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Standard
            Me.btnSair.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.btnSair.ImageIndex = -1
            Me.btnSair.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.btnSair.Location = New System.Drawing.Point(100, 100)
            Me.btnSair.Name = "btnSair"
            Me.btnSair.RightToLeft = System.Windows.Forms.RightToLeft.No
            Me.btnSair.Size = New System.Drawing.Size(75, 23)
            Me.btnSair.TabIndex = 0
            Me.btnSair.Text = "Sair"
            Me.btnSair.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.btnSair.Visible = True
            '
            'mnuExecutar
            '
            Me.mnuExecutar.Enabled = True
            Me.mnuExecutar.Index = 1
            Me.mnuExecutar.Shortcut = System.Windows.Forms.Shortcut.None
            Me.mnuExecutar.ShowShortcut = True
            Me.mnuExecutar.Text = "Executar"
            Me.mnuExecutar.Visible = True
            '
            'toolBarButton4
            '
            Me.toolBarButton4.DropDownMenu = Me.contextMenu1
            Me.toolBarButton4.Enabled = True
            Me.toolBarButton4.ImageIndex = -1
            Me.toolBarButton4.Style = System.Windows.Forms.ToolBarButtonStyle.DropDownButton
            Me.toolBarButton4.Text = "Button4"
            Me.toolBarButton4.ToolTipText = ""
            Me.toolBarButton4.Visible = True
            '
            'label1
            '
            Me.label1.Anchor = System.Windows.Forms.AnchorStyles.None
            Me.label1.AutoSize = True
            Me.label1.Dock = System.Windows.Forms.DockStyle.None
            Me.label1.Enabled = True
            Me.label1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.label1.ImageIndex = -1
            Me.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.label1.Location = New System.Drawing.Point(10, 10)
            Me.label1.Name = "label1"
            Me.label1.RightToLeft = System.Windows.Forms.RightToLeft.No
            Me.label1.Size = New System.Drawing.Size(35, 13)
            Me.label1.TabIndex = 1
            Me.label1.Text = "Label"
            Me.label1.TextAlign = System.Drawing.ContentAlignment.TopLeft
            Me.label1.Visible = True
            '
            'toolBarButton1
            '
            Me.toolBarButton1.Enabled = True
            Me.toolBarButton1.ImageIndex = -1
            Me.toolBarButton1.Text = "Button1"
            Me.toolBarButton1.ToolTipText = ""
            Me.toolBarButton1.Visible = True
            '
            'toolBarButton3
            '
            Me.toolBarButton3.Enabled = True
            Me.toolBarButton3.ImageIndex = -1
            Me.toolBarButton3.Style = System.Windows.Forms.ToolBarButtonStyle.Separator
            Me.toolBarButton3.Text = ""
            Me.toolBarButton3.ToolTipText = ""
            Me.toolBarButton3.Visible = True
            '
            'toolBarButton2
            '
            Me.toolBarButton2.Enabled = True
            Me.toolBarButton2.ImageIndex = -1
            Me.toolBarButton2.Style = System.Windows.Forms.ToolBarButtonStyle.ToggleButton
            Me.toolBarButton2.Text = "Button2"
            Me.toolBarButton2.ToolTipText = ""
            Me.toolBarButton2.Visible = True
            '
            'mnuDialogo
            '
            Me.mnuDialogo.Enabled = True
            Me.mnuDialogo.Index = 0
            Me.mnuDialogo.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.menuItem1, Me.menuItem2})
            Me.mnuDialogo.Shortcut = System.Windows.Forms.Shortcut.None
            Me.mnuDialogo.ShowShortcut = True
            Me.mnuDialogo.Text = "Diálogo"
            Me.mnuDialogo.Visible = True
            '
            'contextMenu1
            '
            Me.contextMenu1.MenuItems.AddRange(New System.Windows.Forms.MenuItem() {Me.mnuDialogo, Me.mnuExecutar, Me.menuItem3, Me.mnuFechar})
            Me.contextMenu1.RightToLeft = System.Windows.Forms.RightToLeft.No
            '
            'dataGrid1
            '
            Me.dataGrid1.Anchor = System.Windows.Forms.AnchorStyles.None
            Me.dataGrid1.CaptionText = ""
            Me.dataGrid1.DataMember = ""
            Me.dataGrid1.Dock = System.Windows.Forms.DockStyle.None
            Me.dataGrid1.Enabled = True
            Me.dataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dataGrid1.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.dataGrid1.Location = New System.Drawing.Point(10, 50)
            Me.dataGrid1.Name = "dataGrid1"
            Me.dataGrid1.RightToLeft = System.Windows.Forms.RightToLeft.No
            Me.dataGrid1.Size = New System.Drawing.Size(300, 200)
            Me.dataGrid1.TabIndex = 2
            Me.dataGrid1.Visible = True
            '
            'menuItem2
            '
            Me.menuItem2.Enabled = True
            Me.menuItem2.Index = 1
            Me.menuItem2.Shortcut = System.Windows.Forms.Shortcut.None
            Me.menuItem2.ShowShortcut = True
            Me.menuItem2.Text = "Item 2"
            Me.menuItem2.Visible = True
            '
            'menuItem3
            '
            Me.menuItem3.Enabled = True
            Me.menuItem3.Index = 2
            Me.menuItem3.Shortcut = System.Windows.Forms.Shortcut.None
            Me.menuItem3.ShowShortcut = True
            Me.menuItem3.Text = "Item 3"
            Me.menuItem3.Visible = True
            '
            'cmdTeste
            '
            Me.cmdTeste.Anchor = System.Windows.Forms.AnchorStyles.None
            Me.cmdTeste.Dock = System.Windows.Forms.DockStyle.None
            Me.cmdTeste.Enabled = True
            Me.cmdTeste.FlatStyle = System.Windows.Forms.FlatStyle.Standard
            Me.cmdTeste.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.cmdTeste.ImageIndex = -1
            Me.cmdTeste.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.cmdTeste.Location = New System.Drawing.Point(200, 100)
            Me.cmdTeste.Name = "cmdTeste"
            Me.cmdTeste.RightToLeft = System.Windows.Forms.RightToLeft.No
            Me.cmdTeste.Size = New System.Drawing.Size(75, 23)
            Me.cmdTeste.TabIndex = 3
            Me.cmdTeste.Text = "Teste"
            Me.cmdTeste.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.cmdTeste.Visible = True
            AddHandler Me.cmdTeste.Click, AddressOf Me.cmdTesteClick
            '
            'menuItem1
            '
            Me.menuItem1.Enabled = True
            Me.menuItem1.Index = 0
            Me.menuItem1.Shortcut = System.Windows.Forms.Shortcut.None
            Me.menuItem1.ShowShortcut = True
            Me.menuItem1.Text = "Item 1"
            Me.menuItem1.Visible = True
            '
            'linkLabel1
            '
            Me.linkLabel1.Anchor = System.Windows.Forms.AnchorStyles.None
            Me.linkLabel1.AutoSize = True
            Me.linkLabel1.Dock = System.Windows.Forms.DockStyle.None
            Me.linkLabel1.Enabled = True
            Me.linkLabel1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.linkLabel1.ImageIndex = -1
            Me.linkLabel1.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.linkLabel1.LinkArea = New System.Windows.Forms.LinkArea(0, 0)
            Me.linkLabel1.Location = New System.Drawing.Point(10, 30)
            Me.linkLabel1.Name = "linkLabel1"
            Me.linkLabel1.RightToLeft = System.Windows.Forms.RightToLeft.No
            Me.linkLabel1.Size = New System.Drawing.Size(55, 13)
            Me.linkLabel1.TabIndex = 4
            Me.linkLabel1.TabStop = True
            Me.linkLabel1.Text = "LinkLabel"
            Me.linkLabel1.TextAlign = System.Drawing.ContentAlignment.TopLeft
            Me.linkLabel1.Visible = True
            '
            'mnuFechar
            '
            Me.mnuFechar.Enabled = True
            Me.mnuFechar.Index = 3
            Me.mnuFechar.Shortcut = System.Windows.Forms.Shortcut.None
            Me.mnuFechar.ShowShortcut = True
            Me.mnuFechar.Text = "Fechar"
            Me.mnuFechar.Visible = True
            AddHandler Me.mnuFechar.Click, AddressOf Me.mnuFecharClick
            '
            'dateTimePicker1
            '
            Me.dateTimePicker1.Anchor = System.Windows.Forms.AnchorStyles.None
            Me.dateTimePicker1.ContextMenu = Me.contextMenu1
            Me.dateTimePicker1.Dock = System.Windows.Forms.DockStyle.None
            Me.dateTimePicker1.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Left
            Me.dateTimePicker1.Enabled = True
            Me.dateTimePicker1.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.dateTimePicker1.Location = New System.Drawing.Point(320, 50)
            Me.dateTimePicker1.Name = "dateTimePicker1"
            Me.dateTimePicker1.RightToLeft = System.Windows.Forms.RightToLeft.No
            Me.dateTimePicker1.Size = New System.Drawing.Size(200, 20)
            Me.dateTimePicker1.TabIndex = 5
            Me.dateTimePicker1.Visible = True
            '
            'toolBar1
            '
            Me.toolBar1.AllowDrop = True
            Me.toolBar1.Anchor = System.Windows.Forms.AnchorStyles.Top
            Me.toolBar1.Appearance = System.Windows.Forms.ToolBarAppearance.Normal
            Me.toolBar1.AutoSize = False
            Me.toolBar1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
            Me.toolBar1.Buttons.AddRange(New System.Windows.Forms.ToolBarButton() {Me.toolBarButton1, Me.toolBarButton2, Me.toolBarButton3, Me.toolBarButton4})
            Me.toolBar1.ButtonSize = New System.Drawing.Size(16, 16)
            Me.toolBar1.Dock = System.Windows.Forms.DockStyle.Top
            Me.toolBar1.DropDownArrows = True
            Me.toolBar1.Enabled = True
            Me.toolBar1.ImageList = Me.imageList1
            Me.toolBar1.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.toolBar1.Location = New System.Drawing.Point(0, 0)
            Me.toolBar1.Name = "toolBar1"
            Me.toolBar1.RightToLeft = System.Windows.Forms.RightToLeft.No
            Me.toolBar1.ShowToolTips = True
            Me.toolBar1.Size = New System.Drawing.Size(584, 28)
            Me.toolBar1.TabIndex = 6
            Me.toolBar1.TextAlign = System.Windows.Forms.ToolBarTextAlign.Underneath
            Me.toolBar1.Visible = True
            Me.toolBar1.Wrappable = False
            AddHandler Me.toolBar1.ButtonDropDown, AddressOf Me.ToolBar1ButtonClick
            AddHandler Me.toolBar1.ButtonClick, AddressOf Me.ToolBar1ButtonClick
            '
            'MainForm
            '
            Me.AutoScaleBaseSize = New System.Drawing.Size(5, 13)
            Me.AutoScroll = False
            Me.AutoScrollMargin = New System.Drawing.Size(0, 0)
            Me.AutoScrollMinSize = New System.Drawing.Size(0, 0)
            Me.ClientSize = New System.Drawing.Size(584, 390)
            Me.Controls.Add(Me.linkLabel1)
            Me.Controls.Add(Me.label1)
            Me.Controls.Add(Me.dataGrid1)
            Me.Controls.Add(Me.btnSair)
            Me.Controls.Add(Me.toolBar1)
            Me.Controls.Add(Me.dateTimePicker1)
            Me.Controls.Add(Me.cmdTeste)
            Me.Enabled = True
            Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
            Me.ImeMode = System.Windows.Forms.ImeMode.NoControl
            Me.Location = New System.Drawing.Point(0, 0)
            Me.MaximumSize = New System.Drawing.Size(0, 0)
            Me.MinimumSize = New System.Drawing.Size(0, 0)
            Me.Name = "MainForm"
            Me.RightToLeft = System.Windows.Forms.RightToLeft.No
            Me.StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultLocation
            Me.Text = "Teste Application"
            AddHandler Load, AddressOf Me.MainFormLoad
            CType(Me.dataGrid1, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
        End Sub
#End Region

        Private Sub MainFormLoad(sender As System.Object, e As System.EventArgs)

        End Sub

        Private Sub cmdTesteClick(sender As System.Object, e As System.EventArgs)
            Me.Text = "Teste em C#"
            MessageBox.Show("Teste em VB .NET com o #develop", "Teste de aplicativo")
        End Sub

        Private Sub MnuSairClick(sender As System.Object, e As System.EventArgs)
            'Me.Close
            End
        End Sub

        Private Sub ToolBar1ButtonClick(sender As System.Object, e As System.Windows.Forms.ToolBarButtonClickEventArgs)

        End Sub

        Private Sub btnSairClick(sender As System.Object, e As System.EventArgs)
            End
        End Sub

        Private Sub mnuFecharClick(sender As System.Object, e As System.EventArgs)
            Me.Close()
        End Sub
    End Class
End Namespace
