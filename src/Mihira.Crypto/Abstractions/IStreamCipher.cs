using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mihira.Crypto.Abstractions;

public interface IStreamCipher
{
    ValueTask EncryptStreamAsync(Stream input, Stream output);
    ValueTask DecryptStreamAsync(Stream input, Stream output);
}
