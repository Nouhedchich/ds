<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPressing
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
        components = New ComponentModel.Container()
        GridPressing = New DataGridView()
        Vetement = New DataGridViewTextBoxColumn()
        TypedeNettoyage = New DataGridViewTextBoxColumn()
        Supplements = New DataGridViewTextBoxColumn()
        NbreArticle = New DataGridViewTextBoxColumn()
        TxtNbrArticle = New NumericUpDown()
        GrSupplements = New GroupBox()
        ChkAntiTache = New CheckBox()
        CheckBox1 = New CheckBox()
        GrTypeNettoyage = New GroupBox()
        RdRepassage = New RadioButton()
        RdSec = New RadioButton()
        RdLavage = New RadioButton()
        GrTypeVet = New GroupBox()
        RdChemise = New RadioButton()
        RdRobe = New RadioButton()
        RdPantalon = New RadioButton()
        Label1 = New Label()
        BtnAjouter = New Button()
        BtnAnnuler = New Button()
        ErrorProvider1 = New ErrorProvider(components)
        CType(GridPressing, ComponentModel.ISupportInitialize).BeginInit()
        CType(TxtNbrArticle, ComponentModel.ISupportInitialize).BeginInit()
        GrSupplements.SuspendLayout()
        GrTypeNettoyage.SuspendLayout()
        GrTypeVet.SuspendLayout()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GridPressing
        ' 
        GridPressing.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        GridPressing.Columns.AddRange(New DataGridViewColumn() {Vetement, TypedeNettoyage, Supplements, NbreArticle})
        GridPressing.Location = New Point(457, 109)
        GridPressing.Name = "GridPressing"
        GridPressing.RowHeadersWidth = 51
        GridPressing.Size = New Size(658, 296)
        GridPressing.TabIndex = 9
        ' 
        ' Vetement
        ' 
        Vetement.HeaderText = "Vetement"
        Vetement.MinimumWidth = 6
        Vetement.Name = "Vetement"
        Vetement.Width = 125
        ' 
        ' TypedeNettoyage
        ' 
        TypedeNettoyage.HeaderText = "Type de Nettoyage"
        TypedeNettoyage.MinimumWidth = 6
        TypedeNettoyage.Name = "TypedeNettoyage"
        TypedeNettoyage.Width = 125
        ' 
        ' Supplements
        ' 
        Supplements.HeaderText = "Suppléments"
        Supplements.MinimumWidth = 6
        Supplements.Name = "Supplements"
        Supplements.Width = 125
        ' 
        ' NbreArticle
        ' 
        NbreArticle.HeaderText = "Nombre d'article"
        NbreArticle.MinimumWidth = 6
        NbreArticle.Name = "NbreArticle"
        NbreArticle.Width = 125
        ' 
        ' TxtNbrArticle
        ' 
        TxtNbrArticle.Location = New Point(457, 58)
        TxtNbrArticle.Name = "TxtNbrArticle"
        TxtNbrArticle.Size = New Size(150, 27)
        TxtNbrArticle.TabIndex = 8
        ' 
        ' GrSupplements
        ' 
        GrSupplements.Controls.Add(ChkAntiTache)
        GrSupplements.Controls.Add(CheckBox1)
        GrSupplements.Location = New Point(32, 320)
        GrSupplements.Name = "GrSupplements"
        GrSupplements.Size = New Size(317, 85)
        GrSupplements.TabIndex = 7
        GrSupplements.TabStop = False
        GrSupplements.Text = "Suppléments"
        ' 
        ' ChkAntiTache
        ' 
        ChkAntiTache.AutoSize = True
        ChkAntiTache.Location = New Point(173, 37)
        ChkAntiTache.Name = "ChkAntiTache"
        ChkAntiTache.Size = New Size(99, 24)
        ChkAntiTache.TabIndex = 4
        ChkAntiTache.Text = "Anti Tache"
        ChkAntiTache.UseVisualStyleBackColor = True
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Location = New Point(30, 37)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(110, 24)
        CheckBox1.TabIndex = 3
        CheckBox1.Text = "Défroissage"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' GrTypeNettoyage
        ' 
        GrTypeNettoyage.Controls.Add(RdRepassage)
        GrTypeNettoyage.Controls.Add(RdSec)
        GrTypeNettoyage.Controls.Add(RdLavage)
        GrTypeNettoyage.Location = New Point(32, 178)
        GrTypeNettoyage.Name = "GrTypeNettoyage"
        GrTypeNettoyage.Size = New Size(317, 125)
        GrTypeNettoyage.TabIndex = 6
        GrTypeNettoyage.TabStop = False
        GrTypeNettoyage.Text = "Type de Nettoyage"
        ' 
        ' RdRepassage
        ' 
        RdRepassage.AutoSize = True
        RdRepassage.Location = New Point(22, 86)
        RdRepassage.Name = "RdRepassage"
        RdRepassage.Size = New Size(101, 24)
        RdRepassage.TabIndex = 3
        RdRepassage.TabStop = True
        RdRepassage.Text = "Repassage"
        RdRepassage.UseVisualStyleBackColor = True
        ' 
        ' RdSec
        ' 
        RdSec.AutoSize = True
        RdSec.Location = New Point(22, 26)
        RdSec.Name = "RdSec"
        RdSec.Size = New Size(137, 24)
        RdSec.TabIndex = 1
        RdSec.TabStop = True
        RdSec.Text = "Nettoyage à sec"
        RdSec.UseVisualStyleBackColor = True
        ' 
        ' RdLavage
        ' 
        RdLavage.AutoSize = True
        RdLavage.Location = New Point(22, 56)
        RdLavage.Name = "RdLavage"
        RdLavage.Size = New Size(77, 24)
        RdLavage.TabIndex = 2
        RdLavage.TabStop = True
        RdLavage.Text = "Lavage"
        RdLavage.UseVisualStyleBackColor = True
        ' 
        ' GrTypeVet
        ' 
        GrTypeVet.Controls.Add(RdChemise)
        GrTypeVet.Controls.Add(RdRobe)
        GrTypeVet.Controls.Add(RdPantalon)
        GrTypeVet.Location = New Point(32, 32)
        GrTypeVet.Name = "GrTypeVet"
        GrTypeVet.Size = New Size(317, 125)
        GrTypeVet.TabIndex = 5
        GrTypeVet.TabStop = False
        GrTypeVet.Text = "Choisir Vetement"
        ' 
        ' RdChemise
        ' 
        RdChemise.AutoSize = True
        RdChemise.Location = New Point(22, 86)
        RdChemise.Name = "RdChemise"
        RdChemise.Size = New Size(86, 24)
        RdChemise.TabIndex = 3
        RdChemise.TabStop = True
        RdChemise.Text = "Chemise"
        RdChemise.UseVisualStyleBackColor = True
        ' 
        ' RdRobe
        ' 
        RdRobe.AutoSize = True
        RdRobe.Location = New Point(22, 26)
        RdRobe.Name = "RdRobe"
        RdRobe.Size = New Size(65, 24)
        RdRobe.TabIndex = 1
        RdRobe.TabStop = True
        RdRobe.Text = "Robe"
        RdRobe.UseVisualStyleBackColor = True
        ' 
        ' RdPantalon
        ' 
        RdPantalon.AutoSize = True
        RdPantalon.Location = New Point(22, 56)
        RdPantalon.Name = "RdPantalon"
        RdPantalon.Size = New Size(87, 24)
        RdPantalon.TabIndex = 2
        RdPantalon.TabStop = True
        RdPantalon.Text = "Pantalon"
        RdPantalon.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(468, 32)
        Label1.Name = "Label1"
        Label1.Size = New Size(121, 20)
        Label1.TabIndex = 10
        Label1.Text = "Nombre d'article"
        ' 
        ' BtnAjouter
        ' 
        BtnAjouter.Location = New Point(721, 53)
        BtnAjouter.Name = "BtnAjouter"
        BtnAjouter.Size = New Size(94, 29)
        BtnAjouter.TabIndex = 11
        BtnAjouter.Text = "Ajouter"
        BtnAjouter.UseVisualStyleBackColor = True
        ' 
        ' BtnAnnuler
        ' 
        BtnAnnuler.Location = New Point(878, 53)
        BtnAnnuler.Name = "BtnAnnuler"
        BtnAnnuler.Size = New Size(94, 29)
        BtnAnnuler.TabIndex = 12
        BtnAnnuler.Text = "Annuler"
        BtnAnnuler.UseVisualStyleBackColor = True
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' FrmPressing
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1127, 439)
        Controls.Add(BtnAnnuler)
        Controls.Add(BtnAjouter)
        Controls.Add(Label1)
        Controls.Add(GridPressing)
        Controls.Add(TxtNbrArticle)
        Controls.Add(GrSupplements)
        Controls.Add(GrTypeNettoyage)
        Controls.Add(GrTypeVet)
        Name = "FrmPressing"
        Text = "Pressing"
        CType(GridPressing, ComponentModel.ISupportInitialize).EndInit()
        CType(TxtNbrArticle, ComponentModel.ISupportInitialize).EndInit()
        GrSupplements.ResumeLayout(False)
        GrSupplements.PerformLayout()
        GrTypeNettoyage.ResumeLayout(False)
        GrTypeNettoyage.PerformLayout()
        GrTypeVet.ResumeLayout(False)
        GrTypeVet.PerformLayout()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents GridPressing As DataGridView
    Friend WithEvents TxtNbrArticle As NumericUpDown
    Friend WithEvents GrSupplements As GroupBox
    Friend WithEvents ChkAntiTache As CheckBox
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents GrTypeNettoyage As GroupBox
    Friend WithEvents RdRepassage As RadioButton
    Friend WithEvents RdSec As RadioButton
    Friend WithEvents RdLavage As RadioButton
    Friend WithEvents GrTypeVet As GroupBox
    Friend WithEvents RdChemise As RadioButton
    Friend WithEvents RdRobe As RadioButton
    Friend WithEvents RdPantalon As RadioButton
    Friend WithEvents Vetement As DataGridViewTextBoxColumn
    Friend WithEvents TypedeNettoyage As DataGridViewTextBoxColumn
    Friend WithEvents Supplements As DataGridViewTextBoxColumn
    Friend WithEvents NbreArticle As DataGridViewTextBoxColumn
    Friend WithEvents Label1 As Label
    Friend WithEvents BtnAjouter As Button
    Friend WithEvents BtnAnnuler As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider

End Class
