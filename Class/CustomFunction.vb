Public Class CustomFunction
    Public Shared Function Round(ByVal num As Decimal, ByVal rndDigit As Integer) As Decimal
        If rndDigit > 0 Then

        ElseIf rndDigit < 0 Then

        Else

        End If
    End Function

    Public Shared Function Round(ByVal num As Double, ByVal rndDigit As Integer) As Double
        Dim rst As Double = 0
        rndDigit *= -1

        If rndDigit > 0 Then

        ElseIf rndDigit < 0 Then
            Dim i As Integer = 0
            Dim str As String = ""
            Dim indx As Integer = num.ToString.IndexOf(".")
            If indx = -1 Then indx = Len(num.ToString)
            If -1 * indx > rndDigit Then
                MsgBox("Number of digits to be rounded can't be greater than total number of digits of a value!", MsgBoxStyle.Critical, "Math Error!")
                Exit Function
            End If
            i = CInt(num.ToString.Substring(indx + rndDigit, 1))
            If i >= 5 Then
                i = -1
                Do
                    If indx + rndDigit - 1 < 0 Then
                        Exit Do
                    End If

                    i = CInt(num.ToString.Substring(indx + rndDigit - 1, 1))
                    i += 1
                    If i = 10 Then
                        rndDigit -= 1
                    End If
                Loop While i = 10

                If (indx + rndDigit - 1) < 0 OrElse i < 0 Then
                    str = "1"
                Else
                    str = num.ToString.Substring(0, indx + rndDigit - 1) & i.ToString
                End If

                Dim zeros As String = ""
                For j As Integer = 0 To -1 * rndDigit - 1
                    zeros &= "0"
                Next
                str &= zeros
                rst = CDbl(str)
            Else
                str = num.ToString.Substring(0, indx + rndDigit)
                Dim zeros As String = ""
                For j As Integer = 0 To -1 * rndDigit - 1
                    zeros &= "0"
                Next
                str &= zeros
                rst = CDbl(str)
            End If

        Else

        End If
        Return rst
    End Function
End Class
