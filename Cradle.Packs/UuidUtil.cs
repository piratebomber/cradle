using System;

namespace Cradle.Packs;

internal static class UuidUtil
{
    public static Guid NewDeterministic(Guid namespaceId, string name)
    {
        // Simple v5-like deterministic UUID using SHA1 over namespace+name.
        using var sha1 = System.Security.Cryptography.SHA1.Create();
        var nsBytes = namespaceId.ToByteArray();
        SwapByteOrder(nsBytes);
        var nameBytes = System.Text.Encoding.UTF8.GetBytes(name);
        var data = new byte[nsBytes.Length + nameBytes.Length];
        Buffer.BlockCopy(nsBytes, 0, data, 0, nsBytes.Length);
        Buffer.BlockCopy(nameBytes, 0, data, nsBytes.Length, nameBytes.Length);
        var hash = sha1.ComputeHash(data);
        var newGuid = new byte[16];
        Array.Copy(hash, 0, newGuid, 0, 16);
        newGuid[6] = (byte)((newGuid[6] & 0x0F) | (5 << 4)); // version 5
        newGuid[8] = (byte)((newGuid[8] & 0x3F) | 0x80); // RFC 4122 variant
        SwapByteOrder(newGuid);
        return new Guid(newGuid);
    }

    private static void SwapByteOrder(byte[] guid)
    {
        void Swap(int a, int b) { (guid[a], guid[b]) = (guid[b], guid[a]); }
        Swap(0, 3); Swap(1, 2); Swap(4, 5); Swap(6, 7);
    }
}
