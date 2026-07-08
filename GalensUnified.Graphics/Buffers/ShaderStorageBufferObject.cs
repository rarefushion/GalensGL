using System;
using System.Runtime.CompilerServices;
using Silk.NET.OpenGL;

namespace GalensUnified.Graphics.Buffers;

public class ShaderStorageBufferObject<T>(GL gl, BufferUsageARB usage, uint bindingIndex) where T : unmanaged
{
    public uint BindingIndex { get; } = bindingIndex;
    public uint Handle { get; } = gl.GenBuffer();
    public const BufferTargetARB TargetARB = BufferTargetARB.ShaderStorageBuffer;
    public BufferUsageARB UsageARB { get; } = usage;

    /// <summary>Use when updating data. Use <see cref="BindBase"/> when using the shader.</summary>
    public void Bind() => gl.BindBuffer(TargetARB, Handle);

    /// <summary>Use before using the data in a shader. (Draw, Dispatch, ect.)</summary>
    public void BindBase() => gl.BindBufferBase(BufferTargetARB.ShaderStorageBuffer, BindingIndex, Handle);

    public void SetSubData(ReadOnlySpan<T> data, int startIndex = 0, bool autoBind = false)
    {
        if (autoBind)
            Bind();
        gl.BufferSubData(TargetARB, startIndex, (nuint)(data.Length * Unsafe.SizeOf<T>()), data);
    }

    public unsafe void AllocateBytes(nuint bytes, bool autoBind = false)
    {
        if (autoBind)
            Bind();
        gl.BufferData(TargetARB, bytes, null, UsageARB);
        gl.BindBufferBase(TargetARB, BindingIndex, Handle);
    }

    /// <param name="elementCount">Number of <typeparamref name="T"/> to allocate.</param>
    public void Allocate(int elementCount, bool autoBind = false)
    {
        if (autoBind)
            Bind();
        AllocateBytes((nuint)(elementCount * Unsafe.SizeOf<T>()));
    }

    public unsafe void Allocate(ReadOnlySpan<T> data, bool autoBind = false)
    {
        if (autoBind)
            Bind();
        gl.BufferData(TargetARB, (nuint)(data.Length * Unsafe.SizeOf<T>()), data, UsageARB);
        gl.BindBufferBase(TargetARB, BindingIndex, Handle);
    }

    /// <param name="bytesToAllocate">Allocates the buffer with specified size.</param>
    public ShaderStorageBufferObject(GL gl, BufferUsageARB usage, uint bindingIndex, nuint bytesToAllocate) :
        this(gl, usage, bindingIndex) => AllocateBytes(bytesToAllocate, true);

    /// <param name="elementCount">Number of <typeparamref name="T"/> to allocate.</param>
    public ShaderStorageBufferObject(GL gl, BufferUsageARB usage, uint bindingIndex, int elementCount) :
        this(gl, usage, bindingIndex) => Allocate(elementCount, true);

    public ShaderStorageBufferObject(GL gl, BufferUsageARB usage, uint bindingIndex, ReadOnlySpan<T> data) :
        this(gl, usage, bindingIndex) => Allocate(data, true);
}
