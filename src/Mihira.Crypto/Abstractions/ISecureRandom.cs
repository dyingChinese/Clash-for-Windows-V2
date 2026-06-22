using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mihira.Crypto.Abstractions;

public interface ISecureRandom
{
    void GetBytes(byte[] buffer);
    byte[] GenerateBytes(int length);
}
