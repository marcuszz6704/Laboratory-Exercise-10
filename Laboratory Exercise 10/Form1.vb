Imports System.Globalization
Imports System.IO

Public Class Form1
    Dim filePath As String = "sample.txt"

    Private Sub NumericUpDown1_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown1.ValueChanged

    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox1.SelectedIndexChanged

    End Sub

    Private Sub Write_Click(sender As Object, e As EventArgs) Handles Write.Click

        Dim num As Integer = NumericUpDown1.Value
        ' numList.Add(num)
        Try
            Dim filePath As String = "sample.txt" ' File Location

            Using writer As New StreamWriter(filePath, True)

                writer.WriteLine(num)



            End Using

            MessageBox.Show("Data written successfully.", "Sucess", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub Read_Click(sender As Object, e As EventArgs) Handles Read.Click
        ListBox1.Items.Clear()

        Using reader As New StreamReader(filePath)
            Dim line As String
            line = reader.ReadLine()
            While (line IsNot Nothing)
                ListBox1.Items.Add(line)
                line = reader.ReadLine()
            End While
        End Using
    End Sub

    Private Sub Sort_Click(sender As Object, e As EventArgs) Handles Sort.Click
        ListBox1.Items.Clear()
        ' create list 
        ' read tapos ilagay sa list
        ' sort yung list
        Dim numList = New List(Of Integer)
        Dim sortedNumbers
        Using reader As New StreamReader(filePath)
            Dim line As String
            line = reader.ReadLine()
            While (line IsNot Nothing)
                ListBox1.Items.Add(line)
                line = reader.ReadLine()
                numList.Add(line)
            End While
        End Using
        sortedNumbers = numList.OrderBy(Function(n) n)
        Using writer As New StreamWriter(filePath)
            For Each numbers In sortedNumbers
                writer.WriteLine(numbers)
            Next
        End Using
        Using reader As New StreamReader(filePath)
            Dim line As String
            line = reader.ReadLine()
            While (line IsNot Nothing)
                ListBox1.Items.Add(line)
                line = reader.ReadLine()
            End While
        End Using
    End Sub
End Class
