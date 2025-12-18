Public Class Form1
    Private errorProvider As New ErrorProvider
    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        Dim nom As String
        Dim prenom As String
        Dim age As Integer
        Dim valide As Boolean = True
        If String.IsNullOrWhiteSpace(txtNom.Text) Then
            errorProvider.SetError(txtNom, "ce champ et obligatoire")
            valide = False
        ElseIf Not txtNom.Text.Trim().All(Function(c) Char.IsLetter(c) OrElse Char.IsWhiteSpace(c)) Then
            errorProvider.SetError(txtNom, "doit etre des alphapet")
            valide = False

        Else
            errorProvider.SetError(txtNom, "")
            nom = txtNom.Text
        End If

        If String.IsNullOrWhiteSpace(txtPrenom.Text) Then
            errorProvider.SetError(txtPrenom, "ce champs est obligatoire")
            valide = False
        ElseIf Not txtPrenom.Text.Trim().All(Function(c) Char.IsLetter(c) OrElse Char.IsWhiteSpace(c)) Then
            errorProvider.SetError(txtPrenom, "doit etre DescriptionAttribute alphapet")
            valide = False
        Else
            errorProvider.SetError(txtPrenom, "")
            prenom = txtPrenom.Text
        End If

        If String.IsNullOrWhiteSpace(txtAge.Text) Then
            errorProvider.SetError(txtAge, "ce champ et obligatoire")
            valide = False
        ElseIf Not Integer.TryParse(txtAge.Text, age) Then
            errorProvider.SetError(txtAge, "doit etre un entier entre 10 et 100")
            valide = False

        ElseIf age > 100 Or age < 10 Then
            errorProvider.SetError(txtAge, "entre 10 et 100")
            valide = False
        Else
            errorProvider.SetError(txtAge, "")
        End If


        If valide Then
            ajouter(nom, prenom, age)
            dgvListe.Rows.Add(nom, prenom, age)
            txtNom.Clear()
            txtPrenom.Clear()
            txtAge.Value = 0
        End If
    End Sub
    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click
        txtNom.Clear()
        txtPrenom.Clear()
        txtAge.Value = 0
    End Sub
End Class
