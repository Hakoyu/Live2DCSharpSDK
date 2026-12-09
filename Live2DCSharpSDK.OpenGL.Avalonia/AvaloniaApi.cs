using System.Runtime.InteropServices;
using System.Text;
using Avalonia.OpenGL;
using Avalonia.OpenGL.Controls;
using Live2DCSharpSDK.OpenGL;

namespace Live2DCSharpSDK.Avalonia;

public class AvaloniaApi(OpenGlControlBase con, GlInterface gl) : OpenGLApi
{
    public override bool IsES2 => true;
    public override bool AlwaysClear => true;
    public override bool IsPhoneES2 => false;

    private readonly unsafe delegate* unmanaged<int, int, void> _glBlendFunc = (delegate* unmanaged<
        int,
        int,
        void>)
        gl.GetProcAddress("glBlendFunc");
    private readonly unsafe delegate* unmanaged<int, int, int, int, void> _glBlendFuncSeparate =
        (delegate* unmanaged<int, int, int, int, void>)gl.GetProcAddress("glBlendFuncSeparate");
    private readonly unsafe delegate* unmanaged<float, void> _glClearDepthf = (delegate* unmanaged<
        float,
        void>)
        gl.GetProcAddress("glClearDepthf");
    private readonly unsafe delegate* unmanaged<byte, byte, byte, byte, void> _glColorMask =
        (delegate* unmanaged<byte, byte, byte, byte, void>)gl.GetProcAddress("glColorMask");
    private readonly unsafe delegate* unmanaged<int, int, void> _glDetachShader =
        (delegate* unmanaged<int, int, void>)gl.GetProcAddress("glDetachShader");
    private readonly unsafe delegate* unmanaged<int, void> _glDisable = (delegate* unmanaged<
        int,
        void>)
        gl.GetProcAddress("glDisable");
    private readonly unsafe delegate* unmanaged<int, void> _glDisableVertexAttribArray =
        (delegate* unmanaged<int, void>)gl.GetProcAddress("glDisableVertexAttribArray");
    private readonly unsafe delegate* unmanaged<int, void> _glFrontFace = (delegate* unmanaged<
        int,
        void>)
        gl.GetProcAddress("glFrontFace");
    private readonly unsafe delegate* unmanaged<int, void> _glGenerateMipmap = (delegate* unmanaged<
        int,
        void>)
        gl.GetProcAddress("glGenerateMipmap");
    private readonly unsafe delegate* unmanaged<int, byte*, void> _glGetBooleanv =
        (delegate* unmanaged<int, byte*, void>)gl.GetProcAddress("glGetBooleanv");
    private readonly unsafe delegate* unmanaged<int, int*, void> _glGetIntegerv =
        (delegate* unmanaged<int, int*, void>)gl.GetProcAddress("glGetIntegerv");
    private readonly unsafe delegate* unmanaged<int, float*, void> _glGetFloatv =
        (delegate* unmanaged<int, float*, void>)gl.GetProcAddress("glGetFloatv");
    private readonly unsafe delegate* unmanaged<int, int, int*, void> _glGetVertexAttribiv =
        (delegate* unmanaged<int, int, int*, void>)gl.GetProcAddress("glGetVertexAttribiv");
    private readonly unsafe delegate* unmanaged<int, byte> _glIsEnabled = (delegate* unmanaged<
        int,
        byte>)
        gl.GetProcAddress("glIsEnabled");
    private readonly unsafe delegate* unmanaged<int, int, float, void> _glTexParameterf =
        (delegate* unmanaged<int, int, float, void>)gl.GetProcAddress("glTexParameterf");
    private readonly unsafe delegate* unmanaged<int, int, void> _glUniform1i = (delegate* unmanaged<
        int,
        int,
        void>)
        gl.GetProcAddress("glUniform1i");
    private readonly unsafe delegate* unmanaged<
        int,
        float,
        float,
        float,
        float,
        void> _glUniform4f = (delegate* unmanaged<int, float, float, float, float, void>)
        gl.GetProcAddress("glUniform4f");
    private readonly unsafe delegate* unmanaged<int, void> _glValidateProgram =
        (delegate* unmanaged<int, void>)gl.GetProcAddress("glValidateProgram");

    public override void GetWindowSize(out int w, out int h)
    {
        w = (int)con.Bounds.Width;
        h = (int)con.Bounds.Height;
    }

