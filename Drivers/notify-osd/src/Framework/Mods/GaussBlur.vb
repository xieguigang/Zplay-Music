Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.Runtime.InteropServices

Public Module GaussBlur

    ''' <summary>
    ''' 将灰度数据写入一张 32bpp 位图，用于验证非托管位图内存访问。
    ''' </summary>
    Public Function TestPointer(w As Integer, h As Integer, GreyImage As Byte(,)) As Bitmap
        Dim image As New Bitmap(w, h, PixelFormat.Format32bppArgb)
        Dim data As BitmapData = image.LockBits(New Rectangle(0, 0, w, h),
                                                ImageLockMode.WriteOnly,
                                                PixelFormat.Format32bppArgb)
        Dim buffer(data.Stride * h - 1) As Byte

        For y As Integer = 0 To h - 1
            Dim row As Integer = y * data.Stride

            For x As Integer = 0 To w - 1
                Dim value As Byte = GreyImage(x, y)
                Dim offset As Integer = row + x * 4

                buffer(offset) = value
                buffer(offset + 1) = value
                buffer(offset + 2) = value
                buffer(offset + 3) = CByte(255)
            Next
        Next

        Marshal.Copy(buffer, 0, data.Scan0, buffer.Length)
        image.UnlockBits(data)

        Return image
    End Function

    ''' <summary>
    ''' 对任意 System.Drawing.Image 进行模糊处理。
    ''' </summary>
    Public Function GaussBlur(imgValue As Image) As Bitmap
        If imgValue Is Nothing Then Return Nothing

        Return GaussBlur(DirectCast(imgValue.Clone, Bitmap))
    End Function

    ''' <summary>
    ''' 对一幅图片进行快速模糊处理，函数由 [小鱼儿] 提供。
    ''' .NET 10 下不再使用 Pointer(Of T) 直接索引非托管内存，
    ''' 改用 LockBits + 托管字节缓冲，既避免 39999 invalid memory region，
    ''' 也避免 GetPixel/SetPixel 造成动画线程阻塞。
    ''' </summary>
    Public Function GaussBlur(imgValue As Bitmap) As Bitmap
        If imgValue Is Nothing Then Return Nothing

        Dim w As Integer = imgValue.Width
        Dim h As Integer = imgValue.Height
        Dim source As New Bitmap(w, h, PixelFormat.Format32bppArgb)

        Using g As Graphics = Graphics.FromImage(source)
            Call g.DrawImageUnscaled(imgValue, 0, 0)
        End Using

        Dim result As New Bitmap(w, h, PixelFormat.Format32bppArgb)
        Dim srcData As BitmapData = source.LockBits(New Rectangle(0, 0, w, h),
                                                    ImageLockMode.ReadOnly,
                                                    PixelFormat.Format32bppArgb)
        Dim dstData As BitmapData = result.LockBits(New Rectangle(0, 0, w, h),
                                                    ImageLockMode.WriteOnly,
                                                    PixelFormat.Format32bppArgb)
        Dim src(srcData.Stride * h - 1) As Byte
        Dim dst(dstData.Stride * h - 1) As Byte

        Try
            Call Marshal.Copy(srcData.Scan0, src, 0, src.Length)

            For y As Integer = 0 To h - 1
                For x As Integer = 0 To w - 1
                    Dim b As Integer = 0, g As Integer = 0, r As Integer = 0, a As Integer = 0
                    Dim count As Integer = 0

                    For dy As Integer = -1 To 1
                        Dim ny As Integer = y + dy

                        If ny < 0 OrElse ny >= h Then Continue For

                        Dim row As Integer = ny * srcData.Stride

                        For dx As Integer = -1 To 1
                            Dim nx As Integer = x + dx

                            If nx < 0 OrElse nx >= w Then Continue For

                            Dim offset As Integer = row + nx * 4

                            b += src(offset)
                            g += src(offset + 1)
                            r += src(offset + 2)
                            a += src(offset + 3)
                            count += 1
                        Next
                    Next

                    Dim target As Integer = y * dstData.Stride + x * 4

                    dst(target) = CByte(b \ count)
                    dst(target + 1) = CByte(g \ count)
                    dst(target + 2) = CByte(r \ count)
                    dst(target + 3) = CByte(a \ count)
                Next
            Next

            Call Marshal.Copy(dst, 0, dstData.Scan0, dst.Length)
        Finally
            Call source.UnlockBits(srcData)
            Call result.UnlockBits(dstData)
        End Try

        Return result
    End Function
End Module
