<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        txtNom = New TextBox()
        txtPrenom = New TextBox()
        btnAjouter = New Button()
        btnAnnuler = New Button()
        dgvListe = New DataGridView()
        Nom = New DataGridViewTextBoxColumn()
        Prénom = New DataGridViewTextBoxColumn()
        Age = New DataGridViewTextBoxColumn()
        txtAge = New NumericUpDown()
        CType(dgvListe, ComponentModel.ISupportInitialize).BeginInit()
        CType(txtAge, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(532, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(112, 15)
        Label1.TabIndex = 0
        Label1.Text = "Ajouter des patients"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(42, 69)
        Label2.Name = "Label2"
        Label2.Size = New Size(34, 15)
        Label2.TabIndex = 1
        Label2.Text = "Nom"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(42, 122)
        Label3.Name = "Label3"
        Label3.Size = New Size(49, 15)
        Label3.TabIndex = 2
        Label3.Text = "Prénom"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(42, 190)
        Label4.Name = "Label4"
        Label4.Size = New Size(28, 15)
        Label4.TabIndex = 3
        Label4.Text = "Age"
        ' 
        ' txtNom
        ' 
        txtNom.Location = New Point(130, 61)
        txtNom.Name = "txtNom"
        txtNom.Size = New Size(100, 23)
        txtNom.TabIndex = 4
        ' 
        ' txtPrenom
        ' 
        txtPrenom.Location = New Point(130, 114)
        txtPrenom.Name = "txtPrenom"
        txtPrenom.Size = New Size(100, 23)
        txtPrenom.TabIndex = 5
        ' 
        ' btnAjouter
        ' 
        btnAjouter.Location = New Point(102, 241)
        btnAjouter.Name = "btnAjouter"
        btnAjouter.Size = New Size(75, 23)
        btnAjouter.TabIndex = 6
        btnAjouter.Text = "Ajouter"
        btnAjouter.UseVisualStyleBackColor = True
        ' 
        ' btnAnnuler
        ' 
        btnAnnuler.Location = New Point(231, 241)
        btnAnnuler.Name = "btnAnnuler"
        btnAnnuler.Size = New Size(75, 23)
        btnAnnuler.TabIndex = 7
        btnAnnuler.Text = "Annuler"
        btnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' dgvListe
        ' 
        dgvListe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvListe.Columns.AddRange(New DataGridViewColumn() {Nom, Prénom, Age})
        dgvListe.Location = New Point(415, 79)
        dgvListe.Name = "dgvListe"
        dgvListe.Size = New Size(343, 150)
        dgvListe.TabIndex = 8
        ' 
        ' Nom
        ' 
        Nom.HeaderText = "Nom"
        Nom.Name = "Nom"
        ' 
        ' Prénom
        ' 
        Prénom.HeaderText = "Prénom"
        Prénom.Name = "Prénom"
        ' 
        ' Age
        ' 
        Age.HeaderText = "Age"
        Age.Name = "Age"
        ' 
        ' txtAge
        ' 
        txtAge.Location = New Point(130, 182)
        txtAge.Name = "txtAge"
        txtAge.Size = New Size(120, 23)
        txtAge.TabIndex = 9
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(txtAge)
        Controls.Add(dgvListe)
        Controls.Add(btnAnnuler)
        Controls.Add(btnAjouter)
        Controls.Add(txtPrenom)
        Controls.Add(txtNom)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        CType(dgvListe, ComponentModel.ISupportInitialize).EndInit()
        CType(txtAge, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtNom As TextBox
    Friend WithEvents txtPrenom As TextBox
    Friend WithEvents btnAjouter As Button
    Friend WithEvents btnAnnuler As Button
    Friend WithEvents dgvListe As DataGridView
    Friend WithEvents Nom As DataGridViewTextBoxColumn
    Friend WithEvents Prénom As DataGridViewTextBoxColumn
    Friend WithEvents Age As DataGridViewTextBoxColumn
    Friend WithEvents txtAge As NumericUpDown

End Class
