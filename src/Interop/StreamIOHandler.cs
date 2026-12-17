////////////////////////////////////////////////////////////////////////
//
// This file is part of pdn-webp, a FileType plugin for Paint.NET
// that loads and saves WebP images.
//
// Copyright (c) 2011-2026 Nicholas Hayes
//
// This file is licensed under the MIT License.
// See LICENSE.txt for complete licensing and attribution information.
//
////////////////////////////////////////////////////////////////////////

using PaintDotNet;
using System;
using System.IO;

namespace WebPFileType.Interop
{
    internal sealed class StreamIOHandler
    {
        private readonly Stream output;

        public StreamIOHandler(Stream output)
        {
            this.output = output ?? throw new ArgumentNullException(nameof(output));
        }

        public Exception? WriteException { get; private set; }

        public unsafe WebPStatus WriteImageCallback(byte* image, nuint imageSize)
        {
            if (image == null)
            {
                return WebPStatus.InvalidParameter;
            }

            if (imageSize == 0)
            {
                // Ignore zero-length images.
                return WebPStatus.Ok;
            }

            try
            {
                if (imageSize <= int.MaxValue)
                {
                    output.Write(new ReadOnlySpan<byte>(image, (int)imageSize));
                }
                else
                {
                    foreach (var span in new ReadOnlySpanChunkEnumerable<byte>(image, imageSize))
                    {
                        output.Write(span);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                return WebPStatus.UserAbort;
            }
            catch (Exception ex)
            {
                WriteException = ex;
                return WebPStatus.BadWrite;
            }

            return WebPStatus.Ok;
        }
    }
}
