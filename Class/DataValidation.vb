Imports System.Text.RegularExpressions

Public Class DataValidation
    Public Shared Function Email(ByVal EmailAddress As String) As Boolean
        Dim vdtRpt As Boolean = True

        Dim rexStr As String = "^(?("")("".+?""@)|(([0-9a-zA-Z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-zA-Z])@))" + _
                                "(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-zA-Z][-\w]*[0-9a-zA-Z]\.)+[a-zA-Z]{2,6}))$"
        If EmailAddress <> "" Then
            Dim rex As Match = Regex.Match(Trim(EmailAddress), rexStr, RegexOptions.IgnoreCase)


            If rex.Success = False Then
                vdtRpt = False
            End If
        End If

        Return vdtRpt
    End Function
    Public Shared Function NID(ByVal NIDNumber As String) As Boolean
        Dim rptSuccess As Boolean = True
        If Not (NIDNumber.Trim.Length = 13 Or NIDNumber.Trim.Length = 17) Then
            rptSuccess = False
        End If
        Return rptSuccess
    End Function
    Public Shared Function TIN(ByVal tinStr As String) As Boolean
        Dim vdtRpt As Boolean = True

        If tinStr <> "" Then
            Dim rex As Match = Regex.Match(Trim(tinStr), "^(\d{3}|\(\s*\d{3}\s*\))\s*-?\s*\d{3}\s*-?\s*\d{4}$", RegexOptions.IgnoreCase)
            If rex.Success = False Then
                vdtRpt = False
            End If
        End If

        Return vdtRpt
    End Function

    Public Shared Function IntegerOnly(ByVal integerText As String) As Boolean
        Dim vdtRpt As Boolean = False

        If integerText <> "" Then
            Dim rex As Match = Regex.Match(integerText.Trim, "^[0-9]*$", RegexOptions.IgnoreCase)
            If rex.Success Then
                vdtRpt = True
            End If
        End If

        Return vdtRpt
    End Function

    Public Shared Function DecimalOnly(ByVal dicimalText As String, ByVal precision As Integer) As Boolean
        Dim vdtRpt As Boolean = False

        If dicimalText <> "" Then
            Dim rex As Match = Regex.Match(dicimalText.Trim, "^\d+(\.\d{0," & precision & "}?)?$", _
                                           RegexOptions.IgnoreCase)
            If rex.Success Then
                vdtRpt = True
            End If
        End If

        Return vdtRpt
    End Function

    Public Shared Function MobileNumber(ByVal strNumber) As Boolean
        Dim vdtRpt As Boolean = False

        If strNumber <> "" Then
            Dim rex As Match = Regex.Match(strNumber.Trim, "^0{1}(1{1}([156789]{1}(\d)*)*)*$", RegexOptions.IgnoreCase)
            If rex.Success Then
                vdtRpt = True
            End If
        End If

        Return vdtRpt
    End Function
    Public Shared Function TaxIdentificationNumber(ByRef tin As String) As Boolean
        Dim vdtRpt As Boolean = False

        If tin <> "" Then
            Dim rex As Match = Regex.Match(tin.Trim, "^\d{0,3}([-]{1}\d{0,3}([-]{1}\d{0,4})?)?$", RegexOptions.IgnoreCase)
            If rex.Success Then
                vdtRpt = True
            End If
        End If

        Return vdtRpt
    End Function

    Public Shared Function LoanAmount(ByVal integerText As String) As Boolean
        Dim vdtRpt As Boolean = False

        If integerText <> "" Then
            Dim rex As Match = Regex.Match(integerText.Trim, "^[1-9]{1}(\d{0,11}?)?$", RegexOptions.IgnoreCase)
            If rex.Success Then
                vdtRpt = True
            End If
        End If

        Return vdtRpt
    End Function

    Public Shared Function LoanTerm(ByVal integerText As String) As Boolean
        Dim vdtRpt As Boolean = False

        If integerText <> "" Then
            Dim rex As Match = Regex.Match(integerText.Trim, "^[1-9]{1}(\d{0,2}?)?$", RegexOptions.IgnoreCase)
            If rex.Success Then
                vdtRpt = True
            End If
        End If

        Return vdtRpt
    End Function

    Public Shared Function InterestRate(ByVal dicimalText As String, ByVal precision As Integer) As Boolean
        Dim vdtRpt As Boolean = False

        If dicimalText <> "" Then
            Dim rex As Match = Regex.Match(dicimalText.Trim, "^(\d{0,2}(\.\d{0," & precision & "})?)?$", _
                                           RegexOptions.IgnoreCase)
            If rex.Success Then
                vdtRpt = True
            End If
        End If

        Return vdtRpt
    End Function

    Public Shared Function InterestRest(ByVal integerText As String) As Boolean
        Dim vdtRpt As Boolean = False

        If integerText <> "" Then
            Dim rex As Match = Regex.Match(integerText.Trim, "^[1-9]{1}(\d{0,1}?)?$", RegexOptions.IgnoreCase)
            If rex.Success Then
                If CInt(integerText) <= 12 Then
                    vdtRpt = True
                End If
            End If
        End If

        Return vdtRpt
    End Function

    Public Shared Function PaymentInterval(ByVal integerText As String) As Boolean
        Dim vdtRpt As Boolean = False

        If integerText <> "" Then
            Dim rex As Match = Regex.Match(integerText.Trim, "^[1-9]{1}(\d{0,1}?)?$", RegexOptions.IgnoreCase)
            If rex.Success Then
                If CInt(integerText) <= 24 Then
                    vdtRpt = True
                End If
            End If
        End If

        Return vdtRpt
    End Function

    Public Shared Function GracePeriod(ByVal integerText As String) As Boolean
        Dim vdtRpt As Boolean = False

        If integerText <> "" Then
            Dim rex As Match = Regex.Match(integerText.Trim, "^\d{0,2}?$", RegexOptions.IgnoreCase)
            If rex.Success Then
                If CInt(integerText) <= 12 Then
                    vdtRpt = True
                End If
            End If
        End If

        Return vdtRpt
    End Function

    Public Shared Function LoanNumber(ByVal loanNumberText As String) As Boolean
        Dim vdtRpt As Boolean = False

        If loanNumberText <> "" Then
            If IsNumeric(loanNumberText) Then
                Dim rex As Match = Regex.Match(loanNumberText.Trim, "^\d{0,4}$", RegexOptions.IgnoreCase)
                If rex.Success Then
                    vdtRpt = True
                End If
            Else
                'Dim rex As Match = Regex.Match(loanNumberText.Trim, "^([0,S]{0,1}?[0,Y]{0,1}?[0,A-Z])({0,1}?[-]{0,1}\d{0,3}[-]{0,1}\d{0,2}[-]{0,1}[I,V,T]{0,1}[E,H,L]{0,1})$", RegexOptions.IgnoreCase)
                'If rex.Success Then
                vdtRpt = True
                'End If
            End If
        End If

        Return vdtRpt
    End Function
End Class
