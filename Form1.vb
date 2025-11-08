Public Class Form1
    Dim prix As Integer
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        listboisson.Items.Add("café")
        listboisson.Items.Add("jus d'orange")
        listboisson.Items.Add("eau minirale")
        listboisson.Items.Add("citronnade")
    End Sub

    Private Sub btncommander_click(sender As Object, e As EventArgs) Handles btncommander.Click
        Dim commande As String
        If pizza.Checked Then
            commande = "pizza"
            prix = 10
        ElseIf burger.checked Then
            commande = "burger"
            prix = 8
        Else
            commande = "pates"
            prix = 15
        End If
        For Each ctrl In grpsupplément.Controls
            If ctrl.Checked Then
                commande = commande + " " + ctrl.Text
                If ctrl.Text = "fromage " Then
                    prix = prix + 2
                ElseIf ctrl.Text = "frites" Then
                    prix = prix + 2
                ElseIf ctrl.Text = "dessert " Then
                    prix = prix + 4

                End If
            End If
        Next
        commande = commande & " " & listboisson.SelectedItem
        prix = prix + 10
        LblAfficher.Text = commande & "total :" & prix
    End Sub
End Class


