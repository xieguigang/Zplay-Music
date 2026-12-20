Imports System.Drawing

''' <summary>
''' 假若使用默认的配置数据直接使用构造函数就可以了
''' </summary>
Public Class RenderParameters
    Public Property TitleFont As Font = New Font("Microsoft YaHei", 9, FontStyle.Bold)
    Public Property YDelta As Integer = 0
    Public Property MessageFont As Font = New Font("Microsoft YaHei", 8)
    Public Property IconSize As Integer = 48
End Class