    public override void ActiveTexture(int bit)
    {
        gl.ActiveTexture(bit);
    }

    public override void AttachShader(int a, int b)
    {
        gl.AttachShader(a, b);
    }

    public override void BindBuffer(int bit, int index)
    {
        gl.BindBuffer(bit, index);
    }

    public override void BindFramebuffer(int type, int data)
    {
        gl.BindFramebuffer(type, data);
    }

    public override void BindTexture(int bit, int index)
    {
        gl.BindTexture(bit, index);
    }

    public override void BindVertexArrayOES(int data)
    {
        gl.BindVertexArray(data);
    }

    public override unsafe void BlendFunc(int a, int b)
    {
        _glBlendFunc(a, b);
    }

    public override unsafe void BlendFuncSeparate(int a, int b, int c, int d)
    {
        _glBlendFuncSeparate(a, b, c, d);
    }

    public override void Clear(int bit)
    {
        gl.Clear(bit);
    }

    public override void ClearColor(float r, float g, float b, float a)
    {
        gl.ClearColor(r, g, b, a);
    }

    public override unsafe void ClearDepthf(float data)
    {
        _glClearDepthf(data);
    }

    public override unsafe void ColorMask(bool a, bool b, bool c, bool d)
    {
        _glColorMask(
            a ? (byte)1 : (byte)0,
            b ? (byte)1 : (byte)0,
            c ? (byte)1 : (byte)0,
            d ? (byte)1 : (byte)0
        );
    }

    public override void CompileShader(int index)
    {
        gl.CompileShader(index);
    }

    public override int CreateProgram()
    {
        return gl.CreateProgram();
    }

    public override int CreateShader(int type)
    {
        return gl.CreateShader(type);
    }

    public override void DeleteFramebuffer(int fb)
    {
        gl.DeleteFramebuffer(fb);
    }

    public override void BlitFramebuffer(
        int srcX0,
        int srcY0,
        int srcX1,
        int srcY1,
        int dstX0,
        int dstY0,
        int dstX1,
        int dstY1,
        int mask,
        int filter
    )
    {
        gl.BlitFramebuffer(srcX0, srcY0, srcX1, srcY1, dstX0, dstY0, dstX1, dstY1, mask, filter);
    }

    public override unsafe void DeleteBuffer(int index)
    {
        int value = index;
        gl.DeleteBuffers(1, &value);
    }

    public override unsafe void DeleteVertexArray(int index)
    {
        int value = index;
        gl.DeleteVertexArrays(1, &value);
    }

    public override void DeleteProgram(int index)
    {
        gl.DeleteProgram(index);
    }

    public override void DeleteShader(int index)
    {
        gl.DeleteShader(index);
    }

    public override void DeleteTexture(int data)
    {
        gl.DeleteTexture(data);
    }

    public override unsafe void DetachShader(int index, int data)
    {
        _glDetachShader(index, data);
    }

    public override unsafe void Disable(int bit)
    {
        _glDisable(bit);
    }

    public override unsafe void DisableVertexAttribArray(int index)
    {
        _glDisableVertexAttribArray(index);
    }

    public override unsafe void DrawElements(int type, int count, int type1, nint arry)
    {
        gl.DrawElements(type, count, type1, arry);
    }

    public override void Enable(int bit)
    {
        gl.Enable(bit);
    }

    public override void EnableVertexAttribArray(int index)
    {
        gl.EnableVertexAttribArray(index);
    }

    public override void FramebufferTexture2D(int a, int b, int c, int buff, int data)
    {
        gl.FramebufferTexture2D(a, b, c, buff, data);
    }

    /// <summary>
    /// 检查当前绑定的帧缓冲是否完整.
    /// </summary>
    public override int CheckFramebufferStatus(int target)
    {
        return gl.CheckFramebufferStatus(target);
    }

    public override unsafe void FrontFace(int data)
    {
        _glFrontFace(data);
    }

    public override unsafe void GenerateMipmap(int a)
    {
        _glGenerateMipmap(a);
    }

    public override int GenFramebuffer()
    {
        return gl.GenFramebuffer();
    }

    public override int GenTexture()
    {
        return gl.GenTexture();
    }

    public override int GetAttribLocation(int index, string attr)
    {
        return gl.GetAttribLocationString(index, attr);
    }

