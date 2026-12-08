using System.IO;
using System.Text;
using System.Text.Json;

namespace BloodBank.Networking;

public sealed class FramedJsonConnection
{
    public const int MaximumMessageBytes = 64 * 1024;
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    private readonly Stream stream;
    private readonly byte[] readBuffer = new byte[4096];
    private readonly MemoryStream currentMessage = new();
    private readonly SemaphoreSlim writeSemaphore = new(1, 1);
    private int readOffset;
    private int readCount;
    private bool disposed;

    public FramedJsonConnection(Stream stream)
    {
        this.stream = stream ?? throw new ArgumentNullException(nameof(stream));
    }

    public async Task<NetworkMessage?> ReadMessageAsync(CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(disposed, this);

        while (true)
        {
            if (readOffset == readCount)
            {
                readCount = await stream.ReadAsync(readBuffer.AsMemory(), cancellationToken)
                    .ConfigureAwait(false);
                readOffset = 0;
                if (readCount == 0)
                {
                    if (currentMessage.Length == 0)
                    {
                        return null;
                    }

                    throw new IOException("The connection ended in the middle of a message.");
                }
            }

            int newlineIndex = Array.IndexOf(readBuffer, (byte)'\n', readOffset, readCount - readOffset);
            int segmentEnd = newlineIndex >= 0 ? newlineIndex : readCount;
            int segmentLength = segmentEnd - readOffset;

            if (currentMessage.Length + segmentLength > MaximumMessageBytes)
            {
                throw new InvalidDataException("The network message exceeds the permitted size.");
            }

            currentMessage.Write(readBuffer, readOffset, segmentLength);
            readOffset = newlineIndex >= 0 ? newlineIndex + 1 : readCount;

            if (newlineIndex < 0)
            {
                continue;
            }

            byte[] messageBytes = currentMessage.ToArray();
            currentMessage.SetLength(0);
            int bodyLength = messageBytes.Length;
            if (bodyLength > 0 && messageBytes[bodyLength - 1] == (byte)'\r')
            {
                bodyLength--;
            }

            string json = StrictUtf8.GetString(messageBytes, 0, bodyLength);
            return NetworkMessage.Parse(json);
        }
    }

    public async Task WriteMessageAsync(NetworkMessage message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);
        ObjectDisposedException.ThrowIf(disposed, this);

        byte[] body = StrictUtf8.GetBytes(message.Serialize());
        if (body.Length > MaximumMessageBytes)
        {
            throw new InvalidDataException("The network message exceeds the permitted size.");
        }

        byte[] framedBody = new byte[body.Length + 1];
        Buffer.BlockCopy(body, 0, framedBody, 0, body.Length);
        framedBody[^1] = (byte)'\n';

        await writeSemaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            await stream.WriteAsync(framedBody.AsMemory(), cancellationToken).ConfigureAwait(false);
            await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            writeSemaphore.Release();
        }
    }

    public void Dispose()
    {
        if (disposed)
        {
            return;
        }

        disposed = true;
        currentMessage.Dispose();
        stream.Dispose();
    }
}
