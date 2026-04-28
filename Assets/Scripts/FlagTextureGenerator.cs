using UnityEngine;

public static class FlagTextureGenerator
{
    const int W = 160, H = 100;

    public static Texture2D Generate(string code)
    {
        var pixels = new Color[W * H];
        switch (code)
        {
            case "US": DrawUSA(pixels); break;
            case "GB": DrawUK(pixels); break;
            case "IR": DrawH3(pixels, Hex("009A17"), Color.white, Hex("DA0000")); break;
            case "NZ": DrawNewZealand(pixels); break;
            case "PS": DrawPalestine(pixels); break;
            case "BR": DrawBrazil(pixels); break;
            case "FR": DrawV3(pixels, Hex("003189"), Color.white, Hex("CC0000")); break;
            case "DE": DrawH3(pixels, Color.black, Hex("CC0000"), Hex("FFCE00")); break;
            case "JP": DrawJapan(pixels); break;
            case "CA": DrawCanada(pixels); break;
            case "AU": DrawAustralia(pixels); break;
            case "CN": DrawChina(pixels); break;
            case "IN": DrawH3(pixels, Hex("FF9933"), Color.white, Hex("138808")); break;
            case "IT": DrawV3(pixels, Hex("009246"), Color.white, Hex("CE2B37")); break;
            case "ES": DrawSpain(pixels); break;
            case "MX": DrawMexico(pixels); break;
            case "KR": DrawKorea(pixels); break;
            case "TR": DrawTurkey(pixels); break;
            case "AR": DrawArgentina(pixels); break;
            case "NL": DrawH3(pixels, Hex("AE1C28"), Color.white, Hex("21468B")); break;
            case "SE": DrawNordic(pixels, Hex("006AA7"), Hex("FECC00")); break;
            case "NO": DrawNorway(pixels); break;
            case "PT": DrawPortugal(pixels); break;
            case "CH": DrawSwitzerland(pixels); break;
            case "EG": DrawEgypt(pixels); break;
            default: Fill(pixels, Color.gray); break;
        }
        var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.SetPixels(pixels);
        tex.Apply();
        return tex;
    }

    static Color Hex(string h)
    {
        ColorUtility.TryParseHtmlString("#" + h, out Color c);
        return c;
    }

    static void Fill(Color[] p, Color c) { for (int i = 0; i < p.Length; i++) p[i] = c; }

    static void Rect(Color[] p, int x0, int y0, int x1, int y1, Color c)
    {
        for (int y = Mathf.Max(0, y0); y < Mathf.Min(H, y1); y++)
            for (int x = Mathf.Max(0, x0); x < Mathf.Min(W, x1); x++)
                p[y * W + x] = c;
    }

