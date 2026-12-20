Imports Microsoft.VisualBasic.Parallel.ParallelExtension
Imports NotifyOsd.BubblesDisplay

Namespace Framework.Balloon

    ''' <summary>
    ''' For adjust the numeric value
    ''' </summary>
    Public Class ValueAdjuster : Implements System.IDisposable

        Public Property PercentageValue As Integer
            Get
                Return Me._adjustBar.Value
            End Get
            Set(value As Integer)
                Me._adjustBar.Value = value
            End Set
        End Property

        Dim _adjustBar As FormOsdValueAdjuster
        Dim _invokeThread As Threading.Thread

        Public Sub Show()
            If _invokeThread Is Nothing Then
                _invokeThread = RunTask(AddressOf _adjustBar.ShowDialog)
                _invokeThread.IsBackground = True
            End If
        End Sub

        Public ReadOnly Property ProcBar As ProcessingBar
            Get
                Return Me._adjustBar.ProcessingBar
            End Get
        End Property

#Region "Constructors"

        Sub New(msg As Message, Up As AdjustInvoke, Down As AdjustInvoke, valueChanged As AdjustInvoke)
            Me._adjustBar = New FormOsdValueAdjuster(Up, Down, valueChanged)
            Me._adjustBar.Message = msg
        End Sub

        Sub New(MSG As Message, Up As AdjustInvoke, Down As AdjustInvoke)
            Me._adjustBar = New FormOsdValueAdjuster(Up, Down)
            Me._adjustBar.Message = MSG
        End Sub

        ''' <summary>
        ''' Public Delegate Sub AdjustInvoke(value As Integer)
        ''' </summary>
        ''' <param name="MSG"></param>
        ''' <param name="ValueChanged">Public Delegate Sub AdjustInvoke(value As Integer)</param>
        Sub New(MSG As Message, ValueChanged As AdjustInvoke)
            Me._adjustBar = New FormOsdValueAdjuster(ValueChanged)
            Me._adjustBar.Message = MSG
        End Sub
#End Region

#Region "IDisposable Support"
        Private disposedValue As Boolean

        Protected Overridable Sub Dispose(disposing As Boolean)
            If Not disposedValue Then
                disposedValue = True

                If disposing Then
                    If _invokeThread IsNot Nothing Then
                        Call _adjustBar.Close()

                        If _invokeThread.IsAlive AndAlso
                            _invokeThread.ManagedThreadId <> Threading.Thread.CurrentThread.ManagedThreadId Then
                            Call _invokeThread.Join(1000)
                        End If
                    End If

                    If _adjustBar IsNot Nothing Then
                        Call _adjustBar.Dispose()
                    End If
                End If
            End If
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            Dispose(True)
            GC.SuppressFinalize(Me)
        End Sub
#End Region
    End Class
End Namespace