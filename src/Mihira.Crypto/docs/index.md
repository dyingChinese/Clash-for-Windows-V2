```plaintext
Mihira.Crypto
├── 基础抽象
│   ├── IAeadCipher
│   ├── IStreamCipher
│   ├── IHashAlgorithm
│   ├── IKeyDerivation
│   ├── ISecureRandom
│   └── ICpuFeatureDetector
├── 核心算法（Mihomo 标配）
│   ├── IBlake3Hash
│   ├── IHkdfDerivation
│   └── IShadowSocksKeyDeriver
└── 高级全功能（全覆盖）
    ├── IEd25519Signer
    ├── IX25519KeyExchange
    ├── IAsconCipher
    ├── IHpke
    └── IMlKem

```