    public override unsafe void GetBooleanv(int bit, bool[] data)
    {
        byte* tmp = stackalloc byte[data.Length];
        _glGetBooleanv(bit, tmp);
        for (int i = 0; i < data.Length; i++)
        {
            data[i] = tmp[i] != 0;
        }
    }

    public override int GetError()
    {
        return gl.GetError();
    }

    public override void GetIntegerv(int bit, out int data)
    {
        gl.GetIntegerv(bit, out data);
    }

    public override unsafe void GetIntegerv(int bit, int[] data)
    {
        fixed (int* ptr = data)
            _glGetIntegerv(bit, ptr);
    }

    public override unsafe void GetFloatv(int bit, float[] data)
    {
        fixed (float* ptr = data)
            _glGetFloatv(bit, ptr);
    }

    public override unsafe void GetProgramInfoLog(int index, out string log)
    {
        int logLength;
        gl.GetProgramiv(index, GL_INFO_LOG_LENGTH, &logLength);
        var logData = new byte[logLength];
        int len;
        fixed (void* ptr = logData)
            gl.GetProgramInfoLog(index, logLength, out len, ptr);
        log = Encoding.UTF8.GetString(logData, 0, len);
    }

    public override unsafe void GetProgramiv(int index, int type, int* length)
    {
        gl.GetProgramiv(index, type, length);
    }

    public override unsafe void GetShaderInfoLog(int index, out string log)
    {
        int logLength;
        gl.GetShaderiv(index, GL_INFO_LOG_LENGTH, &logLength);
        var logData = new byte[logLength];
        int len;
        fixed (void* ptr = logData)
            gl.GetShaderInfoLog(index, logLength, out len, ptr);
        log = Encoding.UTF8.GetString(logData, 0, len);
    }

    public override unsafe void GetShaderiv(int index, int type, int* length)
    {
        gl.GetShaderiv(index, type, length);
    }

    public override int GetUniformLocation(int index, string uni)
    {
        return gl.GetUniformLocationString(index, uni);
    }

    public override unsafe void GetVertexAttribiv(int index, int bit, out int data)
    {
        int value = 0;
        _glGetVertexAttribiv(index, bit, &value);
        data = value;
    }

    public override unsafe bool IsEnabled(int bit)
    {
        return _glIsEnabled(bit) != 0;
    }

    public override void LinkProgram(int index)
    {
        gl.LinkProgram(index);
    }

    public override void ShaderSource(int a, string source)
    {
        gl.ShaderSourceString(a, source);
    }

    public override void TexImage2D(
        int type,
        int a,
        int type1,
        int w,
        int h,
        int size,
        int type2,
        int type3,
        nint data
    )
    {
        gl.TexImage2D(type, a, type1, w, h, size, type2, type3, data);
    }

    public override unsafe void TexParameterf(int type, int type1, float value)
    {
        _glTexParameterf(type, type1, value);
    }

    public override void TexParameteri(int a, int b, int c)
    {
        gl.TexParameteri(a, b, c);
    }

    public override unsafe void Uniform1i(int index, int data)
    {
        _glUniform1i(index, data);
    }

    public override unsafe void Uniform4f(int index, float a, float b, float c, float d)
    {
        _glUniform4f(index, a, b, c, d);
    }

    public override unsafe void UniformMatrix4fv(int index, int length, bool b, float[] data)
    {
        fixed (float* ptr = data)
            gl.UniformMatrix4fv(index, length, b, ptr);
    }

    public override void UseProgram(int index)
    {
        gl.UseProgram(index);
    }

    public override unsafe void VertexAttribPointer(
        int index,
        int length,
        int type,
        bool b,
        int size,
        nint arr
    )
    {
        gl.VertexAttribPointer(index, length, type, b ? 1 : 0, size, arr);
    }

    public override void Viewport(int x, int y, int w, int h)
    {
        gl.Viewport(x, y, w, h);
    }

    public override int GenBuffer()
    {
        return gl.GenBuffer();
    }

    public override void BufferData(int type, int v1, nint v2, int type1)
    {
        gl.BufferData(type, v1, v2, type1);
    }

    public override int GenVertexArray()
    {
        return gl.GenVertexArray();
    }

    public override void BindVertexArray(int vertexArray)
    {
        gl.BindVertexArray(vertexArray);
    }

    public override unsafe void ValidateProgram(int index)
    {
        _glValidateProgram(index);
    }
}
