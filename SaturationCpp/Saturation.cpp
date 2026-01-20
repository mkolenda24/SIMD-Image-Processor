#include "pch.h" // Jeœli u¿ywasz prekompilowanych nag³ówków, inaczej usuñ
#include <algorithm>
#include <cmath>
#include <cstdint>

// Funkcja pomocnicza do przycinania wartoœci (0-255)
inline uint8_t Clamp(float value) {
    if (value < 0.0f) return 0;
    if (value > 255.0f) return 255;
    return (uint8_t)value;
}

// Funkcja pomocnicza dla konwersji HSL -> RGB
float HueToRgb(float p, float q, float t) {
    if (t < 0.0f) t += 1.0f;
    if (t > 1.0f) t -= 1.0f;
    if (t < 1.0f / 6.0f) return p + (q - p) * 6.0f * t;
    if (t < 1.0f / 2.0f) return q;
    if (t < 2.0f / 3.0f) return p + (q - p) * (2.0f / 3.0f - t) * 6.0f;
    return p;
}

// G³ówna funkcja eksportowana do C#
extern "C" __declspec(dllexport) void ProcessImageCpp(
    uint8_t* ptr,           // WskaŸnik do pierwszego bajtu danych obrazu
    int width,              // Szerokoœæ obrazu
    int stride,             // Iloœæ bajtów na jeden wiersz (padding!)
    int startRow,           // Wiersz startowy (dla wielow¹tkowoœci)
    int endRow,             // Wiersz koñcowy
    float saturationScale   // Wspó³czynnik nasycenia (0.0 - 2.0)
)
{
    // Iterujemy tylko po przydzielonych wierszach (od startRow do endRow)
    for (int y = startRow; y < endRow; y++)
    {
        // Obliczamy wskaŸnik na pocz¹tek danego wiersza
        uint8_t* currentLine = ptr + (y * stride);

        for (int x = 0; x < width; x++)
        {
            // Windows Bitmap to zazwyczaj BGR (Blue, Green, Red), a nie RGB!
            // Zak³adamy format 24bpp (3 bajty na piksel)
            int index = x * 3;

            float b = currentLine[index] / 255.0f;
            float g = currentLine[index + 1] / 255.0f;
            float r = currentLine[index + 2] / 255.0f;

            // 1. Konwersja RGB -> HSL
            float maxVal = std::max({ r, g, b });
            float minVal = std::min({ r, g, b });
            float h, s, l;

            l = (maxVal + minVal) / 2.0f;

            if (maxVal == minVal) {
                h = s = 0.0f; // Odcieñ szaroœci
            }
            else {
                float d = maxVal - minVal;
                s = (l > 0.5f) ? d / (2.0f - maxVal - minVal) : d / (maxVal + minVal);

                if (maxVal == r) {
                    h = (g - b) / d + (g < b ? 6.0f : 0.0f);
                }
                else if (maxVal == g) {
                    h = (b - r) / d + 2.0f;
                }
                else {
                    h = (r - g) / d + 4.0f;
                }
                h /= 6.0f;
            }

            // 2. Modyfikacja Nasycenia (S)
            s *= saturationScale;

            // Zabezpieczenie (s musi byæ w [0, 1])
            if (s < 0.0f) s = 0.0f;
            if (s > 1.0f) s = 1.0f;

            // 3. Konwersja powrotna HSL -> RGB
            float rNew, gNew, bNew;

            if (s == 0.0f) {
                rNew = gNew = bNew = l; // Szaroœæ
            }
            else {
                float q = (l < 0.5f) ? (l * (1.0f + s)) : (l + s - l * s);
                float p = 2.0f * l - q;

                rNew = HueToRgb(p, q, h + 1.0f / 3.0f);
                gNew = HueToRgb(p, q, h);
                bNew = HueToRgb(p, q, h - 1.0f / 3.0f);
            }

            // Zapisz wynik z powrotem do tablicy (BGR)
            currentLine[index] = Clamp(bNew * 255.0f);
            currentLine[index + 1] = Clamp(gNew * 255.0f);
            currentLine[index + 2] = Clamp(rNew * 255.0f);
        }
    }
}