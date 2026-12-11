
namespace EmptyKeys.UserInterface.Media
{
    /// <summary>
    /// Describes Texture surface formats
    /// </summary>
    public enum TextureSurfaceFormat
    {
        /// <summary>
        /// Unsigned 32-bit ARGB pixel format for store 8 bits per channel.
        /// </summary>
        Color = 0,

        /// <summary>
        /// Unsigned 16-bit BGR pixel format for store 5 bits for blue, 6 bits for green, and 5 bits for red.
        /// </summary>
        Bgr565 = 1,

        /// <summary>
        /// Unsigned 16-bit BGRA pixel format where 5 bits reserved for each color and last bit is reserved for alpha.
        /// </summary>
        Bgra5551 = 2,

        /// <summary>
        /// Unsigned 16-bit BGRA pixel format for store 4 bits per channel.
        /// </summary>
        Bgra4444 = 3,

        /// <summary>
        /// DXT1. Texture format with compression. Surface dimensions must be a multiple 4.
        /// </summary>
        Dxt1 = 4,

        /// <summary>
        /// DXT3. Texture format with compression. Surface dimensions must be a multiple 4.
        /// </summary>
        Dxt3 = 5,

        /// <summary>
        /// DXT5. Texture format with compression. Surface dimensions must be a multiple 4.
        /// </summary>
        Dxt5 = 6,

        /// <summary>
        /// Signed 16-bit bump-map format for store 8 bits for u and v data.
        /// </summary>
        NormalizedByte2 = 7,

        /// <summary>
        /// Signed 32-bit bump-map format for store 8 bits per channel.
        /// </summary>
        NormalizedByte4 = 8,

        /// <summary>
        /// Unsigned 32-bit RGBA pixel format for store 10 bits for each color and 2 bits for alpha.
        /// </summary>
        Rgba1010102 = 9,

        /// <summary>
        /// Unsigned 32-bit RG pixel format using 16 bits per channel.
        /// </summary>
        Rg32 = 10,

        /// <summary>
        /// Unsigned 64-bit RGBA pixel format using 16 bits per channel.
        /// </summary>
        Rgba64 = 11,

        /// <summary>
        /// Unsigned A 8-bit format for store 8 bits to alpha channel.
        /// </summary>
        Alpha8 = 12,

        /// <summary>
        /// IEEE 32-bit R float format for store 32 bits to red channel.
        /// </summary>
        Single = 13,

        /// <summary>
        /// IEEE 64-bit RG float format for store 32 bits per channel.
        /// </summary>
        Vector2 = 14,

        /// <summary>
        /// IEEE 128-bit RGBA float format for store 32 bits per channel.
        /// </summary>
        Vector4 = 15,

        /// <summary>
        /// Float 16-bit R format for store 16 bits to red channel.
        /// </summary>
        HalfSingle = 16,

        /// <summary>
        /// Float 32-bit RG format for store 16 bits per channel.
        /// </summary>
        HalfVector2 = 17,

        /// <summary>
        /// Float 64-bit ARGB format for store 16 bits per channel.
        /// </summary>
        HalfVector4 = 18,

        /// <summary>
        /// Float pixel format for high dynamic range data.
        /// </summary>
        HdrBlendable = 19,

        /// <summary>
        /// Unsigned 32-bit BGR pixel format that supports 8 bits per channel. 8 bits are unused.
        /// </summary>
        Bgr32 = 20,

        /// <summary>
        /// Unsigned 32-bit BGRA pixel format that supports 8 bits per channel.
        /// </summary>
        Bgra32 = 21,

        /// <summary>
        /// Unsigned 32-bit RGBA sRGB pixel format that supports 8 bits per channel.
        /// </summary>
        ColorSRgb = 30,

        /// <summary>
        /// Unsigned 32-bit sRGB pixel format that supports 8 bits per channel. 8 bits are unused.
        /// </summary>
        Bgr32SRgb = 31,

        /// <summary>
        /// Unsigned 32-bit sRGB pixel format that supports 8 bits per channel.
        /// </summary>
        Bgra32SRgb = 32,

        /// <summary>
        /// DXT1. sRGB texture format with compression. Surface dimensions must be a multiple of 4.
        /// </summary>
        Dxt1SRgb = 33,
        
        /// <summary>
        /// DXT3. sRGB texture format with compression. Surface dimensions must be a multiple of 4.
        /// </summary>
        Dxt3SRgb = 34,

        /// <summary>
        /// DXT5. sRGB texture format with compression. Surface dimensions must be a multiple of 4.
        /// </summary>
        Dxt5SRgb = 35,

        /// <summary>
        /// PowerVR texture compression format (iOS and Android).
        /// </summary>
        RgbPvrtc2Bpp = 50,

        /// <summary>
        /// PowerVR texture compression format (iOS and Android).
        /// </summary>
        RgbPvrtc4Bpp = 51,

        /// <summary>
        /// PowerVR texture compression format (iOS and Android).
        /// </summary>
        RgbaPvrtc2Bpp = 52,

        /// <summary>
        /// PowerVR texture compression format (iOS and Android).
        /// </summary>
        RgbaPvrtc4Bpp = 53,

        /// <summary>
        /// Ericcson Texture Compression (Android)
        /// </summary>
        RgbEtc1 = 60,

        /// <summary>
        /// DXT1 version where 1-bit alpha is used.
        /// </summary>
        Dxt1a = 70,

        /// <summary>
        /// ATC/ATITC compression (Android)
        /// </summary>
        RgbaAtcExplicitAlpha = 80,

        /// <summary>
        /// ATC/ATITC compression (Android)
        /// </summary>
        RgbaAtcInterpolatedAlpha = 81,

        /// <summary>
        /// Etc2 RGB8 (Android/iOS with OpenglES 3.0)
        /// </summary>
        Rgb8Etc2 = 90,

        /// <summary>
        /// Etc2 SRGB8 (Android/iOS with OpenglES 3.0)
        /// </summary>
        Srgb8Etc2 = 91,

        /// <summary>
        /// Etc2 RGB8A1 (Android/iOS with OpenglES 3.0)
        /// </summary>
        Rgb8A1Etc2 = 92,

        /// <summary>
        /// Etc2 SRGB8A1 (Android/iOS with OpenglES 3.0)
        /// </summary>
        Srgb8A1Etc2 = 93,

        /// <summary>
        /// Etc2 RGBA8 EAC (Android/iOS with OpenglES 3.0)
        /// </summary>
        Rgba8Etc2 = 94,

        /// <summary>
        /// Etc2 SRGB8A8 EAC (Android/iOS with OpenglES 3.0)
        /// </summary>
        SRgb8A8Etc2 = 95,

        /// <summary>
        /// Medium quality compressed BC5 texture format
        /// </summary>
        BC5 = 1000,

        /// <summary>
        /// High quality compressed BC7 texture format
        /// </summary>
        BC7 = 1001,

        /// <summary>
        /// High quality compressed ASTC_4x4 texture format, 128bits, RGB(A)
        /// </summary>
        ASTC_4x4 = 1010,

        /// <summary>
        /// Medium quality compressed ASTC_6x6 texture format, 128bits, RGB(A)
        /// </summary>
        ASTC_6x6 = 1011,

        /// <summary>
        /// Low quality compressed ASTC_8x8 texture format, 128bits, RGB(A)
        /// </summary>
        ASTC_8x8 = 1012
    }
}
