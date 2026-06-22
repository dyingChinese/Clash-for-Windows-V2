using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mihira.Crypto.Abstractions;

 public interface IHashAlgorithm
{
    int HashSize { get; }
    ValueTask<byte[]> ComputeHashAsync(byte[] data);
    ValueTask<byte[]> ComputeHashAsync(Stream data);
}
