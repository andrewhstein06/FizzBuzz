'Andrew Stein
'2/7/2022
'This program will print out fizz and buzz when the loop runs a number of times

Option Strict On
Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For intfizzbuzz = 1 To 100
            If 0 = intfizzbuzz Mod 3 Then
                If 0 = intfizzbuzz Mod 5 Then
                    lbxFizzBuzz.Items.Add("FizzBuzz")
                Else
                    lbxFizzBuzz.Items.Add("Fizz")
                End If

            ElseIf 0 = intfizzbuzz Mod 5 Then
                lbxFizzBuzz.Items.Add("Buzz")
            Else
                lbxFizzBuzz.Items.Add(intfizzbuzz.ToString)
            End If
        Next
    End Sub

    Private Sub lbxFizzBuzz_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lbxFizzBuzz.SelectedIndexChanged

    End Sub
End Class
