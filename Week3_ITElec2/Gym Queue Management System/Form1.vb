Imports System.Text.RegularExpressions

Public Class Form1
    Private ReadOnly validNamePattern As New Regex("^[A-Za-z][A-Za-z '\-]{1,39}$")

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lstQueue.Items.Add("John")
        lstQueue.Items.Add("Maria")
        UpdateQueueCount()
        txtName.Select()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim visitorName As String = txtName.Text.Trim()

        If visitorName.Length = 0 Then
            ShowInputWarning("Please enter a visitor name before adding to the queue.")
            txtName.Select()
            Return
        End If

        If Not validNamePattern.IsMatch(visitorName) Then
            ShowInputWarning("Use 2–40 letters, spaces, apostrophes, or hyphens only.")
            txtName.SelectAll()
            Return
        End If

        For Each item As Object In lstQueue.Items
            If String.Equals(item.ToString(), visitorName, StringComparison.OrdinalIgnoreCase) Then
                ShowInputWarning("That visitor is already in the queue.")
                txtName.SelectAll()
                Return
            End If
        Next

        lstQueue.Items.Add(visitorName)
        txtName.Clear()
        UpdateQueueCount()
        SetStatus(visitorName & " was added to the queue.", False)
        txtName.Select()
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If lstQueue.SelectedIndex < 0 Then
            MessageBox.Show("Select a visitor from the queue before removing.", "No visitor selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
            SetStatus("Choose a visitor to remove.", True)
            lstQueue.Select()
            Return
        End If

        Dim selectedName As String = lstQueue.SelectedItem.ToString()
        Dim confirmation As DialogResult = MessageBox.Show(
            "Remove " & selectedName & " from the queue?",
            "Confirm removal",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2)

        If confirmation <> DialogResult.Yes Then
            SetStatus("Removal canceled. The queue is unchanged.", False)
            Return
        End If

        lstQueue.Items.RemoveAt(lstQueue.SelectedIndex)
        UpdateQueueCount()
        SetStatus(selectedName & " was removed from the queue.", False)
    End Sub

    Private Sub UpdateQueueCount()
        lblCount.Text = lstQueue.Items.Count.ToString() & " visitor(s)"
    End Sub

    Private Sub ShowInputWarning(message As String)
        MessageBox.Show(message, "Check visitor name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        SetStatus("Input needs attention.", True)
    End Sub

    Private Sub SetStatus(message As String, isWarning As Boolean)
        lblStatus.Text = message
        lblStatus.ForeColor = If(isWarning, Color.FromArgb(175, 65, 55), Color.FromArgb(35, 120, 75))
    End Sub
End Class
