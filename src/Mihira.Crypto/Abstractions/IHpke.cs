using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mihira.Crypto.Abstractions;

public interface IHpke
{
    ValueTask<(byte[] encapsulatedKey, IAeadCipher cipher)> SetupSenderAsync(byte[] publicKey);
    ValueTask<IAeadCipher> SetupReceiverAsync(byte[] encapsulatedKey, byte[] privateKey);
}
