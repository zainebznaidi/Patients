Module Patients
    Public Structure Patient
        Dim nom As String
        Dim prenom As String
        Dim age As Integer
    End Structure
    Public listePatients As New List(Of Patient)
    Public Function exsiste(nom As String, prenom As String) As Boolean
        For Each x In listePatients
            If x.nom = nom AndAlso x.prenom = prenom Then
                Return True
            End If
        Next
    End Function
    Public Sub ajouter(nom As String, prenom As String, age As Integer)
        If Not exsiste(nom, prenom) Then
            Dim y As Patient
            y.nom = nom
            y.prenom = prenom
            y.age = age
            listePatients.Add(y)
        Else
            MessageBox.Show("le patient deja exsiste", "erreur")
        End If
    End Sub
End Module
