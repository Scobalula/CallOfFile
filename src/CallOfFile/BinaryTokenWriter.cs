// -----------------------------------------------
// Call of File - By Philip Maher
// Refer to LICENSE.md for license information.
// -----------------------------------------------
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using K4os.Compression.LZ4;

namespace CallOfFile
{
    /// <summary>
    /// A class that provides methods to write tokens to *_BIN files.
    /// </summary>
    public sealed class BinaryTokenWriter : TokenWriter
    {
        internal static readonly byte[] _lz4Magic = { 0x2A, 0x4C, 0x5A, 0x34, 0x2A };
        internal byte[] _outputBuffer;
        internal int _position;
        internal Stream _output;

        /// <summary>
        /// Initializes a new instance of the <see cref="BinaryTokenWriter"/> class.
        /// </summary>
        /// <param name="fileName">File to write to.</param>
        public BinaryTokenWriter(string fileName)
        {
            _outputBuffer = new byte[65535];
            _output = File.Create(fileName);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BinaryTokenWriter"/> class.
        /// </summary>
        /// <param name="stream">Stream to write to.</param>
        public BinaryTokenWriter(Stream stream)
        {
            _outputBuffer = new byte[65535];
            _output = stream;
        }

        /// <inheritdoc/>
        public override void WriteSection(string name, uint hash)
        {
            WriteHash((ushort)hash);
        }

        /// <inheritdoc/>
        public override void WriteComment(string name, uint hash, string value)
        {
            WriteHash((ushort)hash);
            WriteString(value);
        }

        /// <inheritdoc/>
        public override void WriteBoneInfo(string name, uint hash, int boneIndex, int parentIndex, string boneName)
        {
            WriteHash((ushort)hash);
            Align(4);
            Write(boneIndex);
            Write(parentIndex);
            WriteString(boneName);
        }

        /// <inheritdoc/>
        public override void WriteFloat(string name, uint hash, float value)
        {
            WriteHash((ushort)hash);
            Align(4);
            Write(value);
        }

        /// <inheritdoc/>
        public override void WriteInt(string name, uint hash, int value)
        {
            WriteHash((ushort)hash);
            Align(4);
            Write(value);
        }

        /// <inheritdoc/>
        public override void WriteUInt(string name, uint hash, uint value)
        {
            WriteHash((ushort)hash);
            Align(4);
            Write(value);
        }

        /// <inheritdoc/>
        public override void WriteShort(string name, uint hash, short value)
        {
            WriteHash((ushort)hash);
            Align(2);
            Write(value);
        }

        /// <inheritdoc/>
        public override void WriteUShort(string name, uint hash, ushort value)
        {
            WriteHash((ushort)hash);
            Align(2);
            Write(value);
        }

        /// <inheritdoc/>
        public override void WriteVector2(string name, uint hash, Vector2 value)
        {
            WriteHash((ushort)hash);
            Align(4);
            Write(value.X);
            Write(value.Y);
        }

        /// <inheritdoc/>
        public override void WriteVector3(string name, uint hash, Vector3 value)
        {
            WriteHash((ushort)hash);
            Align(4);
            Write(value.X);
            Write(value.Y);
            Write(value.Z);
        }

        /// <inheritdoc/>
        public override void WriteVector316Bit(string name, uint hash, Vector3 value)
        {
            WriteHash((ushort)hash);
            Align(2);
            Write((ushort)(value.X * 32767.0f));
            Write((ushort)(value.Y * 32767.0f));
            Write((ushort)(value.Z * 32767.0f));
        }

        /// <inheritdoc/>
        public override void WriteVector4(string name, uint hash, Vector4 value)
        {
            WriteHash((ushort)hash);
            Align(4);
            Write(value.X);
            Write(value.Y);
            Write(value.Z);
            Write(value.W);
        }

        /// <inheritdoc/>
        public override void WriteVector48Bit(string name, uint hash, Vector4 value)
        {
            WriteHash((ushort)hash);
            Align(4);
            Write((byte)(value.X * 255.0f));
            Write((byte)(value.Y * 255.0f));
            Write((byte)(value.Z * 255.0f));
            Write((byte)(value.W * 255.0f));
        }

        /// <inheritdoc/>
        public override void WriteBoneWeight(string name, uint hash, int boneIndex, float boneWeight)
        {
            WriteHash((ushort)hash);
            Write((ushort)boneIndex);
            Write(boneWeight);
        }

        /// <inheritdoc/>
        public override void WriteTri(string name, uint hash, int objectIndex, int materialIndex)
        {
            WriteHash((ushort)hash);
            Write((byte)objectIndex);
            Write((byte)materialIndex);
        }

        /// <inheritdoc/>
        public override void WriteTri16(string name, uint hash, int objectIndex, int materialIndex)
        {
            WriteHash((ushort)hash);
            Write((ushort)0);
            Write((ushort)objectIndex);
            Write((ushort)materialIndex);
        }

        /// <inheritdoc/>
        public override void WriteUVSet(string name, uint hash, Vector2 value)
        {
            WriteHash((ushort)hash);
            Write((ushort)1);
            Write(value.X);
            Write(value.Y);
        }

        /// <inheritdoc/>
        public override void WriteUVSet(string name, uint hash, int count, IEnumerable<Vector2> values)
        {
            WriteHash((ushort)hash);
            Write((ushort)count);


            foreach (var value in values)
            {
                Write(value.X);
                Write(value.Y);
            }
        }

        /// <inheritdoc/>
        public override void WriteUShortString(string name, uint hash, ushort intVal, string strVal)
        {
            WriteHash((ushort)hash);
            Write(intVal);
            WriteString(strVal);
        }

        /// <inheritdoc/>
        public override void WriteIntString(string name, uint hash, int intVal, string strVal)
        {
            WriteHash((ushort)hash);
            Align(4);
            Write(intVal);
            WriteString(strVal);
        }

        /// <inheritdoc/>
        public override void WriteUShortStringX3(string name, uint hash, ushort intVal, string strVal1, string strVal2, string strVal3)
        {
            WriteHash((ushort)hash);
            Write(intVal);
            WriteString(strVal1);
            WriteString(strVal2);
            WriteString(strVal3);
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    // Dump our final buffer.
                    var result = new byte[LZ4Codec.MaximumOutputSize(_position)];
                    var resultSize = LZ4Codec.Encode(_outputBuffer, 0, _position, result, 0, result.Length);
                    _output.Write(_lz4Magic, 0, _lz4Magic.Length);
                    _output.Write(BitConverter.GetBytes(_position), 0, 4);
                    _output.Write(result, 0, resultSize);
                }
                finally
                {
                    _output.Dispose();
                }
            }
        }

