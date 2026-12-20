Imports NotifyOsd.GaussBlur

Public Module Program

    Sub Main()
        Call Console.WriteLine("[TEST] start")
        Call Threading.Thread.Sleep(2 * 1000)
        Call New NotifyOsd.Framework.Balloon.OsdNotifier().SendMessage("test ok!", "test ok!", "", Nothing)
        Call Console.WriteLine("[TEST] notifier sent")

        Dim gg As Byte(,) = New Byte(500, 500) {}
        Dim iii = TestPointer(100, 100, gg)
        Call Console.WriteLine("[TEST] testpointer done")


        Dim msg As New NotifyOsd.Message With {
            .Title = "进度条气泡测试(示例代码)",
            .Message = "\n  \n 
Dim proBar = New ProgressBar(msg, New Point)
Call proBar.Show()

proBar.ProgressBar.AnimationSpeed = 995

For i As Integer = 1 To 100
    proBar.PercentageValue = i
    Call Threading.Thread.Sleep(300)
Next"
        }
        Call Console.WriteLine("[TEST] progressbar created")
        Using proBar = New NotifyOsd.Framework.Balloon.ProgressBar(msg, New Point)
            Call proBar.Show()
            Call Console.WriteLine("[TEST] progressbar shown")

            proBar.ProgressBar.AnimationSpeed = 995

            For i As Integer = 1 To 100
                proBar.PercentageValue = i
                Call Threading.Thread.Sleep(30)
            Next
            Call Console.WriteLine("[TEST] progressbar loop done")

        End Using
        Call Console.WriteLine("[TEST] progressbar done")

        msg = New NotifyOsd.Message With {
            .Title = "调节测试(在气泡上滚动鼠标滚轮)",
                    .Message = "这个消息气泡可以用作为音量调节或者数值调节的工具

        'Dim valueAdjust As New ValueAdjuster(msg, AddressOf adjustInvoke)
        'valueAdjust.Show()
        'valueAdjust.PercentageValue = 50
        '"
                }
        Dim valueAdjust As New NotifyOsd.Framework.Balloon.ValueAdjuster(msg, AddressOf adjustInvoke)
        valueAdjust.Show()
        valueAdjust.PercentageValue = 50
        Call Console.WriteLine("[TEST] valueadjuster started")

        If Environment.GetEnvironmentVariable("NOTIFY_OSD_TEST_WAIT") = "1" Then
            Call Console.ReadLine()
        Else
            Call Threading.Thread.Sleep(1000)
        End If

    End Sub

    Private Sub adjustInvoke(x As Integer)
        Call Console.WriteLine($"{NameOf(x)} ==>= {x}")
    End Sub
End Module
