Imports Microsoft.VisualBasic.Parallel

Namespace Framework.Balloon

    ''' <summary>
    ''' 编程的API接口
    ''' </summary>
    Public Class OsdNotifier : Implements System.IDisposable

        Dim _messageQueueList As Queue(Of Message) = New Queue(Of Message)
        Dim _serviceThread As Threading.Thread
        Dim _activeForm As FormOsdNotify

        Sub New()
            _serviceThread = RunTask(AddressOf __sendMessageThread)
            _serviceThread.IsBackground = True
        End Sub

        Private Sub __sendMessageThread()
            Do While Not Me.disposedValue
                Call Threading.Thread.Sleep(10)
                Call __sendMessageInvoke()
            Loop
        End Sub

        Private Sub __sendMessageInvoke()
            If _messageQueueList.IsNullOrEmpty Then
                Return
            End If

            Dim msg As Message = _messageQueueList.Dequeue
            Dim Notifier As New FormOsdNotify(Me) With {
                .Message = msg,
                .ActionCallback = msg.CallbackHandle
            }
            If msg.SoundURL.FileExists Then
                Dim soundThread As Threading.Thread = RunTask(Sub() Call WinMM.PlaySound(msg.SoundURL))
                soundThread.IsBackground = True
            End If

            _activeForm = Notifier

            Try
                Call Notifier.ShowDialog()
            Finally
                _activeForm = Nothing
            End Try
        End Sub

        ''' <summary>
        ''' 这个函数只会将消息插入到队列之中
        ''' </summary>
        ''' <param name="Msg"></param>
        ''' <param name="callbacks">假若用户点击了气泡并且合格参数不为空值的话，则会发生一个回调事件</param>
        Public Sub SendMessage(Msg As Message, Optional callbacks As Action = Nothing)
            Call _messageQueueList.Enqueue(Msg.Copy(OverridesHandle:=callbacks))
        End Sub

        Public Sub SendMessage(title As String, message As String, icon As String,
                               callbacks As Action,
                               Optional Sound As String = "",
                               Optional Behavior As BubbleBehaviors = BubbleBehaviors.AutoClose)

            Dim Msg As Message = New Message With {
                .SoundURL = Sound,
                .Title = title,
                .Message = message,
                .IconURL = icon,
                .CallbackHandle = callbacks,
                .BubbleBehavior = Behavior
            }
            Call _messageQueueList.Enqueue(Msg)
        End Sub

        Public Sub SendMessage(Title As String, Message As String, Icon As Image, CallbackHandle As Action,
                               Optional Sound As String = "",
                               Optional Behavior As BubbleBehaviors = BubbleBehaviors.AutoClose)
            Dim iconUrl As String = FileIO.FileSystem.GetTempFileName
            Call Icon.Save(iconUrl)
            Dim Msg As Message = New Message With {
                .SoundURL = Sound,
                .Title = Title,
                .Message = Message,
                .IconURL = iconUrl,
                .CallbackHandle = CallbackHandle,
                .BubbleBehavior = Behavior
            }
            Call _messageQueueList.Enqueue(Msg)
        End Sub

#Region "IDisposable Support"
        Private disposedValue As Boolean ' To detect redundant calls

        ' IDisposable
        Protected Overridable Sub Dispose(disposing As Boolean)
            If Not disposedValue Then
                disposedValue = True

                If disposing Then
                    Dim active As FormOsdNotify = _activeForm

                    If active IsNot Nothing Then
                        Call active.Close()
                    End If

                    If _serviceThread IsNot Nothing AndAlso _serviceThread.IsAlive AndAlso
                        _serviceThread.ManagedThreadId <> Threading.Thread.CurrentThread.ManagedThreadId Then
                        Call _serviceThread.Join(1000)
                    End If
                End If
            End If
        End Sub

        ' TODO: override Finalize() only if Dispose(disposing As Boolean) above has code to free unmanaged resources.
        'Protected Overrides Sub Finalize()
        '    ' Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
        '    Dispose(False)
        '    MyBase.Finalize()
        'End Sub

        ' This code added by Visual Basic to correctly implement the disposable pattern.
        Public Sub Dispose() Implements IDisposable.Dispose
            ' Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
            Dispose(True)
            ' TODO: uncomment the following line if Finalize() is overridden above.
            ' GC.SuppressFinalize(Me)
        End Sub
#End Region
    End Class
End Namespace