        internal void Align(int alignment)
        {
            alignment -= 1;
            _position = ~alignment & _position + alignment;
        }

        internal void WriteHash(ushort hash)
        {
            Align(4);
            Write(hash);
        }

        internal void WriteString(string value)
        {
            Align(4);
            foreach (byte valueByte in Encoding.UTF8.GetBytes(value))
                Write(valueByte);
            Write((byte)0);
        }

        internal void Write<T>(T val) where T : unmanaged
        {
            Span<T> buf = stackalloc T[1]
            {
                val
            };
            var asBytes = MemoryMarshal.Cast<T, byte>(buf);
            var byteCount = asBytes.Length;
            Resize(byteCount);

            if(byteCount < 8)
            {
                for (int i = 0; i < byteCount; i++)
                {
                    _outputBuffer[_position++] = asBytes[i];
                }
            }
            else
            {
                var dst = _outputBuffer.AsSpan().Slice(_position, byteCount);
                asBytes.CopyTo(dst);
                _position += byteCount;
            }
        }

        internal void Resize(int sizeOf)
        {
            if (_position + sizeOf < _outputBuffer.Length)
                return;
            var newSize = _outputBuffer.Length * 2;
            var newArray = new byte[newSize];
            Buffer.BlockCopy(_outputBuffer, 0, newArray, 0, _outputBuffer.Length);
            _outputBuffer = newArray;
        }
    }
}