    static void Circle(Color[] p, float cx, float cy, float r, Color c)
    {
        int x0 = Mathf.Max(0, (int)(cx - r - 1));
        int x1 = Mathf.Min(W, (int)(cx + r + 2));
        int y0 = Mathf.Max(0, (int)(cy - r - 1));
        int y1 = Mathf.Min(H, (int)(cy + r + 2));
        for (int y = y0; y < y1; y++)
            for (int x = x0; x < x1; x++)
                if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r)
                    p[y * W + x] = c;
    }

    static void Star5(Color[] p, float cx, float cy, float r, Color c)
    {
        float inner = r * 0.38f;
        for (int y = (int)(cy - r - 1); y <= (int)(cy + r + 1); y++)
        for (int x = (int)(cx - r - 1); x <= (int)(cx + r + 1); x++)
        {
            if (x < 0 || x >= W || y < 0 || y >= H) continue;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            if (dist > r) continue;
            float angle = Mathf.Atan2(dy, dx) + Mathf.PI * 0.5f;
            float seg = Mathf.PI * 2f / 5f;
            float a = ((angle % seg) + seg) % seg;
            float t = a / seg;
            float maxR = t < 0.5f ? Mathf.Lerp(r, inner, t * 2) : Mathf.Lerp(inner, r, (t - 0.5f) * 2);
            if (dist <= maxR) p[y * W + x] = c;
        }
    }

    static void DrawH3(Color[] p, Color top, Color mid, Color bot)
    {
        Rect(p, 0, 0, W, H / 3, bot);
        Rect(p, 0, H / 3, W, H * 2 / 3, mid);
        Rect(p, 0, H * 2 / 3, W, H, top);
    }

    static void DrawV3(Color[] p, Color left, Color mid, Color right)
    {
        Rect(p, 0, 0, W / 3, H, left);
        Rect(p, W / 3, 0, W * 2 / 3, H, mid);
        Rect(p, W * 2 / 3, 0, W, H, right);
    }

    static void DrawJapan(Color[] p)
    {
        Fill(p, Color.white);
        Circle(p, W / 2f, H / 2f, H * 0.32f, Hex("BC002D"));
    }

    static void DrawUSA(Color[] p)
    {
        var red = Hex("B22234");
        var blue = Hex("3C3B6E");
        int sh = H / 13;
        for (int i = 0; i < 13; i++)
            Rect(p, 0, i * sh, W, (i + 1) * sh, i % 2 == 0 ? red : Color.white);
        Rect(p, 0, 6 * sh, W / 3, H, blue);
        for (int row = 0; row < 5; row++)
            for (int col = 0; col < 6; col++)
                Circle(p, W / 3f / 12 + col * W / 3f / 6, 6 * sh + H / 3f / 10 + row * H / 3f / 5, 2.5f, Color.white);
    }

    static void DrawUK(Color[] p)
    {
        var blue = Hex("00247D");
        var red = Hex("CF142B");
        Fill(p, blue);
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
        {
            float nx = x / (float)W, ny = y / (float)H;
            float d1 = Mathf.Abs(ny - nx), d2 = Mathf.Abs(ny - (1 - nx));
            if (d1 < 0.09f || d2 < 0.09f) p[y * W + x] = Color.white;
        }
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
        {
            float nx = x / (float)W, ny = y / (float)H;
            float d1 = Mathf.Abs(ny - nx), d2 = Mathf.Abs(ny - (1 - nx));
            if (d1 < 0.045f || d2 < 0.045f) p[y * W + x] = red;
        }
        Rect(p, 0, H * 5 / 12, W, H * 7 / 12, Color.white);
        Rect(p, W * 5 / 12, 0, W * 7 / 12, H, Color.white);
        Rect(p, 0, H * 11 / 24, W, H * 13 / 24, red);
        Rect(p, W * 11 / 24, 0, W * 13 / 24, H, red);
    }

    static void DrawNewZealand(Color[] p)
    {
        Fill(p, Hex("00247D"));
        DrawMiniUK(p, 0, H / 2, W / 2, H);
        var red = Hex("CC142B");
        Star5(p, W * 0.72f, H * 0.72f, 9f, red);
        Star5(p, W * 0.88f, H * 0.55f, 8f, red);
        Star5(p, W * 0.76f, H * 0.30f, 7f, red);
        Star5(p, W * 0.92f, H * 0.30f, 8f, red);
    }

    static void DrawMiniUK(Color[] p, int x0, int y0, int x1, int y1)
    {
        var blue = Hex("00247D"); var red = Hex("CF142B");
        for (int y = y0; y < y1 && y < H; y++)
        for (int x = x0; x < x1 && x < W; x++)
        {
            float nx = (x - x0) / (float)(x1 - x0), ny = (y - y0) / (float)(y1 - y0);
            Color c = blue;
            if (Mathf.Abs(ny - nx) < 0.1f || Mathf.Abs(ny - (1 - nx)) < 0.1f) c = Color.white;
            if (Mathf.Abs(ny - nx) < 0.05f || Mathf.Abs(ny - (1 - nx)) < 0.05f) c = red;
            if (Mathf.Abs(nx - 0.5f) < 0.1f || Mathf.Abs(ny - 0.5f) < 0.1f) c = Color.white;
            if (Mathf.Abs(nx - 0.5f) < 0.06f || Mathf.Abs(ny - 0.5f) < 0.06f) c = red;
            p[y * W + x] = c;
        }
    }

    static void DrawPalestine(Color[] p)
    {
        Rect(p, 0, 0, W, H / 3, Color.black);
        Rect(p, 0, H / 3, W, H * 2 / 3, Color.white);
        Rect(p, 0, H * 2 / 3, W, H, Hex("007A3D"));
        var red = Hex("CE1126");
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
        {
            float ny = Mathf.Abs(y / (float)H - 0.5f);
            float limit = (1f - ny * 2f) * 0.5f * W;
            if (x < limit) p[y * W + x] = red;
        }
    }

    static void DrawBrazil(Color[] p)
    {
        Fill(p, Hex("009C3B"));
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
        {
            float dx = Mathf.Abs(x / (float)W - 0.5f), dy = Mathf.Abs(y / (float)H - 0.5f);
            if (dx + dy < 0.38f) p[y * W + x] = Hex("FEDD00");
        }
        Circle(p, W / 2f, H / 2f, H * 0.3f, Hex("003087"));
        Rect(p, W / 5, H / 2 - 3, W * 4 / 5, H / 2 + 3, Color.white);
    }

    static void DrawCanada(Color[] p)
    {
        Fill(p, Color.white);
        Rect(p, 0, 0, W / 4, H, Hex("FF0000"));
        Rect(p, W * 3 / 4, 0, W, H, Hex("FF0000"));
        DrawMapleLeaf(p, W / 2, H / 2, Hex("FF0000"));
    }

    static void DrawMapleLeaf(Color[] p, int cx, int cy, Color c)
    {
        // Simplified maple leaf using polar approximation
        float r = H * 0.36f;
        for (int y = (int)(cy - r); y <= (int)(cy + r); y++)
        for (int x = (int)(cx - r); x <= (int)(cx + r); x++)
        {
            if (x < 0 || x >= W || y < 0 || y >= H) continue;
            float dx = x - cx, dy = -(y - cy);
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            if (dist > r) continue;
            float angle = Mathf.Atan2(dy, dx);
            float a = ((angle + Mathf.PI) % (Mathf.PI * 2f / 11f) + Mathf.PI * 2f) % (Mathf.PI * 2f / 11f);
            float t = a / (Mathf.PI * 2f / 11f);
            float inner = r * 0.35f, outer = r;
            float maxR = t < 0.5f ? Mathf.Lerp(outer, inner, t * 2) : Mathf.Lerp(inner, outer, (t - 0.5f) * 2);
            // Stem
            if (Mathf.Abs(dx) < 4 && dy < -r * 0.2f && dy > -r) { p[y * W + x] = c; continue; }
            if (dist <= maxR * 0.9f) p[y * W + x] = c;
        }
    }

    static void DrawAustralia(Color[] p)
    {
        Fill(p, Hex("00008B"));
        DrawMiniUK(p, 0, H / 2, W / 2, H);
        var white = Color.white;
        // Commonwealth star (bottom left)
        Star5(p, W * 0.22f, H * 0.28f, 10f, white);
        // Southern Cross
        Star5(p, W * 0.75f, H * 0.7f, 9f, white);
        Star5(p, W * 0.88f, H * 0.5f, 7f, white);
        Star5(p, W * 0.78f, H * 0.32f, 8f, white);
        Star5(p, W * 0.62f, H * 0.45f, 6f, white);
    }

    static void DrawChina(Color[] p)
    {
        Fill(p, Hex("DE2910"));
        Star5(p, W * 0.17f, H * 0.72f, 14f, Hex("FFDE00"));
        Star5(p, W * 0.33f, H * 0.88f, 6f, Hex("FFDE00"));
        Star5(p, W * 0.40f, H * 0.72f, 6f, Hex("FFDE00"));
        Star5(p, W * 0.40f, H * 0.55f, 6f, Hex("FFDE00"));
        Star5(p, W * 0.33f, H * 0.40f, 6f, Hex("FFDE00"));
    }

    static void DrawSpain(Color[] p)
    {
        var red = Hex("AA151B");
        var yellow = Hex("F1BF00");
        Rect(p, 0, 0, W, H / 4, red);
        Rect(p, 0, H / 4, W, H * 3 / 4, yellow);
        Rect(p, 0, H * 3 / 4, W, H, red);
    }

    static void DrawMexico(Color[] p)
    {
        DrawV3(p, Hex("006847"), Color.white, Hex("CE1126"));
        Circle(p, W / 2f, H / 2f, H * 0.22f, Hex("8B6914"));
        Circle(p, W / 2f, H / 2f, H * 0.16f, Hex("4A7C59"));
        Circle(p, W / 2f, H / 2f, H * 0.08f, Hex("A0522D"));
    }

    static void DrawKorea(Color[] p)
    {
        Fill(p, Color.white);
        var red = Hex("CD2E3A"); var blue = Hex("003478");
        float cx = W / 2f, cy = H / 2f, r = H * 0.28f;
        for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++)
        {
            float dx = x - cx, dy = y - cy;
            if (dx * dx + dy * dy > r * r) continue;
            float angle = Mathf.Atan2(-dy, dx);
            p[y * W + x] = Mathf.Sin(angle) > 0 ? red : blue;
        }
        // Small inner circles (yin-yang effect)
        Circle(p, cx + Mathf.Cos(Mathf.PI * 0.5f) * r / 2, cy - Mathf.Sin(Mathf.PI * 0.5f) * r / 2, r / 4, red);
        Circle(p, cx + Mathf.Cos(Mathf.PI * 1.5f) * r / 2, cy - Mathf.Sin(Mathf.PI * 1.5f) * r / 2, blue);
        // Trigrams (simplified black bars)
        DrawTrigram(p, W / 6, H / 4, true);
        DrawTrigram(p, W * 5 / 6, H / 4, false);
        DrawTrigram(p, W / 6, H * 3 / 4, false);
        DrawTrigram(p, W * 5 / 6, H * 3 / 4, true);
    }

    static void Circle(Color[] p, float cx, float cy, Color c) => Circle(p, cx, cy, 5, c);

    static void DrawTrigram(Color[] p, int cx, int cy, bool solid)
    {
        int bw = 18, bh = 4, gap = 5;
        for (int i = 0; i < 3; i++)
        {
            int y = cy - (i - 1) * (bh + gap);
            if (solid)
                Rect(p, cx - bw / 2, y - bh / 2, cx + bw / 2, y + bh / 2, Color.black);
            else
            {
                Rect(p, cx - bw / 2, y - bh / 2, cx - 2, y + bh / 2, Color.black);
                Rect(p, cx + 2, y - bh / 2, cx + bw / 2, y + bh / 2, Color.black);
            }
        }
    }

    static void DrawTurkey(Color[] p)
    {
        Fill(p, Hex("E30A17"));
        Circle(p, W * 0.42f, H / 2f, H * 0.3f, Color.white);
        Circle(p, W * 0.5f, H / 2f, H * 0.26f, Hex("E30A17"));
        Star5(p, W * 0.62f, H / 2f, H * 0.16f, Color.white);
    }

    static void DrawArgentina(Color[] p)
    {
        var lb = Hex("74ACDF");
        Rect(p, 0, 0, W, H / 3, lb);
        Rect(p, 0, H / 3, W, H * 2 / 3, Color.white);
        Rect(p, 0, H * 2 / 3, W, H, lb);
        DrawSun(p, W / 2, H / 2, Hex("F6B40E"));
    }

    static void DrawSun(Color[] p, int cx, int cy, Color c)
    {
        Circle(p, cx, cy, H * 0.17f, c);
        for (int i = 0; i < 16; i++)
        {
            float angle = i * Mathf.PI / 8f;
            float r0 = H * 0.18f, r1 = H * 0.28f;
            for (float r = r0; r < r1; r += 1f)
            {
                int x = (int)(cx + Mathf.Cos(angle) * r);
                int y = (int)(cy + Mathf.Sin(angle) * r);
                if (x >= 0 && x < W && y >= 0 && y < H) p[y * W + x] = c;
            }
            if (i % 2 == 0)
                for (float r = r0; r < r1; r += 1f)
                    for (float t = -0.04f; t <= 0.04f; t += 0.01f)
                    {
                        int x = (int)(cx + Mathf.Cos(angle + t) * r);
                        int y = (int)(cy + Mathf.Sin(angle + t) * r);
                        if (x >= 0 && x < W && y >= 0 && y < H) p[y * W + x] = c;
                    }
        }
    }

    static void DrawNordic(Color[] p, Color bg, Color cross)
    {
        Fill(p, bg);
        Rect(p, 0, H * 3 / 8, W, H * 5 / 8, cross);
        Rect(p, W / 4, 0, W * 2 / 5, H, cross);
    }

    static void DrawNorway(Color[] p)
    {
        Fill(p, Hex("EF2B2D"));
        Rect(p, 0, H * 3 / 8, W, H * 5 / 8, Color.white);
        Rect(p, W / 4, 0, W * 2 / 5, H, Color.white);
        Rect(p, 0, H * 5 / 12, W, H * 7 / 12, Hex("002868"));
        Rect(p, W * 17 / 60, 0, W * 23 / 60, H, Hex("002868"));
    }

    static void DrawPortugal(Color[] p)
    {
        Rect(p, 0, 0, W * 2 / 5, H, Hex("006600"));
        Rect(p, W * 2 / 5, 0, W, H, Hex("FF0000"));
        Circle(p, W * 2 / 5f, H / 2f, H * 0.32f, Hex("FFFF00"));
        Circle(p, W * 2 / 5f, H / 2f, H * 0.24f, Hex("003399"));
        Circle(p, W * 2 / 5f, H / 2f, H * 0.14f, Color.white);
        Circle(p, W * 2 / 5f, H / 2f, H * 0.1f, Hex("003399"));
    }

    static void DrawSwitzerland(Color[] p)
    {
        Fill(p, Hex("FF0000"));
        int cw = W / 5, ch = H * 2 / 5;
        Rect(p, W / 2 - cw / 2, H / 2 - ch / 2, W / 2 + cw / 2, H / 2 + ch / 2, Color.white);
        Rect(p, W / 2 - ch / 2, H / 2 - cw / 2, W / 2 + ch / 2, H / 2 + cw / 2, Color.white);
    }

    static void DrawEgypt(Color[] p)
    {
        Rect(p, 0, 0, W, H / 3, Color.black);
        Rect(p, 0, H / 3, W, H * 2 / 3, Color.white);
        Rect(p, 0, H * 2 / 3, W, H, Hex("CC0001"));
        // Eagle of Saladin (simplified)
        Circle(p, W / 2f, H / 2f, H * 0.14f, Hex("C09000"));
        Rect(p, W / 2 - 2, H / 2 - H / 6, W / 2 + 2, H / 2 + H / 6, Hex("C09000"));
        Rect(p, W / 2 - H / 6, H / 2 - 2, W / 2 + H / 6, H / 2 + 2, Hex("C09000"));
    }
}
